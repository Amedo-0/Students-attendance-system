namespace Students_attendance_system
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlMain = new Panel();
            pnlHeader = new Panel();
            lblAbsent = new Label();
            lblPresent = new Label();
            lblTotalStudents = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlEntryCard = new Panel();
            lblAttendanceStatus = new Label();
            lblReason = new Label();
            lblDate = new Label();
            lblStudent = new Label();
            rbPresent = new RadioButton();
            rbAbsent = new RadioButton();
            btnSaveAttendance = new Button();
            btnClear = new Button();
            btnRefresh = new Button();
            txtReason = new TextBox();
            cmbStudent = new ComboBox();
            dtpDate = new DateTimePicker();
            pnlRecordsCard = new Panel();
            lblRecordCount = new Label();
            lblRecordsTitle = new Label();
            dgvAttendance = new DataGridView();
            bindingSource1 = new BindingSource(components);
            errorProvider1 = new ErrorProvider(components);
            pnlMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlEntryCard.SuspendLayout();
            pnlRecordsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.AutoScroll = true;
            pnlMain.BackColor = Color.FromArgb(243, 246, 250);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Controls.Add(pnlEntryCard);
            pnlMain.Controls.Add(pnlRecordsCard);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1010, 910);
            pnlMain.TabIndex = 0;
            pnlMain.Paint += panel1_Paint;
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblAbsent);
            pnlHeader.Controls.Add(lblPresent);
            pnlHeader.Controls.Add(lblTotalStudents);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(24, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(868, 110);
            pnlHeader.TabIndex = 12;
            // 
            // lblAbsent
            // 
            lblAbsent.Location = new Point(737, 25);
            lblAbsent.Name = "lblAbsent";
            lblAbsent.Size = new Size(115, 44);
            lblAbsent.TabIndex = 4;
            lblAbsent.Text = "Absent: 0";
            // 
            // lblPresent
            // 
            lblPresent.Location = new Point(612, 25);
            lblPresent.Name = "lblPresent";
            lblPresent.Size = new Size(115, 44);
            lblPresent.TabIndex = 3;
            lblPresent.Text = "Present: 0";
            // 
            // lblTotalStudents
            // 
            lblTotalStudents.Location = new Point(450, 25);
            lblTotalStudents.Name = "lblTotalStudents";
            lblTotalStudents.Size = new Size(150, 44);
            lblTotalStudents.TabIndex = 2;
            lblTotalStudents.Text = "Total Students: 0";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Location = new Point(4, 61);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(440, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Record and manage daily student attendance";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 9F);
            lblTitle.Location = new Point(3, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(435, 76);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Attendance System";
            // 
            // pnlEntryCard
            // 
            pnlEntryCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEntryCard.BackColor = Color.White;
            pnlEntryCard.Controls.Add(lblAttendanceStatus);
            pnlEntryCard.Controls.Add(lblReason);
            pnlEntryCard.Controls.Add(lblDate);
            pnlEntryCard.Controls.Add(lblStudent);
            pnlEntryCard.Controls.Add(rbPresent);
            pnlEntryCard.Controls.Add(rbAbsent);
            pnlEntryCard.Controls.Add(btnSaveAttendance);
            pnlEntryCard.Controls.Add(btnClear);
            pnlEntryCard.Controls.Add(btnRefresh);
            pnlEntryCard.Controls.Add(txtReason);
            pnlEntryCard.Controls.Add(cmbStudent);
            pnlEntryCard.Controls.Add(dtpDate);
            pnlEntryCard.Location = new Point(24, 145);
            pnlEntryCard.Name = "pnlEntryCard";
            pnlEntryCard.Size = new Size(868, 350);
            pnlEntryCard.TabIndex = 13;
            // 
            // lblAttendanceStatus
            // 
            lblAttendanceStatus.Font = new Font("Segoe UI", 10F);
            lblAttendanceStatus.Location = new Point(430, 100);
            lblAttendanceStatus.Name = "lblAttendanceStatus";
            lblAttendanceStatus.Size = new Size(200, 24);
            lblAttendanceStatus.TabIndex = 14;
            lblAttendanceStatus.Text = "Attendance Status";
            // 
            // lblReason
            // 
            lblReason.Font = new Font("Segoe UI", 10F);
            lblReason.Location = new Point(22, 190);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(150, 24);
            lblReason.TabIndex = 8;
            lblReason.Text = "reason:";
            lblReason.Click += label4_Click;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.Location = new Point(22, 100);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(200, 24);
            lblDate.TabIndex = 3;
            lblDate.Text = "Attendance Date:";
            lblDate.Click += lblDate_Click;
            // 
            // lblStudent
            // 
            lblStudent.Font = new Font("Segoe UI", 10F);
            lblStudent.Location = new Point(22, 18);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(150, 24);
            lblStudent.TabIndex = 1;
            lblStudent.Text = "Student:";
            lblStudent.Click += label1_Click;
            // 
            // rbPresent
            // 
            rbPresent.Appearance = Appearance.Button;
            rbPresent.FlatStyle = FlatStyle.Flat;
            rbPresent.Font = new Font("Segoe UI", 10F);
            rbPresent.Location = new Point(430, 128);
            rbPresent.Name = "rbPresent";
            rbPresent.Size = new Size(195, 38);
            rbPresent.TabIndex = 0;
            rbPresent.TabStop = true;
            rbPresent.Text = "Present";
            rbPresent.TextAlign = ContentAlignment.MiddleCenter;
            rbPresent.UseVisualStyleBackColor = true;
            rbPresent.CheckedChanged += rbPresent_CheckedChanged;
            // 
            // rbAbsent
            // 
            rbAbsent.Appearance = Appearance.Button;
            rbAbsent.FlatStyle = FlatStyle.Flat;
            rbAbsent.Font = new Font("Segoe UI", 10F);
            rbAbsent.Location = new Point(635, 128);
            rbAbsent.Name = "rbAbsent";
            rbAbsent.Size = new Size(211, 38);
            rbAbsent.TabIndex = 1;
            rbAbsent.TabStop = true;
            rbAbsent.Text = "Absent";
            rbAbsent.TextAlign = ContentAlignment.MiddleCenter;
            rbAbsent.UseVisualStyleBackColor = true;
            rbAbsent.CheckedChanged += rbAbsent_CheckedChanged;
            // 
            // btnSaveAttendance
            // 
            btnSaveAttendance.Location = new Point(22, 283);
            btnSaveAttendance.Name = "btnSaveAttendance";
            btnSaveAttendance.Size = new Size(190, 42);
            btnSaveAttendance.TabIndex = 9;
            btnSaveAttendance.Text = "Save Attendance";
            btnSaveAttendance.UseVisualStyleBackColor = true;
            btnSaveAttendance.Click += btnSaveAttendance_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(225, 283);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 42);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(345, 283);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 42);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // txtReason
            // 
            txtReason.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtReason.Enabled = false;
            txtReason.Font = new Font("Book Antiqua", 20F, FontStyle.Bold);
            txtReason.Location = new Point(22, 218);
            txtReason.MaxLength = 255;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(824, 48);
            txtReason.TabIndex = 7;
            // 
            // cmbStudent
            // 
            cmbStudent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.Font = new Font("Book Antiqua", 20.8000011F, FontStyle.Bold);
            cmbStudent.FormattingEnabled = true;
            cmbStudent.IntegralHeight = false;
            cmbStudent.ItemHeight = 43;
            cmbStudent.Items.AddRange(new object[] { "Ahmed ali", "said saif murtada" });
            cmbStudent.Location = new Point(22, 45);
            cmbStudent.MaxDropDownItems = 12;
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(824, 51);
            cmbStudent.TabIndex = 2;
            // 
            // dtpDate
            // 
            dtpDate.CalendarFont = new Font("29LT Massira Spray", 19.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            dtpDate.Checked = false;
            dtpDate.CustomFormat = "dd/MM/yyyy";
            dtpDate.Font = new Font("Segoe UI", 10F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(22, 128);
            dtpDate.MinDate = new DateTime(2025, 8, 31, 0, 0, 0, 0);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(390, 30);
            dtpDate.TabIndex = 5;
            dtpDate.ValueChanged += dtpDate_ValueChanged;
            // 
            // pnlRecordsCard
            // 
            pnlRecordsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRecordsCard.BackColor = Color.White;
            pnlRecordsCard.Controls.Add(lblRecordCount);
            pnlRecordsCard.Controls.Add(lblRecordsTitle);
            pnlRecordsCard.Controls.Add(dgvAttendance);
            pnlRecordsCard.Location = new Point(24, 515);
            pnlRecordsCard.Name = "pnlRecordsCard";
            pnlRecordsCard.Size = new Size(860, 321);
            pnlRecordsCard.TabIndex = 13;
            // 
            // lblRecordCount
            // 
            lblRecordCount.Location = new Point(700, 20);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(157, 24);
            lblRecordCount.TabIndex = 14;
            lblRecordCount.Text = "Showing 0 records";
            // 
            // lblRecordsTitle
            // 
            lblRecordsTitle.Location = new Point(22, 16);
            lblRecordsTitle.Name = "lblRecordsTitle";
            lblRecordsTitle.Size = new Size(450, 30);
            lblRecordsTitle.TabIndex = 13;
            lblRecordsTitle.Text = "Recent Attendance Records";
            // 
            // dgvAttendance
            // 
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendance.Location = new Point(22, 58);
            dgvAttendance.MultiSelect = false;
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.RowHeadersWidth = 51;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.Size = new Size(824, 222);
            dgvAttendance.TabIndex = 12;
            dgvAttendance.CellContentClick += dgvAttendance_CellContentClick;
            dgvAttendance.CellPainting += dgvAttendance_CellPainting;
            dgvAttendance.CellParsing += dgvAttendance_CellFormatting;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.RightToLeftChanged += Form1_Load;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1010, 910);
            Controls.Add(pnlMain);
            Font = new Font("Segoe UI", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Attendance System";
            Load += Form1_Load;
            pnlMain.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlEntryCard.ResumeLayout(false);
            pnlEntryCard.PerformLayout();
            pnlRecordsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private Label lblStudent;
        private ComboBox cmbStudent;
        private Label label2;
        private BindingSource bindingSource1;
        private DateTimePicker dtpDate;
        private RadioButton rbAbsent;
        private RadioButton rbPresent;
        private Label lblReason;
        private TextBox txtReason;
        private Button btnRefresh;
        private Button btnClear;
        private Button btnSaveAttendance;
        private ErrorProvider errorProvider1;
        private DataGridView dgvAttendance;
        private Panel pnlRecordsCard;
        private Panel pnlHeader;
        private Panel pnlEntryCard;
        private Label lblAttendanceStatus;
        private Label lblDate;
        private Label lblAbsent;
        private Label lblPresent;
        private Label lblTotalStudents;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblRecordCount;
        private Label lblRecordsTitle;
    }
}
