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
            btnRefresh = new Button();
            btnClear = new Button();
            btnSaveAttendance = new Button();
            label4 = new Label();
            txtReason = new TextBox();
            grpAttendance = new GroupBox();
            rbAbsent = new RadioButton();
            rbPresent = new RadioButton();
            dtpDate = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            cmbStudent = new ComboBox();
            label1 = new Label();
            tlpAttendance = new TableLayoutPanel();
            dgvAttendance = new DataGridView();
            bindingSource1 = new BindingSource(components);
            errorProvider1 = new ErrorProvider(components);
            pnlMain.SuspendLayout();
            grpAttendance.SuspendLayout();
            tlpAttendance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.AutoScroll = true;
            pnlMain.Controls.Add(btnRefresh);
            pnlMain.Controls.Add(btnClear);
            pnlMain.Controls.Add(btnSaveAttendance);
            pnlMain.Controls.Add(label4);
            pnlMain.Controls.Add(txtReason);
            pnlMain.Controls.Add(grpAttendance);
            pnlMain.Controls.Add(dtpDate);
            pnlMain.Controls.Add(label3);
            pnlMain.Controls.Add(label2);
            pnlMain.Controls.Add(cmbStudent);
            pnlMain.Controls.Add(label1);
            pnlMain.Controls.Add(tlpAttendance);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(916, 838);
            pnlMain.TabIndex = 0;
            pnlMain.Paint += panel1_Paint;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(660, 740);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(130, 53);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(366, 740);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 53);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSaveAttendance
            // 
            btnSaveAttendance.Location = new Point(92, 740);
            btnSaveAttendance.Name = "btnSaveAttendance";
            btnSaveAttendance.Size = new Size(130, 53);
            btnSaveAttendance.TabIndex = 9;
            btnSaveAttendance.Text = "Save Attendance";
            btnSaveAttendance.UseVisualStyleBackColor = true;
            btnSaveAttendance.Click += btnSaveAttendance_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Book Antiqua", 20F, FontStyle.Bold);
            label4.Location = new Point(18, 365);
            label4.Name = "label4";
            label4.Size = new Size(129, 41);
            label4.TabIndex = 8;
            label4.Text = "reason:";
            label4.Click += label4_Click;
            // 
            // txtReason
            // 
            txtReason.Enabled = false;
            txtReason.Font = new Font("Book Antiqua", 20F, FontStyle.Bold);
            txtReason.Location = new Point(18, 409);
            txtReason.MaxLength = 255;
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(857, 100);
            txtReason.TabIndex = 7;
            // 
            // grpAttendance
            // 
            grpAttendance.Controls.Add(rbAbsent);
            grpAttendance.Controls.Add(rbPresent);
            grpAttendance.Font = new Font("Sitka Banner", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpAttendance.Location = new Point(12, 241);
            grpAttendance.Name = "grpAttendance";
            grpAttendance.Size = new Size(892, 121);
            grpAttendance.TabIndex = 6;
            grpAttendance.TabStop = false;
            grpAttendance.Text = "Attendance Status";
            // 
            // rbAbsent
            // 
            rbAbsent.AutoSize = true;
            rbAbsent.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            rbAbsent.Location = new Point(37, 74);
            rbAbsent.Name = "rbAbsent";
            rbAbsent.Size = new Size(113, 32);
            rbAbsent.TabIndex = 1;
            rbAbsent.TabStop = true;
            rbAbsent.Text = "Absent";
            rbAbsent.UseVisualStyleBackColor = true;
            rbAbsent.CheckedChanged += rbAbsent_CheckedChanged;
            // 
            // rbPresent
            // 
            rbPresent.AutoSize = true;
            rbPresent.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            rbPresent.Location = new Point(37, 36);
            rbPresent.Name = "rbPresent";
            rbPresent.Size = new Size(115, 32);
            rbPresent.TabIndex = 0;
            rbPresent.TabStop = true;
            rbPresent.Text = "Present";
            rbPresent.UseVisualStyleBackColor = true;
            // 
            // dtpDate
            // 
            dtpDate.CalendarFont = new Font("29LT Massira Spray", 19.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            dtpDate.Checked = false;
            dtpDate.Font = new Font("Bookman Old Style", 19.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(350, 162);
            dtpDate.MinDate = new DateTime(2025, 8, 31, 0, 0, 0, 0);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(519, 45);
            dtpDate.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Papyrus", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 119);
            label3.Name = "label3";
            label3.Size = new Size(904, 24);
            label3.TabIndex = 4;
            label3.Text = "- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -  - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Book Antiqua", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 158);
            label2.Name = "label2";
            label2.Size = new Size(335, 49);
            label2.TabIndex = 3;
            label2.Text = "Attendance Date:";
            // 
            // cmbStudent
            // 
            cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudent.Font = new Font("Book Antiqua", 23.8000011F, FontStyle.Bold);
            cmbStudent.FormattingEnabled = true;
            cmbStudent.IntegralHeight = false;
            cmbStudent.ItemHeight = 49;
            cmbStudent.Items.AddRange(new object[] { "Ahmed ali", "said saif murtada" });
            cmbStudent.Location = new Point(350, 35);
            cmbStudent.MaxDropDownItems = 12;
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(519, 57);
            cmbStudent.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(174, 49);
            label1.TabIndex = 1;
            label1.Text = "Student:";
            label1.Click += label1_Click;
            // 
            // tlpAttendance
            // 
            tlpAttendance.BackColor = Color.White;
            tlpAttendance.ColumnCount = 1;
            tlpAttendance.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpAttendance.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tlpAttendance.Controls.Add(dgvAttendance, 0, 0);
            tlpAttendance.Location = new Point(49, 530);
            tlpAttendance.Name = "tlpAttendance";
            tlpAttendance.RowCount = 1;
            tlpAttendance.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpAttendance.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpAttendance.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpAttendance.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpAttendance.Size = new Size(820, 182);
            tlpAttendance.TabIndex = 0;
            tlpAttendance.Paint += tlpAttendance_Paint;
            // 
            // dgvAttendance
            // 
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendance.Location = new Point(3, 3);
            dgvAttendance.MultiSelect = false;
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.RowHeadersWidth = 51;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.Size = new Size(814, 176);
            dgvAttendance.TabIndex = 12;
            dgvAttendance.CellContentClick += dgvAttendance_CellContentClick;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            errorProvider1.RightToLeftChanged += Form1_Load;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(916, 838);
            Controls.Add(pnlMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Attendance System";
            Load += Form1_Load;
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            grpAttendance.ResumeLayout(false);
            grpAttendance.PerformLayout();
            tlpAttendance.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private TableLayoutPanel tlpAttendance;
        private Label label1;
        private ComboBox cmbStudent;
        private Label label2;
        private BindingSource bindingSource1;
        private Label label3;
        private DateTimePicker dtpDate;
        private GroupBox grpAttendance;
        private RadioButton rbAbsent;
        private RadioButton rbPresent;
        private Label label4;
        private TextBox txtReason;
        private Button btnRefresh;
        private Button btnClear;
        private Button btnSaveAttendance;
        private ErrorProvider errorProvider1;
        private DataGridView dgvAttendance;
    }
}
