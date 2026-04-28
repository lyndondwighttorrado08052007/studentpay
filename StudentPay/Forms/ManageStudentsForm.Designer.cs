namespace StudentPay.Forms
{
    partial class ManageStudentsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            label1 = new Label();
            btnLogout = new FontAwesome.Sharp.IconButton();
            btnReports = new FontAwesome.Sharp.IconButton();
            btnFees = new FontAwesome.Sharp.IconButton();
            btnPayments = new FontAwesome.Sharp.IconButton();
            btnStudents = new FontAwesome.Sharp.IconButton();
            lblTitle = new Label();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(33, 47, 61);
            panelSidebar.Controls.Add(iconPictureBox2);
            panelSidebar.Controls.Add(label1);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnFees);
            panelSidebar.Controls.Add(btnPayments);
            panelSidebar.Controls.Add(btnStudents);
            panelSidebar.Controls.Add(lblTitle);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 524);
            panelSidebar.TabIndex = 9;
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.BackColor = Color.Transparent;
            iconPictureBox2.Dock = DockStyle.Top;
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.UserGear;
            iconPictureBox2.IconColor = Color.White;
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.IconSize = 82;
            iconPictureBox2.Location = new Point(0, 0);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(220, 82);
            iconPictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox2.TabIndex = 5;
            iconPictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 125);
            label1.Name = "label1";
            label1.Size = new Size(183, 19);
            label1.TabIndex = 4;
            label1.Text = "School Management System";
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 15F);
            btnLogout.ForeColor = Color.White;
            btnLogout.IconChar = FontAwesome.Sharp.IconChar.SignOut;
            btnLogout.IconColor = Color.White;
            btnLogout.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLogout.IconSize = 40;
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(0, 457);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(20, 0, 0, 0);
            btnLogout.Size = new Size(217, 45);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 15F);
            btnReports.ForeColor = Color.White;
            btnReports.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            btnReports.IconColor = Color.White;
            btnReports.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReports.IconSize = 40;
            btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnReports.Location = new Point(0, 317);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(20, 0, 0, 0);
            btnReports.Size = new Size(217, 45);
            btnReports.TabIndex = 2;
            btnReports.Text = "Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReports.UseVisualStyleBackColor = true;
            // 
            // btnFees
            // 
            btnFees.FlatAppearance.BorderSize = 0;
            btnFees.FlatStyle = FlatStyle.Flat;
            btnFees.Font = new Font("Segoe UI", 15F);
            btnFees.ForeColor = Color.White;
            btnFees.IconChar = FontAwesome.Sharp.IconChar.MoneyBills;
            btnFees.IconColor = Color.White;
            btnFees.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnFees.IconSize = 40;
            btnFees.ImageAlign = ContentAlignment.MiddleLeft;
            btnFees.Location = new Point(3, 266);
            btnFees.Name = "btnFees";
            btnFees.Padding = new Padding(20, 0, 0, 0);
            btnFees.Size = new Size(217, 45);
            btnFees.TabIndex = 2;
            btnFees.Text = "Fees";
            btnFees.TextAlign = ContentAlignment.MiddleLeft;
            btnFees.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFees.UseVisualStyleBackColor = true;
            // 
            // btnPayments
            // 
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 15F);
            btnPayments.ForeColor = Color.White;
            btnPayments.IconChar = FontAwesome.Sharp.IconChar.CreditCard;
            btnPayments.IconColor = Color.White;
            btnPayments.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPayments.IconSize = 40;
            btnPayments.ImageAlign = ContentAlignment.MiddleLeft;
            btnPayments.Location = new Point(3, 215);
            btnPayments.Name = "btnPayments";
            btnPayments.Padding = new Padding(20, 0, 0, 0);
            btnPayments.Size = new Size(217, 45);
            btnPayments.TabIndex = 2;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPayments.UseVisualStyleBackColor = true;
            // 
            // btnStudents
            // 
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI", 15F);
            btnStudents.ForeColor = Color.White;
            btnStudents.IconChar = FontAwesome.Sharp.IconChar.UserGraduate;
            btnStudents.IconColor = Color.White;
            btnStudents.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnStudents.IconSize = 40;
            btnStudents.ImageAlign = ContentAlignment.MiddleLeft;
            btnStudents.Location = new Point(3, 164);
            btnStudents.Name = "btnStudents";
            btnStudents.Padding = new Padding(20, 0, 0, 0);
            btnStudents.Size = new Size(217, 45);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "Students";
            btnStudents.TextAlign = ContentAlignment.MiddleLeft;
            btnStudents.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStudents.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(65, 85);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(73, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SMS";
            // 
            // ManageStudentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(773, 524);
            Controls.Add(panelSidebar);
            Name = "ManageStudentsForm";
            Text = "ManageStudentsForm";
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private Label label1;
        private FontAwesome.Sharp.IconButton btnLogout;
        private FontAwesome.Sharp.IconButton btnReports;
        private FontAwesome.Sharp.IconButton btnFees;
        private FontAwesome.Sharp.IconButton btnPayments;
        private FontAwesome.Sharp.IconButton btnStudents;
        private Label lblTitle;
    }
}