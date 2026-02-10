using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using System.IO;
using System.Text;
using Workbench.App.Terminal;
using Workbench.Core.Enums;
using Workbench.ViewModels;

namespace Workbench.App.Views;

public partial class TerminalView : UserControl
{
    private VtParser? _parser;
    private TerminalBuffer? _buffer;
    private TerminalSessionViewModel? _viewModel;
    private int _outputChunkCount;
    private int _totalBytes;

    private static readonly string LogPath = Path.Combine(Path.GetTempPath(), "workbench-terminal.log");

    private static void Log(string message)
    {
        try { File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss.fff}] {message}\n"); }
        catch { /* diagnostic logging is non-critical */ }
    }

    // Selection tracking
    private Point _selectionStart;
    private Point _selectionEnd;
    private bool _isSelecting;
    private bool _hasSelection;

    public TerminalView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;

        // Use tunnel routing to intercept events BEFORE the TextBox processes them
        InputCapture.AddHandler(KeyDownEvent, OnInputKeyDown, RoutingStrategies.Tunnel);
        InputCapture.AddHandler(TextInputEvent, OnInputTextInput, RoutingStrategies.Tunnel);

        // Click on the overlay TextBox also tracks selection
        InputCapture.PointerPressed += OnTerminalPointerPressed;
        InputCapture.PointerMoved += OnTerminalPointerMoved;
        InputCapture.PointerReleased += OnTerminalPointerReleased;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        Log($"OnDataContextChanged: DataContext type = {DataContext?.GetType().Name ?? "null"}");

        if (_viewModel != null)
        {
            _viewModel.OutputReceived -= OnOutputReceived;
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        _viewModel = DataContext as TerminalSessionViewModel;
        if (_viewModel == null)
        {
            Log("OnDataContextChanged: _viewModel is null, returning");
            return;
        }

        Log($"OnDataContextChanged: Session {_viewModel.SessionId} connected, IsRunning={_viewModel.IsRunning}");
        _outputChunkCount = 0;
        _totalBytes = 0;

        _parser = new VtParser();
        _buffer = new TerminalBuffer(24, 80);

        _parser.EventReceived += evt =>
        {
            if (evt.Action == VtAction.SetTitle && evt.StringParam != null)
            {
                Dispatcher.UIThread.Post(() => _viewModel.SetTitle(evt.StringParam));
            }
            _buffer.ProcessEvent(evt);
        };

        _viewModel.OutputReceived += OnOutputReceived;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        UpdateClaudeBorder();

        // After layout, calculate correct size and start the terminal
        Dispatcher.UIThread.Post(() =>
        {
            Log($"Post-Loaded: About to RecalculateSize, Bounds={TerminalHost.Bounds}");
            RecalculateSize();
            InputCapture.Focus();
        }, DispatcherPriority.Loaded);
    }

    private void RenderBuffer()
    {
        if (_buffer == null) return;

        Dispatcher.UIThread.Post(() =>
        {
            TerminalOutput.Inlines?.Clear();

            for (int row = 0; row < _buffer.Rows; row++)
            {
                // Find the last non-space character in this row
                int lastNonSpace = -1;
                for (int col = _buffer.Cols - 1; col >= 0; col--)
                {
                    if (_buffer.GetCell(row, col).Character != ' ')
                    {
                        lastNonSpace = col;
                        break;
                    }
                }

                // Process characters with color runs
                int col2 = 0;
                while (col2 <= lastNonSpace)
                {
                    var startCell = _buffer.GetCell(row, col2);
                    var sb = new StringBuilder();
                    sb.Append(startCell.Character);

                    // Collect consecutive characters with same color
                    int col3 = col2 + 1;
                    while (col3 <= lastNonSpace)
                    {
                        var cell = _buffer.GetCell(row, col3);
                        if (cell.ForegroundR == startCell.ForegroundR &&
                            cell.ForegroundG == startCell.ForegroundG &&
                            cell.ForegroundB == startCell.ForegroundB &&
                            cell.Bold == startCell.Bold)
                        {
                            sb.Append(cell.Character);
                            col3++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    // Create colored run
                    var run = new Avalonia.Controls.Documents.Run(sb.ToString());
                    var color = Color.FromRgb(startCell.ForegroundR, startCell.ForegroundG, startCell.ForegroundB);
                    run.Foreground = new SolidColorBrush(color);
                    if (startCell.Bold)
                        run.FontWeight = Avalonia.Media.FontWeight.Bold;

                    TerminalOutput.Inlines?.Add(run);
                    col2 = col3;
                }

                // Add newline between rows (except last)
                if (row < _buffer.Rows - 1)
                {
                    TerminalOutput.Inlines?.Add(new Avalonia.Controls.Documents.LineBreak());
                }
            }
        });
    }

    private void OnOutputReceived(object? sender, byte[] data)
    {
        _outputChunkCount++;
        _totalBytes += data.Length;
        var hex = BitConverter.ToString(data, 0, Math.Min(data.Length, 64));
        Log($"OnOutputReceived: chunk #{_outputChunkCount}, {data.Length} bytes (total {_totalBytes}), hex: {hex}");

        try
        {
            _parser?.Feed(data);
        }
        catch (Exception ex)
        {
            Log($"OnOutputReceived: Parser exception: {ex.Message}");
        }

        // Render directly after each output chunk
        RenderBuffer();
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TerminalSessionViewModel.ClaudeStatus))
        {
            Dispatcher.UIThread.Post(UpdateClaudeBorder);
        }
    }

    private void UpdateClaudeBorder()
    {
        if (_viewModel == null) return;
        ClaudeBorder.BorderBrush = _viewModel.ClaudeStatus switch
        {
            ClaudeCodeStatus.Active => new SolidColorBrush(Color.Parse("#007ACC")),
            ClaudeCodeStatus.Waiting => new SolidColorBrush(Color.Parse("#CCA700")),
            _ => Brushes.Transparent
        };
    }

    private void OnInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (_viewModel == null) return;

        // Ctrl+C with selection: copy to clipboard
        if (e.Key == Key.C && e.KeyModifiers.HasFlag(KeyModifiers.Control) && _hasSelection)
        {
            CopySelectionToClipboard();
            e.Handled = true;
            return;
        }

        // Ctrl+V: paste from clipboard
        if (e.Key == Key.V && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            PasteFromClipboard();
            e.Handled = true;
            return;
        }

        // Ctrl+letter: send control character (^A=0x01 ... ^Z=0x1A)
        if (e.KeyModifiers == KeyModifiers.Control && e.Key >= Key.A && e.Key <= Key.Z)
        {
            byte controlChar = (byte)(e.Key - Key.A + 1);
            _viewModel.WriteInput([controlChar]);
            e.Handled = true;
            return;
        }

        // Special keys (Enter, Tab, arrows, etc.)
        var bytes = MapKeyToBytes(e);
        if (bytes != null)
        {
            _viewModel.WriteInput(bytes);
            e.Handled = true;
            return;
        }

        // Alt+key: send ESC + character (terminal Meta key)
        if (e.KeyModifiers == KeyModifiers.Alt && e.KeySymbol != null)
        {
            var charBytes = Encoding.UTF8.GetBytes(e.KeySymbol);
            var escPlusChar = new byte[1 + charBytes.Length];
            escPlusChar[0] = 0x1B;
            charBytes.CopyTo(escPlusChar, 1);
            _viewModel.WriteInput(escPlusChar);
            e.Handled = true;
            return;
        }

        // Let unhandled keys fall through to TextInput for character input
    }

    private void OnInputTextInput(object? sender, TextInputEventArgs e)
    {
        if (_viewModel == null || e.Text == null) return;

        // Forward character input to the terminal
        _viewModel.WriteInput(Encoding.UTF8.GetBytes(e.Text));
        e.Handled = true;

        // Clear the TextBox so it doesn't accumulate text
        Dispatcher.UIThread.Post(() => InputCapture.Text = string.Empty);
    }

    private void OnTerminalPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Ensure the TextBox has focus for keyboard capture
        InputCapture.Focus();

        var point = e.GetCurrentPoint(TerminalHost);
        if (point.Properties.IsLeftButtonPressed)
        {
            _isSelecting = true;
            _hasSelection = false;
            _selectionStart = point.Position;
            _selectionEnd = point.Position;
        }
    }

    private void OnTerminalPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_isSelecting)
        {
            var point = e.GetCurrentPoint(TerminalHost);
            _selectionEnd = point.Position;
            _hasSelection = _selectionStart != _selectionEnd;
        }
    }

    private void OnTerminalPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_isSelecting)
        {
            _isSelecting = false;
            var point = e.GetCurrentPoint(TerminalHost);
            _selectionEnd = point.Position;
            _hasSelection = _selectionStart != _selectionEnd;
        }
    }

    private async void CopySelectionToClipboard()
    {
        if (_buffer == null || !_hasSelection) return;

        var text = GetSelectedText();
        if (string.IsNullOrEmpty(text)) return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.Clipboard != null)
        {
            await topLevel.Clipboard.SetTextAsync(text);
        }
    }

    private async void PasteFromClipboard()
    {
        if (_viewModel == null) return;

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.Clipboard == null) return;

        var text = await topLevel.Clipboard.GetTextAsync();
        if (!string.IsNullOrEmpty(text))
        {
            // Use bracketed paste mode to prevent injected control sequences
            var bracketedPaste = $"\x1b[200~{text}\x1b[201~";
            _viewModel.WriteInput(Encoding.UTF8.GetBytes(bracketedPaste));
        }
    }

    private string GetSelectedText()
    {
        if (_buffer == null) return string.Empty;

        var typeface = new Typeface("Cascadia Code,Consolas,Courier New,monospace");
        var formattedText = new FormattedText("M",
            System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight, typeface, 14, Brushes.White);
        var cellWidth = formattedText.Width;
        var cellHeight = formattedText.Height;

        if (cellWidth <= 0 || cellHeight <= 0) return string.Empty;

        int startRow = Math.Clamp((int)(_selectionStart.Y / cellHeight), 0, _buffer.Rows - 1);
        int startCol = Math.Clamp((int)(_selectionStart.X / cellWidth), 0, _buffer.Cols - 1);
        int endRow = Math.Clamp((int)(_selectionEnd.Y / cellHeight), 0, _buffer.Rows - 1);
        int endCol = Math.Clamp((int)(_selectionEnd.X / cellWidth), 0, _buffer.Cols - 1);

        if (startRow > endRow || (startRow == endRow && startCol > endCol))
        {
            (startRow, endRow) = (endRow, startRow);
            (startCol, endCol) = (endCol, startCol);
        }

        var sb = new StringBuilder();
        for (int row = startRow; row <= endRow; row++)
        {
            int colStart = row == startRow ? startCol : 0;
            int colEnd = row == endRow ? endCol : _buffer.Cols - 1;

            for (int col = colStart; col <= colEnd; col++)
            {
                sb.Append(_buffer.GetCell(row, col).Character);
            }

            if (row < endRow)
            {
                while (sb.Length > 0 && sb[sb.Length - 1] == ' ')
                    sb.Length--;
                sb.AppendLine();
            }
        }

        return sb.ToString().TrimEnd();
    }

    private static byte[]? MapKeyToBytes(KeyEventArgs e)
    {
        return e.Key switch
        {
            Key.Enter => [(byte)'\r'],
            Key.Back => [0x7F],
            Key.Tab => [(byte)'\t'],
            Key.Escape => [0x1B],
            Key.Up => "\x1b[A"u8.ToArray(),
            Key.Down => "\x1b[B"u8.ToArray(),
            Key.Right => "\x1b[C"u8.ToArray(),
            Key.Left => "\x1b[D"u8.ToArray(),
            Key.Home => "\x1b[H"u8.ToArray(),
            Key.End => "\x1b[F"u8.ToArray(),
            Key.Delete => "\x1b[3~"u8.ToArray(),
            Key.PageUp => "\x1b[5~"u8.ToArray(),
            Key.PageDown => "\x1b[6~"u8.ToArray(),
            _ => null
        };
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        RecalculateSize();
    }

    private void RecalculateSize()
    {
        if (_buffer == null || _viewModel == null)
        {
            Log($"RecalculateSize: early return (buffer={_buffer != null}, vm={_viewModel != null})");
            return;
        }

        var typeface = new Typeface("Cascadia Code,Consolas,Courier New,monospace");
        var formattedText = new FormattedText("M",
            System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight, typeface, 14, Brushes.White);
        var cellWidth = formattedText.Width;
        var cellHeight = formattedText.Height;

        Log($"RecalculateSize: Bounds={TerminalHost.Bounds}, cell={cellWidth:F1}x{cellHeight:F1}");

        if (cellWidth <= 0 || cellHeight <= 0) return;

        // Only resize if bounds are meaningful
        if (TerminalHost.Bounds.Width >= cellWidth * 2 && TerminalHost.Bounds.Height >= cellHeight * 2)
        {
            var newCols = Math.Max(2, (int)(TerminalHost.Bounds.Width / cellWidth));
            var newRows = Math.Max(2, (int)(TerminalHost.Bounds.Height / cellHeight));
            Log($"RecalculateSize: good bounds, newRows={newRows}, newCols={newCols}");

            if (newRows != _buffer.Rows || newCols != _buffer.Cols)
            {
                _buffer.Resize(newRows, newCols);
                _viewModel.Resize(newRows, newCols);
            }

            var started = _viewModel.StartIfPending(newRows, newCols);
            Log($"RecalculateSize: StartIfPending({newRows},{newCols}) = {started}");
        }
        else
        {
            Log($"RecalculateSize: small bounds, using defaults");
            var started = _viewModel.StartIfPending();
            Log($"RecalculateSize: StartIfPending(defaults) = {started}");
        }
    }
}
