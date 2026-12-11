using GitCommands;
using GitExtensionsTests;
using NUnit.Framework.Interfaces;

[assembly: TranslationSettingIsolation]

namespace GitExtensionsTests;

/// <summary>
///  Restores the language setting after every test. Closing the language chooser without a choice
///  selects English, as it does in the application; every view that a later test builds would then
///  show the English catalog's texts instead of its own.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly)]
internal sealed class TranslationSettingIsolationAttribute : Attribute, ITestAction
{
    private string _translation = string.Empty;

    public ActionTargets Targets => ActionTargets.Test;

    public void BeforeTest(ITest test)
    {
        _translation = AppSettings.Translation.Value;
    }

    public void AfterTest(ITest test)
    {
        if (AppSettings.Translation.Value != _translation)
        {
            AppSettings.Translation.Value = _translation;
        }
    }
}
