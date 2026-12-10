using System;
using System.Drawing;
using System.Windows.Forms;
using EmployeeLeaveManagment.Contracts;
using EmployeeLeaveManagment.Desktop.DTOs;

namespace EmployeeLeaveManagment.Desktop.Forms
{
    internal sealed class LeaveRequestReviewDialog : Form
    {
        public bool ShouldCancel { get; private set; }

        public LeaveRequestReviewDialog(LeaveRequestDto request)
        {
            Text = "Leave Request";
            ClientSize = new Size(460, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            System.Text.StringBuilder info = new();
            info.AppendLine($"Request: {request.RequestNumber}");
            info.AppendLine($"Employee: {request.EmployeeName}");
            info.AppendLine($"Leave type: {request.LeaveTypeName}");
            info.AppendLine($"Dates: {request.StartDate:dd/MM/yyyy} - {request.EndDate:dd/MM/yyyy} ({request.Days} day(s))");
            info.AppendLine($"Status: {request.Status}");
            if (!string.IsNullOrWhiteSpace(request.Reason))
            {
                info.AppendLine();
                info.AppendLine("Reason:");
                info.AppendLine(request.Reason);
            }

            TextBox infoTextBox = new()
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(20, 20),
                Size = new Size(420, 280),
                Text = info.ToString()
            };

            Button closeButton = new()
            {
                DialogResult = DialogResult.Cancel,
                Location = new Point(255, 320),
                Size = new Size(85, 32),
                Text = "Close"
            };

            Button cancelRequestButton = new()
            {
                Location = new Point(350, 320),
                Size = new Size(90, 32),
                Text = "Cancel Req",
                Enabled = !string.Equals(request.Status, LeaveRequestStatus.Cancelled, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(request.Status, LeaveRequestStatus.Completed, StringComparison.OrdinalIgnoreCase)
            };
            cancelRequestButton.Click += (_, _) =>
            {
                DialogResult confirm = MessageBox.Show(this, "Cancel this leave request?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    ShouldCancel = true;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            Controls.Add(infoTextBox);
            Controls.Add(closeButton);
            Controls.Add(cancelRequestButton);
            AcceptButton = closeButton;
            CancelButton = closeButton;
        }
    }
}
