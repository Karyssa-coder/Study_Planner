namespace Study_Planner.WinForms
{
    partial class ReviewerForm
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            menuNew = new ToolStripMenuItem();
            menuOpen = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem1 = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            menuAbout = new ToolStripMenuItem();
            panel1 = new Panel();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            dtpDate = new DateTimePicker();
            label4 = new Label();
            txtSubject = new TextBox();
            label3 = new Label();
            txtTopic = new TextBox();
            label2 = new Label();
            rbExam = new RadioButton();
            rbQuiz = new RadioButton();
            label1 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            txtNotes = new RichTextBox();
            panel3 = new Panel();
            lblReminder = new Label();
            label6 = new Label();
            lstNotes = new ListBox();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.DarkSeaGreen;
            menuStrip1.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1275, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuNew, menuOpen, saveToolStripMenuItem, menuExit });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(69, 24);
            fileToolStripMenuItem.Text = "File";
            fileToolStripMenuItem.TextDirection = ToolStripTextDirection.Horizontal;
            // 
            // menuNew
            // 
            menuNew.Name = "menuNew";
            menuNew.ShortcutKeys = Keys.Control | Keys.N;
            menuNew.Size = new Size(270, 34);
            menuNew.Text = "New";
            menuNew.Click += menuNew_Click;
            // 
            // menuOpen
            // 
            menuOpen.Name = "menuOpen";
            menuOpen.ShortcutKeys = Keys.Control | Keys.O;
            menuOpen.Size = new Size(270, 34);
            menuOpen.Text = "Open";
            menuOpen.Click += menuOpen_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(270, 34);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += btnSave_Click;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(270, 34);
            menuExit.Text = "Exit";
            menuExit.Click += menuExit_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addToolStripMenuItem, editToolStripMenuItem1, deleteToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(69, 24);
            editToolStripMenuItem.Text = "Edit";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(174, 34);
            addToolStripMenuItem.Text = "Add";
            addToolStripMenuItem.Click += btnAdd_Click;
            // 
            // editToolStripMenuItem1
            // 
            editToolStripMenuItem1.Name = "editToolStripMenuItem1";
            editToolStripMenuItem1.Size = new Size(174, 34);
            editToolStripMenuItem1.Text = "Edit";
            editToolStripMenuItem1.Click += btnEdit_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(174, 34);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += btnDelete_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuAbout });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(69, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // menuAbout
            // 
            menuAbout.Name = "menuAbout";
            menuAbout.Size = new Size(270, 34);
            menuAbout.Text = "About";
            menuAbout.Click += menuAbout_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(dtpDate);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtSubject);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtTopic);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(rbExam);
            panel1.Controls.Add(rbQuiz);
            panel1.Location = new Point(27, 76);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(573, 186);
            panel1.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.Yellow;
            btnSave.Location = new Point(446, 67);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Teal;
            btnDelete.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.MintCream;
            btnDelete.Location = new Point(315, 67);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.YellowGreen;
            btnEdit.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.Ivory;
            btnEdit.Location = new Point(446, 17);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ButtonHighlight;
            btnAdd.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Olive;
            btnAdd.Location = new Point(315, 17);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(315, 145);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(243, 31);
            dtpDate.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkGreen;
            label4.Location = new Point(305, 122);
            label4.Name = "label4";
            label4.Size = new Size(208, 21);
            label4.TabIndex = 6;
            label4.Text = "Date of Quiz/Exam:";
            // 
            // txtSubject
            // 
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSubject.Location = new Point(24, 145);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(251, 28);
            txtSubject.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGreen;
            label3.Location = new Point(13, 122);
            label3.Name = "label3";
            label3.Size = new Size(98, 21);
            label3.TabIndex = 4;
            label3.Text = "Subject:";
            // 
            // txtTopic
            // 
            txtTopic.BorderStyle = BorderStyle.FixedSingle;
            txtTopic.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTopic.Location = new Point(24, 71);
            txtTopic.Multiline = true;
            txtTopic.Name = "txtTopic";
            txtTopic.Size = new Size(251, 46);
            txtTopic.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(13, 46);
            label2.Name = "label2";
            label2.Size = new Size(186, 21);
            label2.TabIndex = 2;
            label2.Text = "Topic to Review:";
            // 
            // rbExam
            // 
            rbExam.AutoSize = true;
            rbExam.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbExam.ForeColor = Color.DarkGreen;
            rbExam.Location = new Point(152, 10);
            rbExam.Name = "rbExam";
            rbExam.Size = new Size(123, 25);
            rbExam.TabIndex = 1;
            rbExam.TabStop = true;
            rbExam.Text = "For Exam";
            rbExam.UseVisualStyleBackColor = true;
            rbExam.CheckedChanged += rbExam_CheckedChanged;
            // 
            // rbQuiz
            // 
            rbQuiz.AutoSize = true;
            rbQuiz.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbQuiz.ForeColor = Color.DarkGreen;
            rbQuiz.Location = new Point(13, 10);
            rbQuiz.Name = "rbQuiz";
            rbQuiz.Size = new Size(123, 25);
            rbQuiz.TabIndex = 0;
            rbQuiz.TabStop = true;
            rbQuiz.Text = "For Quiz";
            rbQuiz.UseVisualStyleBackColor = true;
            rbQuiz.CheckedChanged += rbQuiz_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.OliveDrab;
            label1.Location = new Point(27, 41);
            label1.Name = "label1";
            label1.Size = new Size(124, 27);
            label1.TabIndex = 2;
            label1.Text = "Reviewer";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Ivory;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtNotes);
            panel2.Location = new Point(27, 268);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(573, 218);
            panel2.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkGreen;
            label5.Location = new Point(226, 10);
            label5.Name = "label5";
            label5.Size = new Size(120, 21);
            label5.TabIndex = 5;
            label5.Text = "TAKE NOTES";
            // 
            // txtNotes
            // 
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Location = new Point(12, 42);
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtNotes.Size = new Size(546, 166);
            txtNotes.TabIndex = 0;
            txtNotes.Text = "";
            // 
            // panel3
            // 
            panel3.BackColor = Color.PaleGoldenrod;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblReminder);
            panel3.Location = new Point(27, 492);
            panel3.Name = "panel3";
            panel3.Size = new Size(573, 140);
            panel3.TabIndex = 4;
            // 
            // lblReminder
            // 
            lblReminder.BackColor = Color.PaleGoldenrod;
            lblReminder.Dock = DockStyle.Fill;
            lblReminder.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReminder.ForeColor = Color.DarkGreen;
            lblReminder.Location = new Point(0, 0);
            lblReminder.Name = "lblReminder";
            lblReminder.Size = new Size(571, 138);
            lblReminder.TabIndex = 9;
            lblReminder.Text = "Reminder:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Courier New", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.OliveDrab;
            label6.Location = new Point(898, 41);
            label6.Name = "label6";
            label6.Size = new Size(82, 27);
            label6.TabIndex = 6;
            label6.Text = "NOTES";
            // 
            // lstNotes
            // 
            lstNotes.FormattingEnabled = true;
            lstNotes.Location = new Point(625, 76);
            lstNotes.Name = "lstNotes";
            lstNotes.Size = new Size(618, 554);
            lstNotes.TabIndex = 7;
            lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;
            // 
            // ReviewerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(1275, 644);
            Controls.Add(lstNotes);
            Controls.Add(label6);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "ReviewerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ReviewerForm";
            FormClosing += ReviewerForm_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem menuNew;
        private ToolStripMenuItem menuOpen;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem menuAbout;
        private Panel panel1;
        private Label label1;
        private RadioButton rbExam;
        private RadioButton rbQuiz;
        private Label label2;
        private Label label3;
        private TextBox txtTopic;
        private Label label4;
        private TextBox txtSubject;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private DateTimePicker dtpDate;
        private Panel panel2;
        private RichTextBox txtNotes;
        private Label label5;
        private Panel panel3;
        private Label lblReminder;
        private Label label6;
        private ListBox lstNotes;
    }
}