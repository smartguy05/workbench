using System.Text;

namespace Workbench.App.Terminal;

public enum VtAction
{
    Print,
    CursorUp, CursorDown, CursorForward, CursorBack,
    CursorPosition, CursorHome,
    EraseDisplay, EraseLine,
    SetGraphicsRendition,
    SetTitle,
    SaveCursor, RestoreCursor,
    AlternateScreenOn, AlternateScreenOff,
    ScrollUp, ScrollDown,
    Newline, CarriageReturn, Backspace, Tab,
    InsertLines, DeleteLines, InsertCharacters, DeleteCharacters
}

public struct VtEvent
{
    public VtAction Action;
    public ReadOnlyMemory<char> Text;    // for Print
    public int[] Params;                  // CSI params
    public string? StringParam;           // OSC string
}

public class VtParser
{
    private enum State
    {
        Ground,
        Escape,
        CsiEntry,
        CsiParam,
        OscString
    }

    public event Action<VtEvent>? EventReceived;

    private State _state = State.Ground;
    private readonly List<int> _params = new();
    private int _currentParam;
    private bool _hasCurrentParam;
    private readonly StringBuilder _oscString = new();
    private readonly StringBuilder _printBuffer = new();
    private readonly Decoder _utf8Decoder = Encoding.UTF8.GetDecoder();
    private readonly char[] _charBuffer = new char[4];

    public void Feed(ReadOnlySpan<byte> data)
    {
        for (int i = 0; i < data.Length; i++)
        {
            ReadOnlySpan<byte> singleByte = data.Slice(i, 1);
            int charCount = _utf8Decoder.GetChars(singleByte, _charBuffer, flush: false);

            for (int j = 0; j < charCount; j++)
            {
                ProcessChar(_charBuffer[j]);
            }
        }

        FlushPrintBuffer();
    }

    private void ProcessChar(char c)
    {
        switch (_state)
        {
            case State.Ground:
                ProcessGround(c);
                break;
            case State.Escape:
                ProcessEscape(c);
                break;
            case State.CsiEntry:
            case State.CsiParam:
                ProcessCsi(c);
                break;
            case State.OscString:
                ProcessOsc(c);
                break;
        }
    }

    private void ProcessGround(char c)
    {
        switch (c)
        {
            case '\x1B': // ESC
                FlushPrintBuffer();
                _state = State.Escape;
                break;
            case '\n':
                FlushPrintBuffer();
                Emit(VtAction.Newline);
                break;
            case '\r':
                FlushPrintBuffer();
                Emit(VtAction.CarriageReturn);
                break;
            case '\b':
                FlushPrintBuffer();
                Emit(VtAction.Backspace);
                break;
            case '\t':
                FlushPrintBuffer();
                Emit(VtAction.Tab);
                break;
            case '\x07': // BEL - ignore in ground state
                break;
            default:
                if (c >= ' ') // printable
                {
                    _printBuffer.Append(c);
                }
                break;
        }
    }

    private void ProcessEscape(char c)
    {
        switch (c)
        {
            case '[': // CSI
                _state = State.CsiEntry;
                _params.Clear();
                _currentParam = 0;
                _hasCurrentParam = false;
                break;
            case ']': // OSC
                _state = State.OscString;
                _oscString.Clear();
                break;
            case '7': // Save cursor (DECSC)
                Emit(VtAction.SaveCursor);
                _state = State.Ground;
                break;
            case '8': // Restore cursor (DECRC)
                Emit(VtAction.RestoreCursor);
                _state = State.Ground;
                break;
            case 'D': // Index (scroll up)
                Emit(VtAction.ScrollUp);
                _state = State.Ground;
                break;
            case 'M': // Reverse index (scroll down)
                Emit(VtAction.ScrollDown);
                _state = State.Ground;
                break;
            default:
                // Unknown escape, return to ground
                _state = State.Ground;
                break;
        }
    }

    private void ProcessCsi(char c)
    {
        if (c >= '0' && c <= '9')
        {
            _state = State.CsiParam;
            _currentParam = _currentParam * 10 + (c - '0');
            _hasCurrentParam = true;
        }
        else if (c == ';')
        {
            _params.Add(_hasCurrentParam ? _currentParam : 0);
            _currentParam = 0;
            _hasCurrentParam = false;
            _state = State.CsiParam;
        }
        else if (c == '?')
        {
            // Private mode prefix - store as a marker
            // We use a negative sentinel in the params list
            _params.Add(-1);
            _state = State.CsiParam;
        }
        else
        {
            // Final byte - dispatch command
            if (_hasCurrentParam)
            {
                _params.Add(_currentParam);
            }

            DispatchCsi(c);
            _state = State.Ground;
        }
    }

