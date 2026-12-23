
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace ClinicManager.E2E.Tests.Views;

public class LoginWindow(FrameworkAutomationElementBase element) : Window(element)
{
    public WindowVisualState WindowState
    {
        get => Patterns.Window.Pattern.WindowVisualState;
        set => Patterns.Window.Pattern.SetWindowVisualState(value);
    }
}

