using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;

namespace ClinicManager.Controllers {
    public class CenterAllFormsController : WindowController {
        public CenterAllFormsController() {
            TargetWindowType = WindowType.Any;
        }

        protected override void OnActivated() {
            base.OnActivated();
            Window.TemplateChanged += Window_TemplateChanged;
            Attach();
        }

        protected override void OnDeactivated() {
            Window.TemplateChanged -= Window_TemplateChanged;
            if (Window.Template is Form form) {
                form.Shown -= Form_Shown;
            }
            base.OnDeactivated();
        }

        private void Window_TemplateChanged(object sender, EventArgs e) => Attach();

        private void Attach() {
            if (Window.Template is Form form) {
                form.StartPosition = FormStartPosition.Manual;
                form.Shown -= Form_Shown;
                form.Shown += Form_Shown;
            }
        }

        private static void Form_Shown(object sender, EventArgs e) {
            var form = (Form)sender;
            if (form.IsDisposed) return;

            form.BeginInvoke(new Action(() => {
                if (form.IsDisposed || form.WindowState != FormWindowState.Normal) {
                    return;
                }

                var area = Screen.FromControl(form).WorkingArea;
                form.Location = new Point(
                    area.Left + Math.Max(0, (area.Width - form.Width) / 2),
                    area.Top + Math.Max(0, (area.Height - form.Height) / 2)
                );
            }));
        }
    }
}
