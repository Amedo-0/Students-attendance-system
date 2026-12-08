using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Students_attendance_system
{
    public partial class Form1
    {
        private void ApplyModernStyle()
        {
            Color background = Color.FromArgb(243, 246, 250);
            Color textColor = Color.FromArgb(31, 41, 55);
            Color secondary = Color.FromArgb(107, 114, 128);

            this.BackColor = background;
            this.Font = new Font("Segoe UI", 10F);

            pnlMain.Dock = DockStyle.Fill;
            pnlMain.BackColor = background;
            pnlMain.Padding = new Padding(0);

            pnlHeader.BackColor = background;

            pnlEntryCard.BackColor = Color.White;
            pnlRecordsCard.BackColor = Color.White;

            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = textColor;

            lblSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtitle.ForeColor = secondary;

            lblStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReason.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAttendanceStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblRecordsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblRecordsTitle.ForeColor = textColor;

            lblRecordCount.Font = new Font("Segoe UI", 9.5F);
            lblRecordCount.ForeColor = secondary;

            lblTotalStudents.BackColor = Color.White;
            lblTotalStudents.ForeColor = textColor;

            lblPresent.BackColor = Color.FromArgb(234, 247, 239);
            lblPresent.ForeColor = Color.FromArgb(36, 120, 74);

            lblAbsent.BackColor = Color.FromArgb(255, 240, 234);
            lblAbsent.ForeColor = Color.FromArgb(181, 71, 48);

            lblTotalStudents.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPresent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAbsent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            lblTotalStudents.TextAlign = ContentAlignment.MiddleCenter;
            lblPresent.TextAlign = ContentAlignment.MiddleCenter;
            lblAbsent.TextAlign = ContentAlignment.MiddleCenter;

            lblTotalStudents.BorderStyle = BorderStyle.FixedSingle;
            lblPresent.BorderStyle = BorderStyle.FixedSingle;
            lblAbsent.BorderStyle = BorderStyle.FixedSingle;

            cmbStudent.Font = new Font("Segoe UI", 10F);
            cmbStudent.FlatStyle = FlatStyle.Standard;
            cmbStudent.BackColor = Color.White;

            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.CustomFormat = "dd/MM/yyyy";
            dtpDate.Font = new Font("Segoe UI", 10F);
            dtpDate.ShowCheckBox = false;

            txtReason.Font = new Font("Segoe UI", 10F);
            txtReason.BorderStyle = BorderStyle.FixedSingle;
            txtReason.Multiline = false;
            txtReason.MaxLength = 255;

            StylePrimaryButton(btnSaveAttendance);
            StyleSecondaryButton(btnClear);
            StyleSecondaryButton(btnRefresh);

            ConfigureStatusButton(rbPresent);
            ConfigureStatusButton(rbAbsent);

            ApplyRoundedControl(btnSaveAttendance, 8);
            ApplyRoundedControl(btnClear, 8);
            ApplyRoundedControl(btnRefresh, 8);

            ApplyRoundedControl(lblTotalStudents, 10);
            ApplyRoundedControl(lblPresent, 10);
            ApplyRoundedControl(lblAbsent, 10);

            ApplyRoundedControl(rbPresent, 8);
            ApplyRoundedControl(rbAbsent, 8);

            ConfigureAttendanceGrid();

            pnlEntryCard.Paint -= RoundedCard_Paint;
            pnlEntryCard.Paint += RoundedCard_Paint;

            pnlEntryCard.Resize -= RoundedCard_Resize;
            pnlEntryCard.Resize += RoundedCard_Resize;

            pnlRecordsCard.Paint -= RoundedCard_Paint;
            pnlRecordsCard.Paint += RoundedCard_Paint;

            pnlRecordsCard.Resize -= RoundedCard_Resize;
            pnlRecordsCard.Resize += RoundedCard_Resize;

            ApplyRoundedRegion(pnlEntryCard);
            ApplyRoundedRegion(pnlRecordsCard);

            UpdateAttendanceStatusStyle();
        }
        private void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;

            button.BackColor = Color.FromArgb(11, 111, 203);
            button.ForeColor = Color.White;

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(7, 94, 180);

            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(5, 78, 155);

            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;

            button.FlatAppearance.BorderColor =
                Color.FromArgb(222, 229, 236);

            button.UseVisualStyleBackColor = false;
            button.BackColor = Color.White;

            button.ForeColor = Color.FromArgb(31, 41, 55);

            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(243, 246, 250);

            button.Font = new Font("Segoe UI", 10F);
            button.Cursor = Cursors.Hand;
        }
        private void ConfigureStatusButton(RadioButton button)
        {
            button.Appearance = Appearance.Button;
            button.AutoSize = false;
            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 1;

            button.UseVisualStyleBackColor = false;
            button.TextAlign = ContentAlignment.MiddleCenter;

            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void UpdateAttendanceStatusStyle()
        {
            rbPresent.BackColor = Color.FromArgb(234, 247, 239);
            rbPresent.ForeColor = Color.FromArgb(36, 120, 74);

            rbPresent.FlatAppearance.BorderColor =
                Color.FromArgb(185, 222, 198);

            rbPresent.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(220, 241, 228);

            rbAbsent.BackColor = Color.FromArgb(255, 240, 234);
            rbAbsent.ForeColor = Color.FromArgb(181, 71, 48);

            rbAbsent.FlatAppearance.BorderColor =
                Color.FromArgb(240, 195, 182);

            rbAbsent.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(255, 228, 218);

            rbPresent.FlatAppearance.BorderSize =
                rbPresent.Checked ? 2 : 1;

            rbAbsent.FlatAppearance.BorderSize =
                rbAbsent.Checked ? 2 : 1;
        }
        private void RoundedCard_Resize(object sender, EventArgs e)
        {
            ApplyRoundedRegion((Panel)sender);
        }

        private void RoundedCard_Paint(object sender, PaintEventArgs e)
        {
            Panel card = (Panel)sender;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds =
                new Rectangle(0, 0, card.Width - 1, card.Height - 1);

            using (GraphicsPath path = CreateRoundedPath(bounds, 14))
            using (Pen pen = new Pen(
                Color.FromArgb(222, 229, 236), 1F))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void ApplyRoundedRegion(Panel card)
        {
            if (card.Width <= 28 || card.Height <= 28)
                return;

            using (GraphicsPath path = CreateRoundedPath(
                new Rectangle(0, 0, card.Width, card.Height), 14))
            {
                if (card.Region != null)
                    card.Region.Dispose();

                card.Region = new Region(path);
            }
        }

        private void ApplyRoundedControl(Control control, int radius)
        {
            if (control.Width <= radius * 2 ||
                control.Height <= radius * 2)
                return;

            using (GraphicsPath path = CreateRoundedPath(
                new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                if (control.Region != null)
                    control.Region.Dispose();

                control.Region = new Region(path);
            }
        }

        private GraphicsPath CreateRoundedPath(
            Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(bounds.X, bounds.Y,
                diameter, diameter, 180, 90);

            path.AddArc(bounds.Right - diameter, bounds.Y,
                diameter, diameter, 270, 90);

            path.AddArc(bounds.Right - diameter,
                bounds.Bottom - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(bounds.X,
                bounds.Bottom - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }
        private void ConfigureAttendanceGrid()
        {
            dgvAttendance.BackgroundColor = Color.White;
            dgvAttendance.BorderStyle = BorderStyle.None;

            dgvAttendance.GridColor =
                Color.FromArgb(222, 229, 236);

            dgvAttendance.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvAttendance.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvAttendance.EnableHeadersVisualStyles = false;

            dgvAttendance.ColumnHeadersHeight = 38;

            dgvAttendance.RowHeadersVisible = false;
            dgvAttendance.ReadOnly = true;
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToResizeRows = false;
            dgvAttendance.MultiSelect = false;

            dgvAttendance.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAttendance.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvAttendance.RowTemplate.Height = 36;

            dgvAttendance.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            dgvAttendance.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(31, 41, 55);

            dgvAttendance.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dgvAttendance.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(8, 0, 8, 0);

            dgvAttendance.DefaultCellStyle.BackColor = Color.White;

            dgvAttendance.DefaultCellStyle.ForeColor =
                Color.FromArgb(31, 41, 55);

            dgvAttendance.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            dgvAttendance.DefaultCellStyle.Padding =
                new Padding(8, 0, 8, 0);

            dgvAttendance.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(232, 241, 255);

            dgvAttendance.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(31, 41, 55);

            dgvAttendance.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);
        }
        private void ApplyAttendanceGridColumnStyles()
        {
            if (dgvAttendance.Columns.Count == 0)
                return;

            dgvAttendance.Columns["ID"].FillWeight = 55;

            dgvAttendance.Columns["Student"].FillWeight = 145;

            dgvAttendance.Columns["AttendanceDate"].FillWeight = 105;

            dgvAttendance.Columns["Status"].FillWeight = 85;

            dgvAttendance.Columns["Reason"].FillWeight = 180;

            dgvAttendance.Columns["AttendanceDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";
        }
        private void dgvAttendance_CellPainting(
    object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvAttendance.Columns[e.ColumnIndex].Name != "Status")
                return;

            string status = Convert.ToString(e.FormattedValue);

            if (string.IsNullOrEmpty(status))
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);

            Color badgeBack;
            Color badgeText;

            if (status == "Present")
            {
                badgeBack = Color.FromArgb(234, 247, 239);
                badgeText = Color.FromArgb(36, 120, 74);
            }
            else
            {
                badgeBack = Color.FromArgb(255, 240, 234);
                badgeText = Color.FromArgb(181, 71, 48);
            }

            Rectangle badge = new Rectangle(
                e.CellBounds.X + 8,
                e.CellBounds.Y + 6,
                e.CellBounds.Width - 16,
                e.CellBounds.Height - 12
            );

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path =
                   CreateRoundedPath(badge, badge.Height / 2))
            using (SolidBrush backBrush = new SolidBrush(badgeBack))
            using (SolidBrush textBrush = new SolidBrush(badgeText))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;

                e.Graphics.FillPath(backBrush, path);

                e.Graphics.DrawString(
                    status,
                    e.CellStyle.Font,
                    textBrush,
                    badge,
                    format
                );
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
        }
        private void dgvAttendance_CellFormatting(
    object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
                return;

            if (dgvAttendance.Columns[e.ColumnIndex].Name == "Reason")
            {
                if (string.IsNullOrWhiteSpace(Convert.ToString(e.Value)))
                {
                    e.Value = "—";
                    e.FormattingApplied = true;

                    e.CellStyle.ForeColor =
                        Color.FromArgb(107, 114, 128);
                }
            }
        }
        private void UpdateSummaryCards()
        {
            int totalStudents = cmbStudent.Items.Count;
            int presentCount = 0;
            int absentCount = 0;

            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                if (row.IsNewRow)
                    continue;

                object dateValue = row.Cells["AttendanceDate"].Value;

                if (dateValue == null || dateValue == DBNull.Value)
                    continue;

                DateTime attendanceDate =
                    Convert.ToDateTime(dateValue);

                if (attendanceDate.Date != dtpDate.Value.Date)
                    continue;

                string status =
                    Convert.ToString(row.Cells["Status"].Value);

                if (status == "Present")
                    presentCount++;

                if (status == "Absent")
                    absentCount++;
            }

            lblTotalStudents.Text =
                "Total Students: " + totalStudents;

            lblPresent.Text =
                "Present: " + presentCount;

            lblAbsent.Text =
                "Absent: " + absentCount;

            lblRecordCount.Text =
                "Showing " + dgvAttendance.Rows.Count + " records";
        }
    }
}