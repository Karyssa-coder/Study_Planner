namespace WinForms
{
    partial class LogIn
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            errLogin = new ErrorProvider(components);
            label4 = new Label();
            linkSignUp = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)errLogin).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.OliveDrab;
            label1.Location = new Point(23, 151);
            label1.Name = "label1";
            label1.Size = new Size(118, 23);
            label1.TabIndex = 0;
            label1.Text = "UserName:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.OliveDrab;
            label2.Location = new Point(23, 200);
            label2.Name = "label2";
            label2.Size = new Size(118, 23);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Courier New", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OliveDrab;
            label3.Location = new Point(141, 49);
            label3.Name = "label3";
            label3.Size = new Size(129, 36);
            label3.TabIndex = 2;
            label3.Text = "Log In";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(147, 146);
            txtUsername.Margin = new Padding(3, 1, 3, 1);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(241, 28);
            txtUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(147, 194);
            txtPassword.Margin = new Padding(3, 1, 3, 1);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(242, 28);
            txtPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.YellowGreen;
            btnLogin.Font = new Font("Courier New", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.Ivory;
            btnLogin.Location = new Point(112, 336);
            btnLogin.Margin = new Padding(3, 1, 3, 1);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(219, 49);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // errLogin
            // 
            errLogin.ContainerControl = this;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Courier New", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(195, 231);
            label4.Name = "label4";
            label4.Size = new Size(118, 18);
            label4.TabIndex = 7;
            label4.Text = "No Account?";
            // 
            // linkSignUp
            // 
            linkSignUp.AutoSize = true;
            linkSignUp.Font = new Font("Courier New", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkSignUp.Location = new Point(310, 231);
            linkSignUp.Name = "linkSignUp";
            linkSignUp.Size = new Size(78, 18);
            linkSignUp.TabIndex = 9;
            linkSignUp.TabStop = true;
            linkSignUp.Text = "Sign In";
            linkSignUp.LinkClicked += linkSignUp_LinkClicked;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(430, 450);
            Controls.Add(linkSignUp);
            Controls.Add(label4);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 1, 3, 1);
            Name = "LogIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Study Planner";
            FormClosing += LogIn_FormClosing;
            ((System.ComponentModel.ISupportInitialize)errLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private ErrorProvider errLogin;
        private Label label4;
        private LinkLabel linkSignUp;
    }
}
