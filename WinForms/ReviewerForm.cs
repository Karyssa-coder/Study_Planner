using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForms.Models;

namespace Study_Planner.WinForms
{
    public partial class ReviewerForm : Form
    {
        private string _filePath;
        private readonly string _username;
        private bool _hasUnsavedChanges = false;
        private List<ReviewItem> items = new List<ReviewItem>();

        // Needed so the Visual Studio designer can open this form
        public ReviewerForm() : this("guest") { }

        public ReviewerForm(string username)
        {
            InitializeComponent();
            _username = username;
            _filePath = Path.Combine(AppContext.BaseDirectory, "reviewers_" + username + ".json");

            LoadFromJson();
            RefreshList();
        }








        // ---------- JSON file handling ----------

        private void LoadFromJson()
        {
            if (!File.Exists(_filePath))
                return;

            string json = File.ReadAllText(_filePath);
            items = JsonSerializer.Deserialize<List<ReviewItem>>(json) ?? new List<ReviewItem>();
        }

        private void SaveToJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(items, options));
        }











        // ---------- Helpers ----------

        // The type chosen on the radio buttons
        private string SelectedType => rbExam.Checked ? "Exam" : "Quiz";

        // Shows only the items matching the selected radio button
        private void RefreshList()
        {
            lstNotes.Items.Clear();

            foreach (ReviewItem item in items.Where(i => i.Type == SelectedType))
                lstNotes.Items.Add(item);

            UpdateReminder();
        }

        private void UpdateReminder()
        {
            // Nearest upcoming item of the selected type
            ReviewItem next = items
                .Where(i => i.Type == SelectedType && i.Date.Date >= DateTime.Today)
                .OrderBy(i => i.Date)
                .FirstOrDefault();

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

        private ReviewItem SelectedReview => lstNotes.SelectedItem as ReviewItem;










        // ---------- Buttons ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTopic.Text))
            {
                MessageBox.Show("Please enter a topic to review.");
                return;
            }

            items.Add(new ReviewItem
            {
                Type = SelectedType,
                Topic = txtTopic.Text.Trim(),
                Subject = txtSubject.Text.Trim(),
                Date = dtpDate.Value.Date,
                Notes = txtNotes.Text.Trim()
            });

            _hasUnsavedChanges = true;
            ClearInputs();
            RefreshList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (SelectedReview == null)
            {
                MessageBox.Show("Select an item in the list first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTopic.Text))
            {
                MessageBox.Show("The topic cannot be empty.");
                return;
            }

            SelectedReview.Topic = txtTopic.Text.Trim();
            SelectedReview.Subject = txtSubject.Text.Trim();
            SelectedReview.Date = dtpDate.Value.Date;
            SelectedReview.Notes = txtNotes.Text.Trim();

            _hasUnsavedChanges = true;
            ClearInputs();
            RefreshList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (SelectedReview == null)
            {
                MessageBox.Show("Select an item in the list first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete \"" + SelectedReview.Topic + "\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                items.Remove(SelectedReview);
                _hasUnsavedChanges = true;
                ClearInputs();
                RefreshList();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveToJson();
            _hasUnsavedChanges = false;
            MessageBox.Show("Reviewers saved.");
        }


        private void menuNew_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;

            items = new List<ReviewItem>();
            _filePath = Path.Combine(AppContext.BaseDirectory,
                "reviewers_" + _username + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json");

            _hasUnsavedChanges = false;
            ClearInputs();
            RefreshList();
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.InitialDirectory = AppContext.BaseDirectory;
                dialog.Filter = "Reviewer files (*.json)|*.json";
                dialog.Title = "Open a reviewer file";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                _filePath = dialog.FileName;
            }

            try
            {
                LoadFromJson();
            }
            catch (JsonException)
            {
                MessageBox.Show("That file could not be read. It may be damaged or not a reviewer file.");
                return;
            }

            _hasUnsavedChanges = false;
            ClearInputs();
            RefreshList();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close(); // FormClosing asks about unsaved changes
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

        private bool ConfirmDiscardChanges()
        {
            if (!_hasUnsavedChanges)
                return true;

            DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Save before continuing?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                SaveToJson();
                _hasUnsavedChanges = false;
                return true;
            }

            if (answer == DialogResult.No)
            {
                _hasUnsavedChanges = false;
                return true;
            }

            return false; // Cancel: stay where you are
        }

        private void ReviewerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_hasUnsavedChanges)
                return;

            DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Do you want to save before leaving?",
                "Save Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                SaveToJson();
                _hasUnsavedChanges = false;
            }
            else if (answer == DialogResult.No)
            {
                _hasUnsavedChanges = false;
            }
            else
            {
                e.Cancel = true;
            }

        }
    }
}
