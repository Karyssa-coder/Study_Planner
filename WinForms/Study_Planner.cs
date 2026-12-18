using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinForms.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WinForms
{
    public partial class Study_Planner : Form
    {
        private readonly string _username;

        // Needed so the Visual Studio designer can open this form
        public Study_Planner() : this("guest") { }

        public Study_Planner(string username)
        {
            InitializeComponent();
            _username = username;
            lblUserName.Text = username;
        }

        private void btnActivity_Click(object sender, EventArgs e)
        {
            using (ActivityForm form = new ActivityForm(_username))
            {
                form.ShowDialog(this);
            }
        }

        private void btnProject_Click(object sender, EventArgs e)
        {
            using (ProjectForm form = new ProjectForm(_username))
            {
                form.ShowDialog(this);
            }
        }

        private void btnAssignment_Click(object sender, EventArgs e)
        {
            using (AssignmentForm form = new AssignmentForm(_username))
            {
                form.ShowDialog(this);
            }
        }

        private void btnReviewer_Click(object sender, EventArgs e)
        {
            using (ReviewerForm form = new ReviewerForm(_username))
            {
                form.ShowDialog(this);
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Study_Planner_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult answer = MessageBox.Show(
            "Are you sure you want to log out?",
            "Log Out",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                e.Cancel = true; // Keep the dashboard open
            }
        }
    }
}