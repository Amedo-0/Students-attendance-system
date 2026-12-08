using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace Students_attendance_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyModernStyle();

            dtpDate.MaxDate = DateTime.Today;
            dtpDate.Value = DateTime.Today;

            dtpDate.ShowCheckBox = false;

            txtReason.Enabled = false;

            LoadStudentsIntoComboBox();

            LoadAttendanceIntoDataGridView();

            ApplyAttendanceGridColumnStyles();

            UpdateSummaryCards();

            UpdateAttendanceStatusStyle();
        }

        private string connString = "Server=localhost;Port=3306;Database=attendance_db;Uid=root;Pwd=;";

        private MySqlConnection CreateConnection()
        {
            return new MySqlConnection(connString);
        }
        private void LoadStudentsIntoComboBox()
        {
            string query = "SELECT id, name FROM students ORDER BY name";

            try
            {
                using (MySqlConnection connection = CreateConnection())
                {
                    connection.Open();

                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        cmbStudent.DataSource = null;
                        cmbStudent.DataSource = table;

                        cmbStudent.DisplayMember = "name";
                        cmbStudent.ValueMember = "id";

                        cmbStudent.SelectedIndex = -1;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Failed to load students: " + ex.Message);
            }
        }

        private void LoadAttendanceIntoDataGridView()
        {
            string query =
                "SELECT a.id AS ID, s.name AS Student, " +
                "a.attendance_date AS AttendanceDate, " +
                "a.status AS Status, a.reason AS Reason " +
                "FROM attendance a " +
                "INNER JOIN students s ON a.student_id = s.id " +
                "ORDER BY a.attendance_date DESC";

            if (dgvAttendance.Columns.Count == 0)
            {
                dgvAttendance.Columns.Add("ID", "ID");
                dgvAttendance.Columns.Add("Student", "Student");
                dgvAttendance.Columns.Add("AttendanceDate", "Date");
                dgvAttendance.Columns.Add("Status", "Status");
                dgvAttendance.Columns.Add("Reason", "Reason");
            }

            dgvAttendance.Rows.Clear();

            try
            {
                using (MySqlConnection connection = CreateConnection())
                {
                    connection.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvAttendance.Rows.Add(
                                reader["ID"],
                                reader["Student"],
                                reader["AttendanceDate"],
                                reader["Status"],
                                reader["Reason"]
                            );
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Failed to load attendance: " + ex.Message);
            }
            ApplyAttendanceGridColumnStyles();
            UpdateSummaryCards();
        }


        

        private bool ValidateAttendance()
        {
            bool valid = true;

            errorProvider1.Clear();

            if (cmbStudent.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbStudent, "Please select a student.");
                valid = false;
            }

            if (dtpDate.Value.Date > DateTime.Today)
            {
                errorProvider1.SetError(
                    dtpDate,
                    "Future dates are not allowed."
                );

                valid = false;
            }


            if (!rbPresent.Checked && !rbAbsent.Checked)
            {
                errorProvider1.SetError(
                lblAttendanceStatus,
                "Please select Present or Absent."
                );

                valid = false;
            }

            string reason = txtReason.Text.Trim();

            if (rbAbsent.Checked && string.IsNullOrWhiteSpace(reason))
            {
                errorProvider1.SetError(
                    txtReason,
                    "Reason is required when the student is absent."
                );

                valid = false;
            }

            if (reason.Length > 255)
            {
                errorProvider1.SetError(
                    txtReason,
                    "Reason cannot exceed 255 characters."
                );

                valid = false;
            }

            return valid;
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tlpAttendance_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void ClearAttendanceForm()
        {
            errorProvider1.Clear();

            cmbStudent.SelectedIndex = -1;

            dtpDate.Value = DateTime.Today;


            rbPresent.Checked = false;
            rbAbsent.Checked = false;

            txtReason.Clear();
            txtReason.Enabled = false;

            cmbStudent.Focus();
            UpdateAttendanceStatusStyle();
        }

        private void rbAbsent_CheckedChanged(object sender, EventArgs e)
        {
            txtReason.Enabled = rbAbsent.Checked;

            if (!rbAbsent.Checked)
            {
                txtReason.Clear();
                errorProvider1.SetError(txtReason, "");
            }
            UpdateAttendanceStatusStyle();
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            if (!ValidateAttendance())
            {
                return;
            }

            int studentId = Convert.ToInt32(cmbStudent.SelectedValue);

            string status = rbPresent.Checked ? "Present" : "Absent";

            object reason = DBNull.Value;

            if (rbAbsent.Checked)
            {
                reason = txtReason.Text.Trim();
            }

            string query =
                "INSERT INTO attendance " +
                "(student_id, attendance_date, status, reason) " +
                "VALUES (@studentId, @date, @status, @reason)";

            try
            {
                using (MySqlConnection connection = CreateConnection())
                {
                    connection.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@reason", reason);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Attendance saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadAttendanceIntoDataGridView();
                ClearAttendanceForm();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show(
                        "Attendance for this student on this date already exists."
                    );
                }
                else
                {
                    MessageBox.Show("Failed to save attendance: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAttendanceForm();
        }

        private void RefreshAttendance()
        {
            LoadStudentsIntoComboBox();
            LoadAttendanceIntoDataGridView();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAttendance();
        }
        private void dgvAttendance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void rbPresent_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAttendanceStatusStyle();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateSummaryCards();
        }

        private void dgvAttendance_CellFormatting(object sender, DataGridViewCellParsingEventArgs e)
        {

        }
    }
}
