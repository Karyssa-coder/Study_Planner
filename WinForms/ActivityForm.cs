using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using WinForms.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WinForms
{
    public partial class ActivityForm : Form
    {

        private string _filePath;
        private readonly string _username;
        private bool _hasUnsavedChanges = false;
        private List<TaskItem> items = new List<TaskItem>();

        // Needed so the Visual Studio designer can open this form
        public ActivityForm() : this("guest") { }

        public ActivityForm(string username)
        {
            InitializeComponent();
            _username = username;
            _filePath = Path.Combine(AppContext.BaseDirectory, "activities_" + username + ".json");

            LoadFromJson();
            RefreshGrid();
        }


        // ---------- JSON file handling ----------

        private void LoadFromJson()
        {
            if (!File.Exists(_filePath))
                return;

            string json = File.ReadAllText(_filePath);
            items = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }

        private void SaveToJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(items, options);
            File.WriteAllText(_filePath, json);
        }





        // ---------- Grid and summary ----------


        private void UpdateNearestDeadline()
        {
            // Nearest pending activity whose deadline is today or later
            TaskItem next = items
                .Where(i => !i.IsCompleted && i.Deadline.Date >= DateTime.Today)
                .OrderBy(i => i.Deadline)
                .FirstOrDefault();

            if (next == null)
            {
                lblDue.Text = "Due:\nNo upcoming deadlines";
                lblNote.Text = "Note:\n-";
                return;
            }

            int daysLeft = (next.Deadline.Date - DateTime.Today).Days;
            string when;

            if (daysLeft == 0)
                when = "Today";
            else if (daysLeft == 1)
                when = "Tomorrow";
            else
                when = "in " + daysLeft + " days";

            // Shorten long names so they fit in the panel
            string name = next.Name.Length > 20 ? next.Name.Substring(0, 20) + "..." : next.Name;
            string subject = next.Subject.Length > 20 ? next.Subject.Substring(0, 20) + "..." : next.Subject;

            lblDue.Text = "Due: " + next.Deadline.ToString("dd/MM/yyyy") + " (" + when + ")\n" + name + ", " + subject;

            // Show the note, or a dash if there isn't one
            string note = string.IsNullOrWhiteSpace(next.Note) ? "-" : next.Note.Trim();

            // Shorten long notes so they fit in the panel
            if (note.Length > 80)
                note = note.Substring(0, 80) + "...";

            lblNote.Text = "Note:\n" + note;
        }

        private void RefreshGrid()
        {
            string search = txtSearch.Text.Trim();

            dataGridView1.Rows.Clear();

            int number = 1;

            foreach (TaskItem item in items)
            {
                if (search != "" && !item.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    continue;

                int rowIndex = dataGridView1.Rows.Add(
                    number,
                    item.Name,
                    item.Subject,
                    item.Deadline.ToShortDateString(),
                    item.IsCompleted);

                dataGridView1.Rows[rowIndex].Tag = item;
                number++;
            }

            UpdateSummary();
            UpdateNearestDeadline();
        }

        private void UpdateSummary()
        {
            int completed = items.Count(i => i.IsCompleted);
            int missed = items.Count(i => !i.IsCompleted && i.Deadline.Date < DateTime.Today);
            int pending = items.Count(i => !i.IsCompleted && i.Deadline.Date >= DateTime.Today);

            lblCompleted.Text = "Completed: " + completed;
            lblPending.Text = "Pending: " + pending;
            lblMissed.Text = "Missed: " + missed;
            lblTotal.Text = "Total Items: " + items.Count;
        }

        private void ClearInputs()
        {
            txtActivity.Clear();
            txtSubject.Clear();
            dtpDeadline.Value = DateTime.Today;
            txtNote.Clear();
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

















        // ---------- Buttons & Menu ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtActivity.Text))
            {
                MessageBox.Show("Please enter an activity.");
                return;
            }

            items.Add(new TaskItem
            {
                Name = txtActivity.Text.Trim(),
                Subject = txtSubject.Text.Trim(),
                Deadline = dtpDeadline.Value.Date,
                IsCompleted = false,
                Note = txtNote.Text.Trim()
            });

            _hasUnsavedChanges = true;
            ClearInputs();
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            TaskItem item = dataGridView1.CurrentRow?.Tag as TaskItem;

            if (item == null)
            {
                MessageBox.Show("Select an activity in the list first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtActivity.Text))
            {
                MessageBox.Show("The activity name cannot be empty.");
                return;
            }

            item.Name = txtActivity.Text.Trim();
            item.Subject = txtSubject.Text.Trim();
            item.Deadline = dtpDeadline.Value.Date;
            item.Note = txtNote.Text.Trim();

            _hasUnsavedChanges = true;
            ClearInputs();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            TaskItem item = dataGridView1.CurrentRow?.Tag as TaskItem;

            if (item == null)
            {
                MessageBox.Show("Select an activity in the list first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete \"" + item.Name + "\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                items.Remove(item);
                _hasUnsavedChanges = true;
                ClearInputs();
                RefreshGrid();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveToJson();
            _hasUnsavedChanges = false;
            MessageBox.Show("Activities saved.");

        }



        private void menuNew_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;

            // A new file gets a timestamp, so it never overwrites an older one
            items = new List<TaskItem>();
            _filePath = Path.Combine(AppContext.BaseDirectory,
                "activities_" + _username + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json");

            _hasUnsavedChanges = false;
            txtSearch.Clear();
            ClearInputs();
            RefreshGrid();
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardChanges())
                return;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.InitialDirectory = AppContext.BaseDirectory;
                dialog.Filter = "Activity files (*.json)|*.json";
                dialog.Title = "Open an activity file";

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
                MessageBox.Show("That file could not be read. It may be damaged or not an activity file.");
                return;
            }

            _hasUnsavedChanges = false;
            txtSearch.Clear();
            ClearInputs();
            RefreshGrid();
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
                "Keep track of your activities, projects, assignments, and reviewers in one place.\n\n" +
                "Developed by: Cellar, Karys\n" +
                "Made with C# and Windows Forms.",
                "About Study Planner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
























        // ---------- Grid and search events ----------

        // Clicking a row copies its values into the text boxes, so you can edit them
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            TaskItem item = dataGridView1.Rows[e.RowIndex].Tag as TaskItem;
            if (item == null)
                return;

            txtActivity.Text = item.Name;
            txtSubject.Text = item.Subject;
            dtpDeadline.Value = item.Deadline;
            txtNote.Text = item.Note;
        }

        // Clicking the checkbox in the Status column marks the activity done or not done
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void ActivityForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_hasUnsavedChanges)
                return; // Nothing changed, so close normally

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
                _hasUnsavedChanges = false; // Discard changes and close
            }
            else
            {
                e.Cancel = true; // Cancel: stay on the form
            }
        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dataGridView1.Columns[e.ColumnIndex].Name != "colStatus")
                return;

            TaskItem item = dataGridView1.Rows[e.RowIndex].Tag as TaskItem;
            if (item == null)
                return;

            item.IsCompleted = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
            _hasUnsavedChanges = true;

            UpdateSummary();
            UpdateNearestDeadline();
        }


















        //===================== EMPTY HANDLER =======================
        private void lblDue_Click(object sender, EventArgs e)
        {

        }
        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {

        }




    }
}