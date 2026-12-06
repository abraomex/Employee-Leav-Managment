using System.Windows.Forms;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    internal static class Ui
    {
        public static bool IsAlive(Form? form)
        {
            return form is not null && !form.IsDisposed && !form.Disposing;
        }

        public static void ShowError(Form owner, string text, string caption = "Error")
        {
            if (!IsAlive(owner))
            {
                return;
            }

            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfo(Form owner, string text, string caption)
        {
            if (!IsAlive(owner))
            {
                return;
            }

            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(Form owner, string text, string caption)
        {
            if (!IsAlive(owner))
            {
                return;
            }

            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
