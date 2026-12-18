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
    public partial class Sign_In : Form
    {
        public Sign_In()
        {
            InitializeComponent();
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            errSignIn.Clear();
            string username = txtNewName.Text.Trim();
            string password = txtNewPassword.Text;

            if (username == "")
            {
                errSignIn.SetError(txtNewName, "Please enter a name.");
                txtNewName.Focus();
                return;
            }

            if (password == "")
            {
                errSignIn.SetError(txtNewPassword, "Please enter a password.");
                txtNewPassword.Focus();
                return;
            }

            if (password.Length < 4)
            {
                errSignIn.SetError(txtNewPassword, "Password must be at least 4 characters.");
                txtNewPassword.Focus();
                return;
            }

            if (UserStore.UsernameExists(username))
            {
                errSignIn.SetError(txtNewName, "That username is already taken.");
                txtNewName.Focus();
                return;
            }

            UserStore.Add(username, password);
            MessageBox.Show("Account created! You can now log in.");
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtNewName_TextChanged(object sender, EventArgs e)
        {
            errSignIn.SetError(txtNewName, "");
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            errSignIn.SetError(txtNewPassword, "");
        }
    }
}