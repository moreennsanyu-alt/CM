using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Templates;

namespace ClinicManager.Controllers;

public class CenterMainFormController : WindowController {
    private const double ScreenPercentage = 0.90;

    protected override void OnActivated() {
        base.OnActivated();
        if (!Window.IsMain) return;

        Window.TemplateChanged += Window_TemplateChanged;
        AttachTemplateEvents(Window.Template);
    }

    private void Window_TemplateChanged(object sender, EventArgs e) {
        AttachTemplateEvents(Window.Template);
    }

    private void AttachTemplateEvents(IFrameTemplate template) {
        if (template is Form && template is ISupportStoreSettings storeSettings) {
            storeSettings.SettingsReloaded -= OnSettingsReloaded;
            storeSettings.SettingsReloaded += OnSettingsReloaded;
        }
    }

    private void OnSettingsReloaded(object sender, EventArgs e) {
        if (sender is not Form form) return;

        if (form.WindowState == FormWindowState.Maximized) {
            form.WindowState = FormWindowState.Normal;
        }

        Rectangle workingArea = Screen.FromControl(form).WorkingArea;

        int width = (int)(workingArea.Width * ScreenPercentage);
        int height = (int)(workingArea.Height * ScreenPercentage);

        form.StartPosition = FormStartPosition.Manual;
        form.Size = new Size(width, height);
        form.Location = new Point(
            workingArea.Left + (workingArea.Width - width) / 2,
            workingArea.Top + (workingArea.Height - height) / 2
        );
    }

    protected override void OnDeactivated() {
        Window.TemplateChanged -= Window_TemplateChanged;
        if (Window.Template is ISupportStoreSettings storeSettings) {
            storeSettings.SettingsReloaded -= OnSettingsReloaded;
        }
        base.OnDeactivated();
    }
}
