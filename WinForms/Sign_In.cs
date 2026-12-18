using System;
using System.Windows.Forms;
using WinForms.BLL;

namespace WinForms
{
    public partial class Sign_In : Form
    {
        private readonly UserService _users = new UserService();

        public Sign_In()
        {
            InitializeComponent();
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                _users.SignUp(txtNewName.Text, txtNewPassword.Text);
                MessageBox.Show("Account created! You can now log in.");
                Close();
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}