using System;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win.Templates;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;

public class OfficeNavigationBarCustomizationController : WindowController {
    private void Frame_TemplateChanged(object sender, EventArgs e) {
        if(Frame.Template is Form form) {
            form.Load += Form_Load;
        }
    }
    private void Form_Load(object sender, EventArgs e) {
        if(sender is IOfficeNavigationBarHolder holder) {
            var bar = holder.OfficeNavigationBar;
            bar.Compact = false;
            bar.ViewMode = OfficeNavigationBarViewMode.Tab;
            bar.OptionsTabView.LineThickness = 4;
            bar.CustomizationButtonVisibility = CustomizationButtonVisibility.Hidden;
            bar.MaxItemCount = 12;
        }
    }
    protected override void OnActivated() {
        base.OnActivated();
        Frame.TemplateChanged += Frame_TemplateChanged;
    }
    protected override void OnDeactivated() {
        Frame.TemplateChanged -= Frame_TemplateChanged;
        base.OnDeactivated();
    }

    public OfficeNavigationBarCustomizationController() {
        TargetWindowType = WindowType.Main;
    }
}
