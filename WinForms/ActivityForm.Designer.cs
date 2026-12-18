namespace Study_Planner.WinForms
{
    partial class ActivityForm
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
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            menuNew = new ToolStripMenuItem();
            menuOpen = new ToolStripMenuItem();
            menuSave = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            menuAdd = new ToolStripMenuItem();
            menuEdit = new ToolStripMenuItem();
            menuDelete = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            menuAbout = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtActivity = new TextBox();
            panel1 = new Panel();
            txtSearch = new TextBox();
            txtSubject = new TextBox();
            dtpDeadline = new DateTimePicker();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            panel2 = new Panel();
            lblDue = new Label();
            statusStrip1 = new StatusStrip();
            lblCompleted = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            lblPending = new ToolStripStatusLabel();
            toolStripStatusLabel6 = new ToolStripStatusLabel();
            lblMissed = new ToolStripStatusLabel();
            toolStripStatusLabel9 = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewCheckBoxColumn();
            panel3 = new Panel();
            lblNote = new Label();
            txtNote = new RichTextBox();
            panel4 = new Panel();
            label6 = new Label();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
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
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuNew, menuOpen, menuSave, menuExit });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(69, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // menuNew
            // 
            menuNew.Name = "menuNew";
            menuNew.ShortcutKeys = Keys.Control | Keys.N;
            menuNew.Size = new Size(227, 34);
            menuNew.Text = "New";
            menuNew.Click += menuNew_Click;
            // 
            // menuOpen
            // 
            menuOpen.Name = "menuOpen";
            menuOpen.ShortcutKeys = Keys.Control | Keys.O;
            menuOpen.Size = new Size(227, 34);
            menuOpen.Text = "Open";
            menuOpen.Click += menuOpen_Click;
            // 
            // menuSave
            // 
            menuSave.Name = "menuSave";
            menuSave.ShortcutKeys = Keys.Control | Keys.S;
            menuSave.Size = new Size(227, 34);
            menuSave.Text = "Save";
            menuSave.Click += btnSave_Click;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(227, 34);
            menuExit.Text = "Exit";
            menuExit.Click += menuExit_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuAdd, menuEdit, menuDelete });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(69, 24);
            editToolStripMenuItem.Text = "Edit";
            // 
            // menuAdd
            // 
            menuAdd.Name = "menuAdd";
            menuAdd.Size = new Size(174, 34);
            menuAdd.Text = "Add";
            menuAdd.Click += btnAdd_Click;
            // 
            // menuEdit
            // 
            menuEdit.Name = "menuEdit";
            menuEdit.Size = new Size(174, 34);
            menuEdit.Text = "Edit";
            menuEdit.Click += btnEdit_Click;
            // 
            // menuDelete
            // 
            menuDelete.Name = "menuDelete";
            menuDelete.Size = new Size(174, 34);
            menuDelete.Text = "Delete";
            menuDelete.Click += btnDelete_Click;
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
            menuAbout.Size = new Size(163, 34);
            menuAbout.Text = "About";
            menuAbout.Click += menuAbout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.YellowGreen;
            label1.Location = new Point(18, 39);
            label1.Name = "label1";
            label1.Size = new Size(152, 27);
            label1.TabIndex = 0;
            label1.Text = "Activities";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(6, 14);
            label2.Name = "label2";
            label2.Size = new Size(208, 21);
            label2.TabIndex = 0;
            label2.Text = "Enter an Activity:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGreen;
            label3.Location = new Point(8, 101);
            label3.Name = "label3";
            label3.Size = new Size(98, 21);
            label3.TabIndex = 1;
            label3.Text = "Subject:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkGreen;
            label4.Location = new Point(328, 101);
            label4.Name = "label4";
            label4.Size = new Size(109, 21);
            label4.TabIndex = 2;
            label4.Text = "Deadline:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkGreen;
            label5.Location = new Point(328, 14);
            label5.Name = "label5";
            label5.Size = new Size(87, 21);
            label5.TabIndex = 3;
            label5.Text = "Search:";
            // 
            // txtActivity
            // 
            txtActivity.BorderStyle = BorderStyle.FixedSingle;
            txtActivity.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtActivity.Location = new Point(13, 41);
            txtActivity.Margin = new Padding(3, 2, 3, 2);
            txtActivity.Multiline = true;
            txtActivity.Name = "txtActivity";
            txtActivity.Size = new Size(271, 46);
            txtActivity.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(txtSubject);
            panel1.Controls.Add(dtpDeadline);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtActivity);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(23, 74);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(635, 171);
            panel1.TabIndex = 4;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(337, 39);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(271, 28);
            txtSearch.TabIndex = 11;
            txtSearch.Click += txtSearch_TextChanged;
            // 
            // txtSubject
            // 
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSubject.Location = new Point(13, 127);
            txtSubject.Margin = new Padding(3, 2, 3, 2);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(271, 28);
            txtSubject.TabIndex = 5;
            // 
            // dtpDeadline
            // 
            dtpDeadline.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDeadline.Format = DateTimePickerFormat.Short;
            dtpDeadline.Location = new Point(337, 127);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(271, 28);
            dtpDeadline.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ButtonHighlight;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Olive;
            btnAdd.Location = new Point(188, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.YellowGreen;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.Ivory;
            btnEdit.Location = new Point(306, 35);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Teal;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.MintCream;
            btnDelete.Location = new Point(424, 35);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.Yellow;
            btnSave.Location = new Point(542, 35);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PaleGoldenrod;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblDue);
            panel2.Location = new Point(922, 38);
            panel2.Name = "panel2";
            panel2.Size = new Size(341, 86);
            panel2.TabIndex = 9;
            // 
            // lblDue
            // 
            lblDue.BackColor = Color.Transparent;
            lblDue.Dock = DockStyle.Fill;
            lblDue.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDue.ForeColor = Color.DarkGreen;
            lblDue.Location = new Point(0, 0);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(339, 84);
            lblDue.TabIndex = 7;
            lblDue.Text = "Due:";
            lblDue.Click += lblDue_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.DarkSeaGreen;
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblCompleted, toolStripStatusLabel3, lblPending, toolStripStatusLabel6, lblMissed, toolStripStatusLabel9, lblTotal });
            statusStrip1.Location = new Point(0, 247);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1275, 30);
            statusStrip1.TabIndex = 10;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblCompleted
            // 
            lblCompleted.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompleted.ForeColor = Color.Azure;
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(142, 23);
            lblCompleted.Text = "Completed: 0";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(22, 23);
            toolStripStatusLabel3.Text = "|";
            // 
            // lblPending
            // 
            lblPending.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPending.ForeColor = Color.Moccasin;
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(120, 23);
            lblPending.Text = "Pending: 0";
            // 
            // toolStripStatusLabel6
            // 
            toolStripStatusLabel6.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripStatusLabel6.Name = "toolStripStatusLabel6";
            toolStripStatusLabel6.Size = new Size(22, 23);
            toolStripStatusLabel6.Text = "|";
            // 
            // lblMissed
            // 
            lblMissed.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMissed.ForeColor = Color.Crimson;
            lblMissed.Name = "lblMissed";
            lblMissed.Size = new Size(109, 23);
            lblMissed.Text = "Missed: 0";
            // 
            // toolStripStatusLabel9
            // 
            toolStripStatusLabel9.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripStatusLabel9.Name = "toolStripStatusLabel9";
            toolStripStatusLabel9.Size = new Size(22, 23);
            toolStripStatusLabel9.Text = "|";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.DarkSlateGray;
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(164, 23);
            lblTotal.Text = "Total Items: 0";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.DarkSeaGreen;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.AliceBlue;
            dataGridViewCellStyle6.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = Color.MediumSlateBlue;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, colStatus });
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.GridColor = SystemColors.HotTrack;
            dataGridView1.Location = new Point(0, 277);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1275, 367);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellContentClick += dataGridView1_CellClick;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            dataGridView1.CurrentCellDirtyStateChanged += dataGridView1_CurrentCellDirtyStateChanged;
            dataGridView1.DoubleClick += dataGridView1_DoubleClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "No. of Items";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Activities";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Subject";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Deadline";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            // 
            // panel3
            // 
            panel3.BackColor = Color.PaleGoldenrod;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblNote);
            panel3.Location = new Point(922, 128);
            panel3.Name = "panel3";
            panel3.Size = new Size(341, 108);
            panel3.TabIndex = 12;
            // 
            // lblNote
            // 
            lblNote.BackColor = Color.Transparent;
            lblNote.Dock = DockStyle.Fill;
            lblNote.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNote.ForeColor = Color.DarkGreen;
            lblNote.Location = new Point(0, 0);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(339, 106);
            lblNote.TabIndex = 8;
            lblNote.Text = "Note:";
            // 
            // txtNote
            // 
            txtNote.BorderStyle = BorderStyle.FixedSingle;
            txtNote.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNote.Location = new Point(8, 35);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(227, 159);
            txtNote.TabIndex = 13;
            txtNote.Text = "";
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(txtNote);
            panel4.Location = new Point(666, 38);
            panel4.Name = "panel4";
            panel4.Size = new Size(245, 209);
            panel4.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkGreen;
            label6.Location = new Point(90, 7);
            label6.Name = "label6";
            label6.Size = new Size(54, 21);
            label6.TabIndex = 15;
            label6.Text = "NOTE";
            // 
            // ActivityForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(1275, 644);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(statusStrip1);
            Controls.Add(panel2);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(dataGridView1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "ActivityForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Activty Form";
            FormClosing += ActivityForm_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem menuNew;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem menuAdd;
        private ToolStripMenuItem menuEdit;
        private ToolStripMenuItem menuDelete;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem menuAbout;
        private ToolStripMenuItem menuOpen;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem menuExit;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtActivity;
        private Panel panel1;
        private DateTimePicker dtpDeadline;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSave;
        private TextBox txtSubject;
        private Panel panel2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblCompleted;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel lblPending;
        private ToolStripStatusLabel toolStripStatusLabel6;
        private TextBox txtSearch;
        private ToolStripStatusLabel lblMissed;
        private ToolStripStatusLabel toolStripStatusLabel9;
        private ToolStripStatusLabel lblTotal;
        private DataGridView dataGridView1;
        private Label lblDue;
        private ToolStripMenuItem menuSave;
        private Panel panel3;
        private Label lblNote;
        private RichTextBox txtNote;
        private Panel panel4;
        private Label label6;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewCheckBoxColumn colStatus;
    }
}