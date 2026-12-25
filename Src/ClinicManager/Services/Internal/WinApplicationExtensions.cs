using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win;

namespace ClinicManager.Services.Internal;

public static class WinApplicationExtensions {
    extension(WinApplication application) {
        /// <summary>
        /// Centers the main Ribbon window and all top-level popup/logon windows
        /// without restoring saved user positions.
        /// </summary>
        public WinApplication CenterAllWindows() {
            if (application is null) {
                throw new ArgumentNullException(nameof(application));
            }

            application.CustomizeTemplate += (_, e) => {
                if (e.Template is not Form form || !form.TopLevel || form.IsMdiChild) {
                    return;
                }

                bool isMainWindow = e.Context == TemplateContext.ApplicationWindow;

                form.Shown += OnFormShown;

                void OnFormShown(object? sender, EventArgs args) {
                    form.Shown -= OnFormShown;

                    if (form.WindowState == FormWindowState.Maximized) {
                        return;
                    }

                    if (isMainWindow) {
                        CenterOnScreen(form, Screen.FromPoint(Cursor.Position));
                    } else {
                        CenterOverOwnerOrScreen(form, application.MainWindow?.Template as Form);
                    }
                }
            };

            return application;
        }

        /// <summary>
        /// Sizes the main Ribbon window to a percentage of the primary screen's working area
        /// and centers it on the primary screen.
        /// </summary>
        public WinApplication CenterMainForm(int percentage = 90) {
            if (application is null) {
                throw new ArgumentNullException(nameof(application));
            }

            if (percentage < 10 || percentage > 100) {
                throw new ArgumentOutOfRangeException(
                    nameof(percentage),
                    percentage,
                    "Percentage must be between 10 and 100.");
            }

            application.CustomizeTemplate += (_, e) => {
                if (e.Context != TemplateContext.ApplicationWindow || e.Template is not Form mainForm) {
                    return;
                }

                mainForm.Shown += OnMainFormShown;

                void OnMainFormShown(object? sender, EventArgs args) {
                    mainForm.Shown -= OnMainFormShown;

                    mainForm.WindowState = FormWindowState.Normal;

                    Screen primaryScreen = Screen.PrimaryScreen ?? Screen.FromControl(mainForm);
                    Rectangle workArea = primaryScreen.WorkingArea;

                    int width = (int)Math.Round(workArea.Width * (percentage / 100.0));
                    int height = (int)Math.Round(workArea.Height * (percentage / 100.0));

                    mainForm.Size = new Size(width, height);
                    CenterOnScreen(mainForm, primaryScreen);
                }
            };

            return application;
        }
    }

    private static void CenterOverOwnerOrScreen(Form popup, Form? mainForm) {
        Form? owner = popup.Owner ?? mainForm;

        if (owner is { Visible: true } && owner.WindowState != FormWindowState.Minimized) {
            Rectangle parentBounds = owner.Bounds;
            int x = parentBounds.Left + (parentBounds.Width - popup.Width) / 2;
            int y = parentBounds.Top + (parentBounds.Height - popup.Height) / 2;

            Rectangle workArea = Screen.FromControl(owner).WorkingArea;
            x = Math.Max(workArea.Left, Math.Min(x, workArea.Right - popup.Width));
            y = Math.Max(workArea.Top, Math.Min(y, workArea.Bottom - popup.Height));

            popup.Location = new Point(x, y);
        } else {
            CenterOnScreen(popup, Screen.FromPoint(Cursor.Position));
        }
    }

    private static void CenterOnScreen(Form form, Screen screen) {
        Rectangle workArea = screen.WorkingArea;
        int x = workArea.Left + Math.Max(0, (workArea.Width - form.Width) / 2);
        int y = workArea.Top + Math.Max(0, (workArea.Height - form.Height) / 2);
        form.Location = new Point(x, y);
    }
}
