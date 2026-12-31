using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;

namespace ClinicManager.Controllers{
    public class CenterAllFormsController : WindowController{
        protected override void OnActivated(){
            base.OnActivated();
            Window.TemplateChanged += Window_TemplateChanged;
            Attach();
        }

        protected override void OnDeactivated(){
            Window.TemplateChanged -= Window_TemplateChanged;
            base.OnDeactivated();
        }

        private void Window_TemplateChanged(object sender, EventArgs e) => Attach();

        private void Attach(){
            if (Window.Template is Form form){
                form.Load -= Form_Load;
                form.Load += Form_Load;
            }
        }

        private static void Form_Load(object sender, EventArgs e){
            var form = (Form)sender;
            if (form.WindowState != FormWindowState.Normal || form.MdiParent != null) return;
            var area = Screen.FromControl(form).WorkingArea;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(
                area.Left + Math.Max(0, (area.Width - form.Width) / 2),
                area.Top + Math.Max(0, (area.Height - form.Height) / 2));
        }
    }
}
