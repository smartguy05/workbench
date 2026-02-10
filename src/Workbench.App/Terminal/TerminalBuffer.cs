namespace Workbench.App.Terminal;

public struct TerminalCell
{
    public char Character;
    public byte ForegroundR, ForegroundG, ForegroundB;
    public byte BackgroundR, BackgroundG, BackgroundB;
    public bool Bold;
    public bool Italic;
    public bool Underline;
    public bool Inverse;

    public static TerminalCell Default => new()
    {
        Character = ' ',
        ForegroundR = 204, ForegroundG = 204, ForegroundB = 204, // #CCCCCC
        BackgroundR = 30, BackgroundG = 30, BackgroundB = 30      // #1E1E1E
    };
}

public class TerminalBuffer
{
    private TerminalCell[][] _grid;
    private int _rows;
    private int _cols;

    public int Rows => _rows;
    public int Cols => _cols;
    public int CursorRow { get; private set; }
    public int CursorCol { get; private set; }
    public List<TerminalCell[]> ScrollbackLines { get; } = new();

    // Current SGR attributes
    private byte _fgR = 204, _fgG = 204, _fgB = 204;
    private byte _bgR = 30, _bgG = 30, _bgB = 30;
    private bool _bold;
    private bool _italic;
    private bool _underline;
    private bool _inverse;

    // Saved cursor state
    private int _savedCursorRow;
    private int _savedCursorCol;

    // Alternate screen buffer
    private TerminalCell[][]? _savedGrid;
    private int _savedRows;
    private int _savedCols;
    private int _savedCursorRowAlt;
    private int _savedCursorColAlt;

    // Scrollback limit
    private const int MaxScrollback = 10000;

    // Event batching for performance (fire at most every 16ms / ~60fps)
    private const int BatchIntervalMs = 16;
    private bool _bufferDirty;
    private Timer? _batchTimer;

    public event Action? BufferChanged;

    public TerminalBuffer(int rows, int cols)
    {
        _rows = rows;
        _cols = cols;
        _grid = CreateGrid(rows, cols);
        _batchTimer = new Timer(OnBatchTimerTick, null, BatchIntervalMs, BatchIntervalMs);
    }

    private void OnBatchTimerTick(object? state)
    {
        if (_bufferDirty)
        {
            _bufferDirty = false;
            BufferChanged?.Invoke();
        }
    }

    private static TerminalCell[][] CreateGrid(int rows, int cols)
    {
        var grid = new TerminalCell[rows][];
        for (int r = 0; r < rows; r++)
        {
            grid[r] = CreateEmptyLine(cols);
        }
        return grid;
    }

    private static TerminalCell[] CreateEmptyLine(int cols)
    {
        var line = new TerminalCell[cols];
        for (int c = 0; c < cols; c++)
        {
            line[c] = TerminalCell.Default;
        }
        return line;
    }

    public TerminalCell GetCell(int row, int col)
    {
        if (row >= 0 && row < _rows && col >= 0 && col < _cols)
        {
            return _grid[row][col];
        }
        return TerminalCell.Default;
    }

