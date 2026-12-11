namespace GitExtensions.Extensibility;

/// <summary>
///  The icon of a message box. The values are those of WinForms, where some names share a value.
/// </summary>
public enum MessageBoxIcon
{
    None = 0,
    Error = 0x10,
    Question = 0x20,
    Exclamation = 0x30,
    Warning = 0x30,
    Asterisk = 0x40,
    Information = 0x40,
}
