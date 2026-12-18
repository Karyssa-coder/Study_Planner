namespace WinForms
{
    partial class Sign_In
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNewName = new TextBox();
            txtNewPassword = new TextBox();
            btnSave = new Button();
            errSignIn = new ErrorProvider(components);
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)errSignIn).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.OliveDrab;
            label1.Location = new Point(23, 152);
            label1.Name = "label1";
            label1.Size = new Size(106, 23);
            label1.TabIndex = 0;
            label1.Text = "New Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.OliveDrab;
            label2.Location = new Point(23, 200);
            label2.Name = "label2";
            label2.Size = new Size(154, 23);
            label2.TabIndex = 1;
            label2.Text = "New Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Courier New", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OliveDrab;
            label3.Location = new Point(141, 48);
            label3.Name = "label3";
            label3.Size = new Size(148, 36);
            label3.TabIndex = 2;
            label3.Text = "Sign In";
            // 
            // txtNewName
            // 
            txtNewName.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewName.Location = new Point(181, 146);
            txtNewName.Margin = new Padding(3, 2, 3, 2);
            txtNewName.Name = "txtNewName";
            txtNewName.Size = new Size(207, 28);
            txtNewName.TabIndex = 3;
            txtNewName.TextChanged += txtNewName_TextChanged;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewPassword.Location = new Point(182, 195);
            txtNewPassword.Margin = new Padding(3, 2, 3, 2);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.Size = new Size(207, 28);
            txtNewPassword.TabIndex = 4;
            txtNewPassword.TextChanged += txtNewPassword_TextChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.YellowGreen;
            btnSave.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.Ivory;
            btnSave.Location = new Point(115, 305);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(219, 48);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // errSignIn
            // 
            errSignIn.ContainerControl = this;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(115, 358);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(219, 48);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // Sign_In
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(430, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNewPassword);
            Controls.Add(txtNewName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Sign_In";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Study Planner";
            ((System.ComponentModel.ISupportInitialize)errSignIn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNewName;
        private TextBox txtNewPassword;
        private Button btnSave;
        private ErrorProvider errSignIn;
        private Button btnCancel;
    }
}