    private const int MaxOscStringLength = 4096;

    private void ProcessOsc(char c)
    {
        if (c == '\x07') // BEL terminates OSC
        {
            FinishOsc();
        }
        else if (c == '\x1B')
        {
            // ST could be ESC \ but we just treat ESC as terminator for simplicity
            // We'll peek logic: just finish OSC
            FinishOsc();
        }
        else
        {
            if (_oscString.Length < MaxOscStringLength)
            {
                _oscString.Append(c);
            }
            else
            {
                // Discard oversized OSC sequences
                _oscString.Clear();
                _state = State.Ground;
            }
        }
    }

    private void FinishOsc()
    {
        string osc = _oscString.ToString();
        // OSC format: "code;string"
        int semi = osc.IndexOf(';');
        if (semi >= 0)
        {
            string codeStr = osc[..semi];
            string value = osc[(semi + 1)..];

            if (int.TryParse(codeStr, out int code))
            {
                switch (code)
                {
                    case 0: // Set icon name and window title
                    case 2: // Set window title
                        Emit(new VtEvent
                        {
                            Action = VtAction.SetTitle,
                            StringParam = value,
                            Params = Array.Empty<int>()
                        });
                        break;
                }
            }
        }

        _state = State.Ground;
    }

    private void DispatchCsi(char final)
    {
        int[] p = _params.ToArray();
        bool isPrivate = p.Length > 0 && p[0] == -1;
        int[] effectiveParams = isPrivate && p.Length > 1 ? p[1..] : (isPrivate ? Array.Empty<int>() : p);

        switch (final)
        {
            case 'A': // Cursor Up
                Emit(VtAction.CursorUp, effectiveParams);
                break;
            case 'B': // Cursor Down
                Emit(VtAction.CursorDown, effectiveParams);
                break;
            case 'C': // Cursor Forward
                Emit(VtAction.CursorForward, effectiveParams);
                break;
            case 'D': // Cursor Back
                Emit(VtAction.CursorBack, effectiveParams);
                break;
            case 'H': // Cursor Position
            case 'f': // Horizontal Vertical Position
                Emit(VtAction.CursorPosition, effectiveParams);
                break;
            case 'J': // Erase in Display
                Emit(VtAction.EraseDisplay, effectiveParams);
                break;
            case 'K': // Erase in Line
                Emit(VtAction.EraseLine, effectiveParams);
                break;
            case 'm': // SGR - Set Graphics Rendition
                Emit(VtAction.SetGraphicsRendition, effectiveParams);
                break;
            case 'L': // Insert Lines
                Emit(VtAction.InsertLines, effectiveParams);
                break;
            case 'M': // Delete Lines
                Emit(VtAction.DeleteLines, effectiveParams);
                break;
            case '@': // Insert Characters
                Emit(VtAction.InsertCharacters, effectiveParams);
                break;
            case 'P': // Delete Characters
                Emit(VtAction.DeleteCharacters, effectiveParams);
                break;
            case 'S': // Scroll Up
                Emit(VtAction.ScrollUp, effectiveParams);
                break;
            case 'T': // Scroll Down
                Emit(VtAction.ScrollDown, effectiveParams);
                break;
            case 's': // Save cursor position
                Emit(VtAction.SaveCursor);
                break;
            case 'u': // Restore cursor position
                Emit(VtAction.RestoreCursor);
                break;
            case 'h': // Set mode
                if (isPrivate)
                {
                    HandlePrivateMode(effectiveParams, on: true);
                }
                break;
            case 'l': // Reset mode
                if (isPrivate)
                {
                    HandlePrivateMode(effectiveParams, on: false);
                }
                break;
        }
    }

    private void HandlePrivateMode(int[] modeParams, bool on)
    {
        foreach (int mode in modeParams)
        {
            switch (mode)
            {
                case 1049: // Alternate screen buffer
                case 47:   // Alternate screen buffer (older)
                    Emit(on ? VtAction.AlternateScreenOn : VtAction.AlternateScreenOff);
                    break;
            }
        }
    }

    private void FlushPrintBuffer()
    {
        if (_printBuffer.Length > 0)
        {
            string text = _printBuffer.ToString();
            Emit(new VtEvent
            {
                Action = VtAction.Print,
                Text = text.AsMemory(),
                Params = Array.Empty<int>()
            });
            _printBuffer.Clear();
        }
    }

    private void Emit(VtAction action, int[]? actionParams = null)
    {
        Emit(new VtEvent
        {
            Action = action,
            Params = actionParams ?? Array.Empty<int>()
        });
    }

    private void Emit(VtEvent evt)
    {
        EventReceived?.Invoke(evt);
    }
}
