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
        if (template is not Form form) return;

        form.Shown -= Form_Shown;
        form.Shown += Form_Shown;

        if (template is ISupportStoreSettings storeSettings) {
            storeSettings.SettingsReloaded -= OnSettingsReloaded;
            storeSettings.SettingsReloaded += OnSettingsReloaded;
        }
    }

    private void Form_Shown(object sender, EventArgs e) {
        if (sender is Form form) {
            ApplyBounds(form);
        }
    }

    private void OnSettingsReloaded(object sender, EventArgs e) {
        if (sender is Form form) {
            if (form.IsHandleCreated) {
                form.BeginInvoke(() => ApplyBounds(form));
            } else {
                ApplyBounds(form);
            }
        }
    }

    private static void ApplyBounds(Form form) {
        if (form.IsDisposed) return;

        if (form.WindowState == FormWindowState.Maximized) {
            form.WindowState = FormWindowState.Normal;
        }

        Rectangle workingArea = Screen.FromControl(form).WorkingArea;

        int width = (int)(workingArea.Width * ScreenPercentage);
        int height = (int)(workingArea.Height * ScreenPercentage);

        form.StartPosition = FormStartPosition.Manual;
        form.Bounds = new Rectangle(
            workingArea.Left + (workingArea.Width - width) / 2,
            workingArea.Top + (workingArea.Height - height) / 2,
            width,
            height
        );
    }

    protected override void OnDeactivated() {
        Window.TemplateChanged -= Window_TemplateChanged;
        if (Window.Template is Form form) {
            form.Shown -= Form_Shown;
        }
        if (Window.Template is ISupportStoreSettings storeSettings) {
            storeSettings.SettingsReloaded -= OnSettingsReloaded;
        }
        base.OnDeactivated();
    }
}
