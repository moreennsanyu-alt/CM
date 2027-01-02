using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Win.Core;
using DevExpress.ExpressApp.Win.Templates;
using ClinicManager.Module.Attributes;

namespace ClinicManager.Controllers;

public class ModalDetailWindowBehaviorController : ViewController<DetailView> {
    private ModificationsController modificationsController;
    private OpenInModalWindowAttribute modalAttribute;

    protected override void OnActivated() {
        base.OnActivated();

        // Only apply to non-main windows using full TemplateContext.View
        if (Frame is not WinWindow winWindow || winWindow.IsMain || Frame.Context != TemplateContext.View) {
            return;
        }

        modalAttribute = View.ObjectTypeInfo?.FindAttribute<OpenInModalWindowAttribute>(true);
        if (modalAttribute == null) {
            return;
        }

        // 1. Disable FormStateModelSynchronizer and position the Form
        if (winWindow.Form != null) {
            SetupModalForm(winWindow);
        } else {
            winWindow.TemplateChanged += WinWindow_TemplateChanged;
        }

        // 2. Auto-close when clicking "Save" (without affecting "Save and New")
        modificationsController = Frame.GetController<ModificationsController>();
        if (modificationsController != null) {
            modificationsController.SaveAction.Executed += SaveAction_Executed;
        }
    }

    private void WinWindow_TemplateChanged(object sender, EventArgs e) {
        if (sender is WinWindow winWindow && winWindow.Form != null) {
            winWindow.TemplateChanged -= WinWindow_TemplateChanged;
            SetupModalForm(winWindow);
        }
    }

    private void SetupModalForm(WinWindow winWindow) {
        // Prevent FormStateModelSynchronizer on XtraFormTemplateBase from saving/loading X/Y/Width/Height
        if (winWindow.Template is XtraFormTemplateBase templateBase && templateBase.ModelSynchronizationManager != null) {
            var synchronizers = templateBase.ModelSynchronizationManager.ModelSynchronizableComponents
                .OfType<FormStateModelSynchronizer>()
                .ToList();

            foreach (var sync in synchronizers) {
                sync.Model = null;
                templateBase.ModelSynchronizationManager.ModelSynchronizableComponents.Remove(sync);
            }
        }

        Form form = winWindow.Form;
        if (form == null) return;

        void PositionForm() {
            if (form.IsDisposed) return;

            Rectangle workArea = Screen.FromControl(form).WorkingArea;
            int width = (int)(workArea.Width * (modalAttribute.WidthPercent / 100.0));
            int height = (int)(workArea.Height * (modalAttribute.HeightPercent / 100.0));

            form.WindowState = FormWindowState.Normal;
            form.StartPosition = FormStartPosition.Manual;
            form.Bounds = new Rectangle(
                workArea.Left + (workArea.Width - width) / 2,
                workArea.Top + (workArea.Height - height) / 2,
                width,
                height
            );
        }

        PositionForm();
        form.Shown += (_, _) => form.BeginInvoke((Action)PositionForm);
    }

    private void SaveAction_Executed(object sender, ActionBaseEventArgs e) {
        View?.Close();
    }

    protected override void OnDeactivated() {
        if (Frame is WinWindow winWindow) {
            winWindow.TemplateChanged -= WinWindow_TemplateChanged;
        }
        if (modificationsController != null) {
            modificationsController.SaveAction.Executed -= SaveAction_Executed;
        }
        base.OnDeactivated();
    }
}