    public void ProcessEvent(VtEvent evt)
    {
        switch (evt.Action)
        {
            case VtAction.Print:
                PrintText(evt.Text.Span);
                break;
            case VtAction.CursorUp:
                MoveCursorUp(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.CursorDown:
                MoveCursorDown(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.CursorForward:
                MoveCursorForward(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.CursorBack:
                MoveCursorBack(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.CursorPosition:
            case VtAction.CursorHome:
                SetCursorPosition(GetParam(evt.Params, 0, 1) - 1, GetParam(evt.Params, 1, 1) - 1);
                break;
            case VtAction.EraseDisplay:
                EraseDisplay(GetParam(evt.Params, 0, 0));
                break;
            case VtAction.EraseLine:
                EraseLine(GetParam(evt.Params, 0, 0));
                break;
            case VtAction.SetGraphicsRendition:
                ProcessSgr(evt.Params);
                break;
            case VtAction.Newline:
                HandleNewline();
                break;
            case VtAction.CarriageReturn:
                CursorCol = 0;
                break;
            case VtAction.Backspace:
                if (CursorCol > 0) CursorCol--;
                break;
            case VtAction.Tab:
                CursorCol = Math.Min(_cols - 1, (CursorCol / 8 + 1) * 8);
                break;
            case VtAction.SaveCursor:
                _savedCursorRow = CursorRow;
                _savedCursorCol = CursorCol;
                break;
            case VtAction.RestoreCursor:
                CursorRow = Math.Min(_savedCursorRow, _rows - 1);
                CursorCol = Math.Min(_savedCursorCol, _cols - 1);
                break;
            case VtAction.AlternateScreenOn:
                SaveScreen();
                break;
            case VtAction.AlternateScreenOff:
                RestoreScreen();
                break;
            case VtAction.ScrollUp:
                ScrollUp(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.ScrollDown:
                ScrollDown(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.InsertLines:
                InsertLines(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.DeleteLines:
                DeleteLines(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.InsertCharacters:
                InsertCharacters(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.DeleteCharacters:
                DeleteCharacters(GetParam(evt.Params, 0, 1));
                break;
            case VtAction.SetTitle:
                // Title changes are handled by the view, not the buffer
                break;
        }

        _bufferDirty = true;
    }

    private void PrintText(ReadOnlySpan<char> text)
    {
        foreach (char c in text)
        {
            if (CursorCol >= _cols)
            {
                CursorCol = 0;
                HandleNewline();
            }

            _grid[CursorRow][CursorCol] = new TerminalCell
            {
                Character = c,
                ForegroundR = _fgR,
                ForegroundG = _fgG,
                ForegroundB = _fgB,
                BackgroundR = _bgR,
                BackgroundG = _bgG,
                BackgroundB = _bgB,
                Bold = _bold,
                Italic = _italic,
                Underline = _underline,
                Inverse = _inverse
            };
            CursorCol++;
        }
    }

    private void HandleNewline()
    {
        if (CursorRow < _rows - 1)
        {
            CursorRow++;
        }
        else
        {
            // Scroll: move top line to scrollback
            ScrollbackLines.Add(_grid[0]);
            if (ScrollbackLines.Count > MaxScrollback)
            {
                ScrollbackLines.RemoveAt(0);
            }

            for (int r = 0; r < _rows - 1; r++)
            {
                _grid[r] = _grid[r + 1];
            }
            _grid[_rows - 1] = CreateEmptyLine(_cols);
        }
    }

    private void MoveCursorUp(int n) => CursorRow = Math.Max(0, CursorRow - n);
    private void MoveCursorDown(int n) => CursorRow = Math.Min(_rows - 1, CursorRow + n);
    private void MoveCursorForward(int n) => CursorCol = Math.Min(_cols - 1, CursorCol + n);
    private void MoveCursorBack(int n) => CursorCol = Math.Max(0, CursorCol - n);

    private void SetCursorPosition(int row, int col)
    {
        CursorRow = Math.Clamp(row, 0, _rows - 1);
        CursorCol = Math.Clamp(col, 0, _cols - 1);
    }

    private void EraseDisplay(int mode)
    {
        switch (mode)
        {
            case 0: // Erase from cursor to end
                EraseLine(0);
                for (int r = CursorRow + 1; r < _rows; r++)
                {
                    _grid[r] = CreateEmptyLine(_cols);
                }
                break;
            case 1: // Erase from start to cursor
                for (int r = 0; r < CursorRow; r++)
                {
                    _grid[r] = CreateEmptyLine(_cols);
                }
                for (int c = 0; c <= CursorCol && c < _cols; c++)
                {
                    _grid[CursorRow][c] = TerminalCell.Default;
                }
                break;
            case 2: // Erase entire display
            case 3: // Erase entire display + scrollback
                for (int r = 0; r < _rows; r++)
                {
                    _grid[r] = CreateEmptyLine(_cols);
                }
                if (mode == 3)
                {
                    ScrollbackLines.Clear();
                }
                break;
        }
    }

    private void EraseLine(int mode)
    {
        switch (mode)
        {
            case 0: // Erase from cursor to end of line
                for (int c = CursorCol; c < _cols; c++)
                {
                    _grid[CursorRow][c] = TerminalCell.Default;
                }
                break;
            case 1: // Erase from start of line to cursor
                for (int c = 0; c <= CursorCol && c < _cols; c++)
                {
                    _grid[CursorRow][c] = TerminalCell.Default;
                }
                break;
            case 2: // Erase entire line
                _grid[CursorRow] = CreateEmptyLine(_cols);
                break;
        }
    }

    private void ScrollUp(int n)
    {
        for (int i = 0; i < n; i++)
        {
            ScrollbackLines.Add(_grid[0]);
            if (ScrollbackLines.Count > MaxScrollback)
            {
                ScrollbackLines.RemoveAt(0);
            }

            for (int r = 0; r < _rows - 1; r++)
            {
                _grid[r] = _grid[r + 1];
            }
            _grid[_rows - 1] = CreateEmptyLine(_cols);
        }
    }

    private void ScrollDown(int n)
    {
        for (int i = 0; i < n; i++)
        {
            for (int r = _rows - 1; r > 0; r--)
            {
                _grid[r] = _grid[r - 1];
            }
            _grid[0] = CreateEmptyLine(_cols);
        }
    }

    private void InsertLines(int n)
    {
        for (int i = 0; i < n && CursorRow < _rows; i++)
        {
            for (int r = _rows - 1; r > CursorRow; r--)
            {
                _grid[r] = _grid[r - 1];
            }
            _grid[CursorRow] = CreateEmptyLine(_cols);
        }
    }

    private void DeleteLines(int n)
    {
        for (int i = 0; i < n && CursorRow < _rows; i++)
        {
            for (int r = CursorRow; r < _rows - 1; r++)
            {
                _grid[r] = _grid[r + 1];
            }
            _grid[_rows - 1] = CreateEmptyLine(_cols);
        }
    }

    private void InsertCharacters(int n)
    {
        for (int i = 0; i < n && CursorCol < _cols; i++)
        {
            for (int c = _cols - 1; c > CursorCol; c--)
            {
                _grid[CursorRow][c] = _grid[CursorRow][c - 1];
            }
            _grid[CursorRow][CursorCol] = TerminalCell.Default;
        }
    }

    private void DeleteCharacters(int n)
    {
        for (int i = 0; i < n && CursorCol < _cols; i++)
        {
            for (int c = CursorCol; c < _cols - 1; c++)
            {
                _grid[CursorRow][c] = _grid[CursorRow][c + 1];
            }
            _grid[CursorRow][_cols - 1] = TerminalCell.Default;
        }
    }

    private void SaveScreen()
    {
        _savedGrid = _grid;
        _savedRows = _rows;
        _savedCols = _cols;
        _savedCursorRowAlt = CursorRow;
        _savedCursorColAlt = CursorCol;
        _grid = CreateGrid(_rows, _cols);
        CursorRow = 0;
        CursorCol = 0;
    }

    private void RestoreScreen()
    {
        if (_savedGrid != null)
        {
            _grid = _savedGrid;
            _savedGrid = null;
            CursorRow = Math.Min(_savedCursorRowAlt, _rows - 1);
            CursorCol = Math.Min(_savedCursorColAlt, _cols - 1);
        }
    }

    private void ProcessSgr(int[] sgrParams)
    {
        if (sgrParams.Length == 0)
        {
            ResetSgr();
            return;
        }

        for (int i = 0; i < sgrParams.Length; i++)
        {
            int p = sgrParams[i];
            switch (p)
            {
                case 0: // Reset
                    ResetSgr();
                    break;
                case 1: // Bold
                    _bold = true;
                    break;
                case 3: // Italic
                    _italic = true;
                    break;
                case 4: // Underline
                    _underline = true;
                    break;
                case 7: // Inverse
                    _inverse = true;
                    break;
                case 22: // Normal intensity (not bold)
                    _bold = false;
                    break;
                case 23: // Not italic
                    _italic = false;
                    break;
                case 24: // Not underline
                    _underline = false;
                    break;
                case 27: // Not inverse
                    _inverse = false;
                    break;

                // Standard foreground colors (30-37)
                case >= 30 and <= 37:
                    SetStandardForeground(p - 30);
                    break;

                // Extended foreground (38)
                case 38:
                    i = ProcessExtendedColor(sgrParams, i, foreground: true);
                    break;

                // Default foreground
                case 39:
                    _fgR = 204; _fgG = 204; _fgB = 204;
                    break;

                // Standard background colors (40-47)
                case >= 40 and <= 47:
                    SetStandardBackground(p - 40);
                    break;

                // Extended background (48)
                case 48:
                    i = ProcessExtendedColor(sgrParams, i, foreground: false);
                    break;

                // Default background
                case 49:
                    _bgR = 30; _bgG = 30; _bgB = 30;
                    break;

                // Bright foreground colors (90-97)
                case >= 90 and <= 97:
                    SetBrightForeground(p - 90);
                    break;

                // Bright background colors (100-107)
                case >= 100 and <= 107:
                    SetBrightBackground(p - 100);
                    break;
            }
        }
    }

    private void ResetSgr()
    {
        _fgR = 204; _fgG = 204; _fgB = 204;
        _bgR = 30; _bgG = 30; _bgB = 30;
        _bold = false;
        _italic = false;
        _underline = false;
        _inverse = false;
    }

    private int ProcessExtendedColor(int[] sgrParams, int i, bool foreground)
    {
        if (i + 1 >= sgrParams.Length) return i;

        int mode = sgrParams[i + 1];
        switch (mode)
        {
            case 5: // 256-color
                if (i + 2 < sgrParams.Length)
                {
                    int colorIndex = sgrParams[i + 2];
                    var (r, g, b) = Get256Color(colorIndex);
                    if (foreground)
                    {
                        _fgR = r; _fgG = g; _fgB = b;
                    }
                    else
                    {
                        _bgR = r; _bgG = g; _bgB = b;
                    }
                    return i + 2;
                }
                return i + 1;

            case 2: // Truecolor (RGB)
                if (i + 4 < sgrParams.Length)
                {
                    byte r = (byte)Math.Clamp(sgrParams[i + 2], 0, 255);
                    byte g = (byte)Math.Clamp(sgrParams[i + 3], 0, 255);
                    byte bVal = (byte)Math.Clamp(sgrParams[i + 4], 0, 255);
                    if (foreground)
                    {
                        _fgR = r; _fgG = g; _fgB = bVal;
                    }
                    else
                    {
                        _bgR = r; _bgG = g; _bgB = bVal;
                    }
                    return i + 4;
                }
                return i + 1;

            default:
                return i + 1;
        }
    }

    // Standard 8 colors
    private static readonly (byte R, byte G, byte B)[] StandardColors =
    {
        (0, 0, 0),       // Black
        (205, 49, 49),   // Red
        (13, 188, 121),  // Green
        (229, 229, 16),  // Yellow
        (36, 114, 200),  // Blue
        (188, 63, 188),  // Magenta
        (17, 168, 205),  // Cyan
        (204, 204, 204)  // White
    };

    // Bright 8 colors
    private static readonly (byte R, byte G, byte B)[] BrightColors =
    {
        (102, 102, 102),  // Bright Black (Gray)
        (241, 76, 76),    // Bright Red
        (35, 209, 139),   // Bright Green
        (245, 245, 67),   // Bright Yellow
        (59, 142, 234),   // Bright Blue
        (214, 112, 214),  // Bright Magenta
        (41, 184, 219),   // Bright Cyan
        (242, 242, 242)   // Bright White
    };

    private void SetStandardForeground(int index)
    {
        if (index >= 0 && index < StandardColors.Length)
        {
            var c = StandardColors[index];
            _fgR = c.R; _fgG = c.G; _fgB = c.B;
        }
    }

    private void SetStandardBackground(int index)
    {
        if (index >= 0 && index < StandardColors.Length)
        {
            var c = StandardColors[index];
            _bgR = c.R; _bgG = c.G; _bgB = c.B;
        }
    }

    private void SetBrightForeground(int index)
    {
        if (index >= 0 && index < BrightColors.Length)
        {
            var c = BrightColors[index];
            _fgR = c.R; _fgG = c.G; _fgB = c.B;
        }
    }

    private void SetBrightBackground(int index)
    {
        if (index >= 0 && index < BrightColors.Length)
        {
            var c = BrightColors[index];
            _bgR = c.R; _bgG = c.G; _bgB = c.B;
        }
    }

    private static (byte R, byte G, byte B) Get256Color(int index)
    {
        if (index < 0 || index > 255)
            return (204, 204, 204);

        // 0-7: standard colors
        if (index < 8)
            return StandardColors[index];

        // 8-15: bright colors
        if (index < 16)
            return BrightColors[index - 8];

        // 16-231: 6x6x6 color cube
        if (index < 232)
        {
            int n = index - 16;
            int b = n % 6;
            int g = (n / 6) % 6;
            int r = n / 36;
            return ((byte)(r == 0 ? 0 : 55 + r * 40),
                    (byte)(g == 0 ? 0 : 55 + g * 40),
                    (byte)(b == 0 ? 0 : 55 + b * 40));
        }

        // 232-255: grayscale
        {
            int level = 8 + (index - 232) * 10;
            byte val = (byte)Math.Clamp(level, 0, 255);
            return (val, val, val);
        }
    }

    public void Resize(int newRows, int newCols)
    {
        if (newRows == _rows && newCols == _cols)
            return;

        var newGrid = CreateGrid(newRows, newCols);

        // Copy existing content
        int copyRows = Math.Min(_rows, newRows);
        int copyCols = Math.Min(_cols, newCols);

        for (int r = 0; r < copyRows; r++)
        {
            for (int c = 0; c < copyCols; c++)
            {
                newGrid[r][c] = _grid[r][c];
            }
        }

        _grid = newGrid;
        _rows = newRows;
        _cols = newCols;

        CursorRow = Math.Min(CursorRow, _rows - 1);
        CursorCol = Math.Min(CursorCol, _cols - 1);

        BufferChanged?.Invoke();
    }

    private static int GetParam(int[] sgrParams, int index, int defaultValue)
    {
        if (index < sgrParams.Length && sgrParams[index] > 0)
            return sgrParams[index];
        return defaultValue;
    }
}
