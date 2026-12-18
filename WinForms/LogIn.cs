using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinForms.DAL;


namespace WinForms
{
    public partial class LogIn : Form
    {
        private int attemptsLeft = 3;

        // The username that logged in, read by Program.cs
        public string LoggedInUser { get; private set; } = "";

        public LogIn()
        {
            InitializeComponent();
            AcceptButton = btnLogin; // Enter key clicks Log In
        }












        private void btnLogin_Click(object sender, EventArgs e)
        {
            errLogin.Clear();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "")
            {
                errLogin.SetError(txtUsername, "Please enter your username.");
                txtUsername.Focus();
                return;
            }

            if (password == "")
            {
                errLogin.SetError(txtPassword, "Please enter your password.");
                txtPassword.Focus();
                return;
            }

            if (UserStore.IsValid(username, password))
            {
                LoggedInUser = username;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            attemptsLeft--;

            if (attemptsLeft == 0)
            {
                MessageBox.Show("Too many failed attempts.");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            errLogin.SetError(txtPassword, "Wrong username or password. Attempts left: " + attemptsLeft);
            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            errLogin.SetError(txtUsername, "");
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            errLogin.SetError(txtPassword, "");
        }

        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (Sign_In signUp = new Sign_In())
            {
                signUp.ShowDialog(this);
            }
        }

        private void LogIn_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.None)
                return;

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.No)
                e.Cancel = true;
        }
    }
}
