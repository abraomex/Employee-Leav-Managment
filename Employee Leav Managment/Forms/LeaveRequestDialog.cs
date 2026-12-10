using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    internal sealed class LeaveRequestDialog : Form
    {
        private readonly ComboBox employeeComboBox = new();
        private readonly ComboBox leaveTypeComboBox = new();
        private readonly DateTimePicker startDatePicker = new();
        private readonly DateTimePicker endDatePicker = new();
        private readonly TextBox reasonTextBox = new();

        public int EmployeeId => employeeComboBox.SelectedValue is int id ? id : 0;
        public int LeaveTypeId => leaveTypeComboBox.SelectedValue is int id ? id : 0;
        public DateTime StartDate => startDatePicker.Value.Date;
        public DateTime EndDate => endDatePicker.Value.Date;
        public string Reason => reasonTextBox.Text.Trim();

        public LeaveRequestDialog(List<EmployeeDto> employees, List<LeaveTypeDto> leaveTypes)
        {
            Text = "New Leave Request";
            ClientSize = new Size(420, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            employeeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            employeeComboBox.DisplayMember = "FullName";
            employeeComboBox.ValueMember = "Id";
            employeeComboBox.DataSource = employees;
            if (employees.Count > 0)
            {
                employeeComboBox.SelectedIndex = 0;
            }

            leaveTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            leaveTypeComboBox.DisplayMember = "Name";
            leaveTypeComboBox.ValueMember = "Id";
            leaveTypeComboBox.DataSource = leaveTypes;
            if (leaveTypes.Count > 0)
            {
                leaveTypeComboBox.SelectedIndex = 0;
            }

            startDatePicker.Format = DateTimePickerFormat.Short;
            endDatePicker.Format = DateTimePickerFormat.Short;
            endDatePicker.Value = DateTime.Today.AddDays(1);

            reasonTextBox.Multiline = true;
            reasonTextBox.ScrollBars = ScrollBars.Vertical;

            AddField("Employee", employeeComboBox, 20);
            AddField("Leave type", leaveTypeComboBox, 65);
            AddField("Start date", startDatePicker, 110);
            AddField("End date", endDatePicker, 155);
            AddField("Reason", reasonTextBox, 200);

            Button cancelButton = new()
            {
                DialogResult = DialogResult.Cancel,
                Location = new Point(220, 275),
                Size = new Size(80, 30),
                Text = "Cancel"
            };
            Button submitButton = new()
            {
                Location = new Point(310, 275),
                Size = new Size(90, 30),
                Text = "Submit"
            };
            submitButton.Click += SubmitButton_Click;

            Controls.Add(cancelButton);
            Controls.Add(submitButton);
            AcceptButton = submitButton;
            CancelButton = cancelButton;
        }

        private void AddField(string labelText, Control control, int top)
        {
            Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(20, top + 5),
                Text = labelText
            });

            control.Location = new Point(120, top);
            control.Size = new Size(280, labelText == "Reason" ? 60 : 27);
            Controls.Add(control);
        }

        private void SubmitButton_Click(object? sender, EventArgs e)
        {
            if (EmployeeId == 0 || LeaveTypeId == 0)
            {
                MessageBox.Show(this, "Select an employee and a leave type.", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (EndDate < StartDate)
            {
                MessageBox.Show(this, "The end date must be on or after the start date.", "Invalid dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
