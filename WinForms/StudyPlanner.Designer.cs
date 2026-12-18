namespace Study_Planner.WinForms
{
    partial class StudyPlanner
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
            lblTitle = new Label();
            lblUserName = new Label();
            lblSubtitle = new Label();
            tlpCards = new TableLayoutPanel();
            btnActivity = new Button();
            btnProject = new Button();
            btnAssignment = new Button();
            btnReviewer = new Button();
            btnLogOut = new Button();
            tlpCards.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Ivory;
            lblTitle.Font = new Font("Courier New", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.OliveDrab;
            lblTitle.Location = new Point(224, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(620, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WELCOME to STUDY PLANNER!";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Courier New", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.DarkOrange;
            lblUserName.Location = new Point(455, 104);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(167, 36);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "UserName";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Courier New", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.OliveDrab;
            lblSubtitle.Location = new Point(217, 156);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(626, 31);
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Text = "What would you like to do for today?";
            // 
            // tlpCards
            // 
            tlpCards.ColumnCount = 2;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCards.Controls.Add(btnActivity, 0, 0);
            tlpCards.Controls.Add(btnProject, 1, 0);
            tlpCards.Controls.Add(btnAssignment, 0, 1);
            tlpCards.Controls.Add(btnReviewer, 1, 1);
            tlpCards.Location = new Point(99, 230);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 2;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpCards.Size = new Size(847, 297);
            tlpCards.TabIndex = 4;
            // 
            // btnActivity
            // 
            btnActivity.BackColor = SystemColors.ButtonHighlight;
            btnActivity.Dock = DockStyle.Fill;
            btnActivity.FlatStyle = FlatStyle.Flat;
            btnActivity.Font = new Font("Courier New", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActivity.ForeColor = Color.Olive;
            btnActivity.Location = new Point(3, 3);
            btnActivity.Name = "btnActivity";
            btnActivity.Size = new Size(417, 142);
            btnActivity.TabIndex = 6;
            btnActivity.Text = "Activity";
            btnActivity.UseVisualStyleBackColor = false;
            btnActivity.Click += btnActivity_Click;
            // 
            // btnProject
            // 
            btnProject.BackColor = Color.YellowGreen;
            btnProject.Dock = DockStyle.Fill;
            btnProject.FlatStyle = FlatStyle.Flat;
            btnProject.Font = new Font("Courier New", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProject.ForeColor = Color.Ivory;
            btnProject.Location = new Point(426, 3);
            btnProject.Name = "btnProject";
            btnProject.Size = new Size(418, 142);
            btnProject.TabIndex = 1;
            btnProject.Text = "Project";
            btnProject.UseVisualStyleBackColor = false;
            btnProject.Click += btnProject_Click;
            // 
            // btnAssignment
            // 
            btnAssignment.BackColor = Color.Teal;
            btnAssignment.Dock = DockStyle.Fill;
            btnAssignment.FlatStyle = FlatStyle.Flat;
            btnAssignment.Font = new Font("Courier New", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssignment.ForeColor = Color.MintCream;
            btnAssignment.Location = new Point(3, 151);
            btnAssignment.Name = "btnAssignment";
            btnAssignment.Size = new Size(417, 143);
            btnAssignment.TabIndex = 2;
            btnAssignment.Text = "Assignment";
            btnAssignment.UseVisualStyleBackColor = false;
            btnAssignment.Click += btnAssignment_Click;
            // 
            // btnReviewer
            // 
            btnReviewer.BackColor = Color.SeaGreen;
            btnReviewer.Dock = DockStyle.Fill;
            btnReviewer.FlatStyle = FlatStyle.Flat;
            btnReviewer.Font = new Font("Courier New", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReviewer.ForeColor = Color.Yellow;
            btnReviewer.Location = new Point(426, 151);
            btnReviewer.Name = "btnReviewer";
            btnReviewer.Size = new Size(418, 143);
            btnReviewer.TabIndex = 3;
            btnReviewer.Text = "Reviewer";
            btnReviewer.UseVisualStyleBackColor = false;
            btnReviewer.Click += btnReviewer_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.SlateGray;
            btnLogOut.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = SystemColors.ButtonHighlight;
            btnLogOut.Location = new Point(870, 542);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(163, 38);
            btnLogOut.TabIndex = 5;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // Study_Planner
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(1046, 590);
            Controls.Add(btnLogOut);
            Controls.Add(tlpCards);
            Controls.Add(lblSubtitle);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Name = "Study_Planner";
            Padding = new Padding(10, 80, 10, 60);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Study Planner";
            FormClosing += Study_Planner_FormClosing;
            tlpCards.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUserName;
        private Label lblSubtitle;
        private TableLayoutPanel tlpCards;
        private Button btnProject;
        private Button btnAssignment;
        private Button btnReviewer;
        private Button btnLogOut;
        private Button btnActivity;
    }
}