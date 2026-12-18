using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using WinForms.BLL;
using WinForms.Models;

namespace WinForms
{
    public partial class AssignmentForm : Form
    {
        private const string Category = "Assignment";
        private TaskService _service;

        // Needed so the Visual Studio designer can open this form
        public AssignmentForm()
        {
            InitializeComponent();
        }

        public AssignmentForm(string username) : this()
        {
            _service = new TaskService(username);
            RefreshGrid();
        }

        // ---------- Helpers ----------

        private TaskItem SelectedItem => dataGridView1.CurrentRow?.Tag as TaskItem;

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

        private void RefreshGrid()
        {
            string search = txtSearch.Text.Trim();
            dataGridView1.Rows.Clear();

            int number = 1;
            foreach (TaskItem item in _service.GetAll(Category))
            {
                if (search.Length > 0 && !item.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    continue;

                int row = dataGridView1.Rows.Add(
                    number++, item.Name, item.Subject, item.Deadline.ToShortDateString(), item.IsCompleted);
                dataGridView1.Rows[row].Tag = item;
            }

            UpdateSummary();
            UpdateNearestDeadline();
        }

        private void UpdateSummary()
        {
            TaskSummary s = _service.GetSummary(Category);
            lblCompleted.Text = "Completed: " + s.Completed;
            lblPending.Text = "Pending: " + s.Pending;
            lblMissed.Text = "Missed: " + s.Missed;
            lblTotal.Text = "Total Items: " + s.Total;
        }

        private void UpdateNearestDeadline()
        {
            TaskItem next = _service.GetNearestPending(Category);

            if (next == null)
            {
                lblDue.Text = "Due:\nNo upcoming deadlines";
                lblNote.Text = "Note:\n-";
                return;
            }

            int daysLeft = (next.Deadline.Date - DateTime.Today).Days;
            string when = daysLeft == 0 ? "Today" : daysLeft == 1 ? "Tomorrow" : "in " + daysLeft + " days";
            string name = next.Name.Length > 20 ? next.Name.Substring(0, 20) + "..." : next.Name;
            lblDue.Text = "Due: " + next.Deadline.ToString("dd/MM/yyyy") + " (" + when + ")\n" + name;

            string note = string.IsNullOrWhiteSpace(next.Note) ? "-" : next.Note;
            if (note.Length > 80)
                note = note.Substring(0, 80) + "...";
            lblNote.Text = "Note:\n" + note;
        }

        private void ClearInputs()
        {
            txtAssignment.Clear();
            txtSubject.Clear();
            txtNote.Clear();
            dtpDeadline.Value = DateTime.Today;
        }

        // ---------- Buttons ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                _service.Add(Category, new TaskItem
                {
                    Name = txtAssignment.Text,
                    Subject = txtSubject.Text,
                    Deadline = dtpDeadline.Value.Date,
                    Note = txtNote.Text
                });
                ClearInputs();
                RefreshGrid();
            });
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            TaskItem item = SelectedItem;
            if (item == null)
            {
                MessageBox.Show("Select an activity in the list first.");
                return;
            }

            Run(() =>
            {
                item.Name = txtAssignment.Text;
                item.Subject = txtSubject.Text;
                item.Deadline = dtpDeadline.Value.Date;
                item.Note = txtNote.Text;

                _service.Update(Category, item);
                ClearInputs();
                RefreshGrid();
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            TaskItem item = SelectedItem;
            if (item == null)
            {
                MessageBox.Show("Select an activity in the list first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete \"" + item.Name + "\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            Run(() =>
            {
                _service.Delete(Category, item.Id);
                ClearInputs();
                RefreshGrid();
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
                "Keep track of your activities, projects, assignments, and reviewers in one place.\n\n" +
                "Developed by: Karys Cellar\n" +
                "Made with C# and Windows Forms.",
                "About Study Planner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ---------- Grid and search events ----------

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (dataGridView1.Rows[e.RowIndex].Tag is not TaskItem item)
                return;

            txtAssignment.Text = item.Name;
            txtSubject.Text = item.Subject;
            dtpDeadline.Value = item.Deadline;
            txtNote.Text = item.Note;
        }

        // Fires after the checkbox in colStatus changes
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (dataGridView1.Columns[e.ColumnIndex].Name != "colStatus")
                return;
            if (dataGridView1.Rows[e.RowIndex].Tag is not TaskItem item)
                return;

            bool completed = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
            Run(() =>
            {
                _service.SetCompleted(Category, item.Id, completed);
                RefreshGrid();
            });
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }
}