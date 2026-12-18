using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using WinForms.BLL;
using WinForms.Models;

namespace WinForms
{
    public partial class ReviewerForm : Form
    {
        private ReviewService _service;

        // Needed so the Visual Studio designer can open this form
        public ReviewerForm()
        {
            InitializeComponent();
        }

        public ReviewerForm(string username) : this()
        {
            _service = new ReviewService(username);
            RefreshList();
        }

        // ---------- Helpers ----------

        // The type chosen on the radio buttons
        private string SelectedType => rbExam.Checked ? "Exam" : "Quiz";

        private ReviewItem SelectedReview => lstNotes.SelectedItem as ReviewItem;

        // Shows rule errors and database errors as messages instead of crashing
        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Shows only the items matching the selected radio button
        private void RefreshList()
        {
            lstNotes.Items.Clear();

            foreach (ReviewItem item in _service.GetAll().Where(i => i.Type == SelectedType))
                lstNotes.Items.Add(item);

            UpdateReminder();
        }

        private void UpdateReminder()
        {
            ReviewItem next = _service.GetNearestPending(SelectedType);

            if (next == null)
            {
                lblReminder.Text = "Reminder:\nNo upcoming " + SelectedType.ToLower() + "s";
                return;
            }

            int daysLeft = (next.Date.Date - DateTime.Today).Days;
            string when = daysLeft == 0 ? "Today" : daysLeft == 1 ? "Tomorrow" : "in " + daysLeft + " days";

            lblReminder.Text = "Reminder: " + next.Date.ToString("dd/MM/yyyy") + " (" + when + ")\n"
                + next.Topic + " - " + next.Subject;
        }

        private void ClearInputs()
        {
            txtTopic.Clear();
            txtSubject.Clear();
            txtNotes.Clear();
            dtpDate.Value = DateTime.Today;
            lstNotes.ClearSelected();
        }

        // ---------- Buttons ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                _service.Add(new ReviewItem
                {
                    Type = SelectedType,
                    Topic = txtTopic.Text,
                    Subject = txtSubject.Text,
                    Date = dtpDate.Value.Date,
                    Notes = txtNotes.Text
                });
                ClearInputs();
                RefreshList();
            });
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ReviewItem item = SelectedReview;
            if (item == null)
            {
                MessageBox.Show("Select an item in the list first.");
                return;
            }

            Run(() =>
            {
                item.Type = SelectedType;
                item.Topic = txtTopic.Text;
                item.Subject = txtSubject.Text;
                item.Date = dtpDate.Value.Date;
                item.Notes = txtNotes.Text;

                _service.Update(item);
                ClearInputs();
                RefreshList();
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            ReviewItem item = SelectedReview;
            if (item == null)
            {
                MessageBox.Show("Select an item in the list first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete \"" + item.Topic + "\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            Run(() =>
            {
                _service.Delete(item.Id);
                ClearInputs();
                RefreshList();
            });
        }

        // Changes are saved as they happen, so Save only confirms that
        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("All changes are already saved to the database.");
        }

        // ---------- Menu ----------

        private void menuSave_Click(object sender, EventArgs e)
        {
            btnSave_Click(sender, e);
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Study Planner\n" +
                "Version 1.0\n\n" +
                "Review your quizzes and exams, with topics, dates, and notes in one place.\n\n" +
                "Developed by: YOUR NAME\n" +
                "Made with C# and Windows Forms.",
                "About Study Planner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ---------- Events ----------

        // Switching between Quiz and Exam refreshes the list
        private void rbQuiz_CheckedChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void rbExam_CheckedChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        // Selecting an item fills the inputs so you can edit it
        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReviewItem item = SelectedReview;
            if (item == null)
                return;

            txtTopic.Text = item.Topic;
            txtSubject.Text = item.Subject;
            dtpDate.Value = item.Date;
            txtNotes.Text = item.Notes;
        }
    }
}