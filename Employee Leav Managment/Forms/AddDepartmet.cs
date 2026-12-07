using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    public partial class AddDepartmet : Form
    {
        public AddDepartmet()
        {
            InitializeComponent();
            btnSave.Click += SaveDepartment;
            btnCancel.Click += CloseForm;
        }

        public string Code => textCode.Text.Trim();
        public string DepartmentName => textName.Text.Trim();
        public string HeadName => textHead.Text.Trim();
        public int ActivePersonnel => int.TryParse(textPersonnel.Text.Trim(), out int value) ? value : 0;

        private void SaveDepartment(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(DepartmentName))
            {
                MessageBox.Show(this, "Department code and name are required.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CloseForm(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
