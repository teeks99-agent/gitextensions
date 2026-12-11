using System.Runtime.InteropServices;
using GitExtensions.Extensibility;

namespace GitExtUtils;

public static class ClipboardUtil
{
    public static bool TrySetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        try
        {
            // Setting clipboard data can fail, as applications can lock the clipboard.
            // Such failures surface as ExternalException.
            //
            // See https://github.com/gitextensions/gitextensions/issues/4542
            DesktopServices.Clipboard.SetText(text);

            return true;
        }
        catch (ExternalException)
        {
            // The clipboard is being used by another process
            return false;
        }
    }
}
