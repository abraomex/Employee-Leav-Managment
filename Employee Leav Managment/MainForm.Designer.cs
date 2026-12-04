namespace EmployeeLeaveManagment.Desktop
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            Report = new Button();
            Configuration = new Button();
            ClearanceDesk = new Button();
            Approval = new Button();
            LeaveRequests = new Button();
            UserRoles = new Button();
            Departments = new Button();
            Employee = new Button();
            dashbord = new Button();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            display = new GroupBox();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(Report);
            panel1.Controls.Add(Configuration);
            panel1.Controls.Add(ClearanceDesk);
            panel1.Controls.Add(Approval);
            panel1.Controls.Add(LeaveRequests);
            panel1.Controls.Add(UserRoles);
            panel1.Controls.Add(Departments);
            panel1.Controls.Add(Employee);
            panel1.Controls.Add(dashbord);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 84);
            panel1.Name = "panel1";
            panel1.Size = new Size(160, 464);
            panel1.TabIndex = 0;
            // 
            // Report
            // 
            Report.Dock = DockStyle.Top;
            Report.FlatStyle = FlatStyle.Flat;
            Report.ForeColor = Color.Black;
            Report.Location = new Point(0, 292);
            Report.Name = "Report";
            Report.Size = new Size(160, 35);
            Report.TabIndex = 0;
            Report.Text = "Report";
            Report.UseVisualStyleBackColor = true;
            Report.Click += Report_Click_1;
            // 
            // Configuration
            // 
            Configuration.Dock = DockStyle.Top;
            Configuration.FlatStyle = FlatStyle.Flat;
            Configuration.ForeColor = Color.Black;
            Configuration.Location = new Point(0, 257);
            Configuration.Name = "Configuration";
            Configuration.Size = new Size(160, 35);
            Configuration.TabIndex = 0;
            Configuration.Text = "Configration";
            Configuration.UseVisualStyleBackColor = true;
            Configuration.Click += Configuration_Click_1;
            // 
            // ClearanceDesk
            // 
            ClearanceDesk.Dock = DockStyle.Top;
            ClearanceDesk.FlatStyle = FlatStyle.Flat;
            ClearanceDesk.ForeColor = Color.Black;
            ClearanceDesk.Location = new Point(0, 222);
            ClearanceDesk.Name = "ClearanceDesk";
            ClearanceDesk.Size = new Size(160, 35);
            ClearanceDesk.TabIndex = 0;
            ClearanceDesk.Text = "Clearance Desk";
            ClearanceDesk.UseVisualStyleBackColor = true;
            ClearanceDesk.Click += ClearanceDesk_Click_1;
            // 
            // Approval
            // 
            Approval.Dock = DockStyle.Top;
            Approval.FlatStyle = FlatStyle.Flat;
            Approval.ForeColor = Color.Black;
            Approval.Location = new Point(0, 185);
            Approval.Name = "Approval";
            Approval.Size = new Size(160, 37);
            Approval.TabIndex = 0;
            Approval.Text = "Approval";
            Approval.UseVisualStyleBackColor = true;
            Approval.Click += Approval_Click_1;
            // 
            // LeaveRequests
            // 
            LeaveRequests.Dock = DockStyle.Top;
            LeaveRequests.FlatStyle = FlatStyle.Flat;
            LeaveRequests.ForeColor = Color.Black;
            LeaveRequests.Location = new Point(0, 148);
            LeaveRequests.Name = "LeaveRequests";
            LeaveRequests.Size = new Size(160, 37);
            LeaveRequests.TabIndex = 0;
            LeaveRequests.Text = "Leave Request";
            LeaveRequests.UseVisualStyleBackColor = true;
            LeaveRequests.Click += LeaveRequests_Click_1;
            // 
            // UserRoles
            // 
            UserRoles.Dock = DockStyle.Top;
            UserRoles.FlatStyle = FlatStyle.Flat;
            UserRoles.ForeColor = Color.Black;
            UserRoles.Location = new Point(0, 111);
            UserRoles.Name = "UserRoles";
            UserRoles.Size = new Size(160, 37);
            UserRoles.TabIndex = 0;
            UserRoles.Text = "User Role";
            UserRoles.UseVisualStyleBackColor = true;
            UserRoles.Click += UserRoles_Click_1;
            // 
            // Departments
            // 
            Departments.Dock = DockStyle.Top;
            Departments.FlatStyle = FlatStyle.Flat;
            Departments.ForeColor = Color.Black;
            Departments.Location = new Point(0, 74);
            Departments.Name = "Departments";
            Departments.Size = new Size(160, 37);
            Departments.TabIndex = 0;
            Departments.Text = "Departments";
            Departments.UseVisualStyleBackColor = true;
            Departments.Click += Departments_Click_1;
            // 
            // Employee
            // 
            Employee.Dock = DockStyle.Top;
            Employee.FlatStyle = FlatStyle.Flat;
            Employee.ForeColor = Color.Black;
            Employee.Location = new Point(0, 37);
            Employee.Name = "Employee";
            Employee.Size = new Size(160, 37);
            Employee.TabIndex = 0;
            Employee.Text = "Employee";
            Employee.UseVisualStyleBackColor = true;
            Employee.Click += Employee_Click_1;
            // 
            // dashbord
            // 
            dashbord.Dock = DockStyle.Top;
            dashbord.FlatStyle = FlatStyle.Flat;
            dashbord.ForeColor = Color.Black;
            dashbord.Location = new Point(0, 0);
            dashbord.Name = "dashbord";
            dashbord.Size = new Size(160, 37);
            dashbord.TabIndex = 0;
            dashbord.Text = "Dashbord";
            dashbord.UseVisualStyleBackColor = true;
            dashbord.Click += dashbord_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(969, 84);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "System";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 48);
            label2.Name = "label2";
            label2.Size = new Size(105, 15);
            label2.TabIndex = 1;
            label2.Text = "Leave Managment";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 33);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 0;
            label1.Text = "ELMS";
            label1.Click += label1_Click;
            // 
            // display
            // 
            display.Dock = DockStyle.Fill;
            display.Location = new Point(160, 84);
            display.Name = "display";
            display.Size = new Size(809, 464);
            display.TabIndex = 2;
            display.TabStop = false;
            display.Text = "Bord";
            display.Enter += display_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 548);
            Controls.Add(display);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Button Report;
        private Button Configuration;
        private Button ClearanceDesk;
        private Button Approval;
        private Button LeaveRequests;
        private Button UserRoles;
        private Button Departments;
        private Button Employee;
        private Button dashbord;
        private Label label1;
        private Label label2;
        private GroupBox display;
    }
}
