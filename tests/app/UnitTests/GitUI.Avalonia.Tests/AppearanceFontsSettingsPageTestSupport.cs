using System.Runtime.CompilerServices;
using Avalonia.Controls;
using GitExtensions.Extensibility;
using GitUI.CommandsDialogs.SettingsDialog.Pages;
using GitUI.Compat;

namespace GitExtensionsTests;

// parity-scaffolding: Exposes the named native controls used by the settings tests.
internal static class AppearanceFontsSettingsPageTestSupport
{
    public static Accessor GetTestAccessor(this AppearanceFontsSettingsPage page) => new(page);

    internal readonly struct Accessor(AppearanceFontsSettingsPage page)
    {
        public Button DiffFont => page.FindControl<Button>("diffFontChangeButton")!;

        public Button ApplicationFont => page.FindControl<Button>("applicationFontChangeButton")!;

        public Button CommitFont => page.FindControl<Button>("commitFontChangeButton")!;

        public Button MonospaceFont => page.FindControl<Button>("monospaceFontChangeButton")!;

        public CheckBox ShowEolMarkerAsGlyph => page.FindControl<CheckBox>("ShowEolMarkerAsGlyph")!;

        public bool DiffDialogFixedPitchOnly => DiffFontDialog(page).FixedPitchOnly;

        public void SetFonts(
            FontDescription diff,
            FontDescription application,
            FontDescription commit,
            FontDescription monospace)
        {
            SetCurrentDiffFont(page, diff);
            SetCurrentApplicationFont(page, application);
            SetCurrentCommitFont(page, commit);
            SetCurrentMonospaceFont(page, monospace);
        }
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "diffFontDialog")]
    private static extern ref readonly FontDialog DiffFontDialog(AppearanceFontsSettingsPage page);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SetCurrentDiffFont")]
    private static extern void SetCurrentDiffFont(AppearanceFontsSettingsPage page, FontDescription newFont);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SetCurrentApplicationFont")]
    private static extern void SetCurrentApplicationFont(AppearanceFontsSettingsPage page, FontDescription newFont);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SetCurrentCommitFont")]
    private static extern void SetCurrentCommitFont(AppearanceFontsSettingsPage page, FontDescription newFont);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SetCurrentMonospaceFont")]
    private static extern void SetCurrentMonospaceFont(AppearanceFontsSettingsPage page, FontDescription newFont);
}
