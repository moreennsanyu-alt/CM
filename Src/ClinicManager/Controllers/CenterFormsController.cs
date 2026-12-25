using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.ExpressApp;

namespace ClinicManager.Controllers;

public class CenterFormsController : WindowController
{
    protected override void OnActivated()
    {
        base.OnActivated();
        Window.TemplateChanged += Window_TemplateChanged;
        Attach();
    }

    protected override void OnDeactivated()
    {
        Window.TemplateChanged -= Window_TemplateChanged;
        base.OnDeactivated();
    }

    private void Window_TemplateChanged(object sender, EventArgs e) => Attach();

    private void Attach()
    {
        if (Window.Template is Form form)
        {
            form.Shown -= Form_Shown;
            form.Shown += Form_Shown;
        }
    }

    private void Form_Shown(object sender, EventArgs e)
    {
        var form = (Form)sender;
        // Remove this line to leave maximized forms maximized
        form.WindowState = FormWindowState.Normal;

        Rectangle area;
        if (form.MdiParent != null)
        {
            var client = form.MdiParent.Controls.OfType<MdiClient>().First();
            area = client.ClientRectangle;
        }
        else
        {
            area = Screen.FromControl(form).WorkingArea;
        }

        form.Location = new Point(
            area.X + Math.Max(0, (area.Width - form.Width) / 2),
            area.Y + Math.Max(0, (area.Height - form.Height) / 2));
    }
}
