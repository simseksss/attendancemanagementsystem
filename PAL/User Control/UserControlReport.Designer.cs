namespace attendancemanagementsystem.PAL.User_Control
{
    partial class UserControlReport
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControlReport = new System.Windows.Forms.TabControl();
            this.tabPageClassReport = new System.Windows.Forms.TabPage();
            this.pictureBoxPrint = new System.Windows.Forms.PictureBox();
            this.dataGridViewClassReport = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel10 = new System.Windows.Forms.Panel();
            this.comboBoxClass = new System.Windows.Forms.ComboBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
            this.tabPageStudentReport = new System.Windows.Forms.TabPage();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.panel16 = new System.Windows.Forms.Panel();
            this.dataGridViewStudentReport = new System.Windows.Forms.DataGridView();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel15 = new System.Windows.Forms.Panel();
            this.comboBoxRegNo = new System.Windows.Forms.ComboBox();
            this.panel7 = new System.Windows.Forms.Panel();
            this.comboBoxClass1 = new System.Windows.Forms.ComboBox();
            this.panel12 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePickerDate1 = new System.Windows.Forms.DateTimePicker();
            this.pictureBoxPrint1 = new System.Windows.Forms.PictureBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.ktReport1 = new Kimtoo.Reports.ktReport(this.components);
            this.tabControlReport.SuspendLayout();
            this.tabPageClassReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClassReport)).BeginInit();
            this.tabPageStudentReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudentReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPrint1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlReport
            // 
            this.tabControlReport.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tabControlReport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tabControlReport.Controls.Add(this.tabPageClassReport);
            this.tabControlReport.Controls.Add(this.tabPageStudentReport);
            this.tabControlReport.Location = new System.Drawing.Point(0, 0);
            this.tabControlReport.Name = "tabControlReport";
            this.tabControlReport.SelectedIndex = 0;
            this.tabControlReport.Size = new System.Drawing.Size(942, 501);
            this.tabControlReport.TabIndex = 0;
            // 
            // tabPageClassReport
            // 
            this.tabPageClassReport.Controls.Add(this.pictureBoxPrint);
            this.tabPageClassReport.Controls.Add(this.dataGridViewClassReport);
            this.tabPageClassReport.Controls.Add(this.panel10);
            this.tabPageClassReport.Controls.Add(this.comboBoxClass);
            this.tabPageClassReport.Controls.Add(this.panel6);
            this.tabPageClassReport.Controls.Add(this.panel5);
            this.tabPageClassReport.Controls.Add(this.panel4);
            this.tabPageClassReport.Controls.Add(this.panel3);
            this.tabPageClassReport.Controls.Add(this.panel2);
            this.tabPageClassReport.Controls.Add(this.panel1);
            this.tabPageClassReport.Controls.Add(this.label3);
            this.tabPageClassReport.Controls.Add(this.label2);
            this.tabPageClassReport.Controls.Add(this.label1);
            this.tabPageClassReport.Controls.Add(this.dateTimePickerDate);
            this.tabPageClassReport.Location = new System.Drawing.Point(4, 4);
            this.tabPageClassReport.Name = "tabPageClassReport";
            this.tabPageClassReport.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageClassReport.Size = new System.Drawing.Size(934, 467);
            this.tabPageClassReport.TabIndex = 0;
            this.tabPageClassReport.Text = "Class Report";
            this.tabPageClassReport.UseVisualStyleBackColor = true;
            // 
            // pictureBoxPrint
            // 
            this.pictureBoxPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBoxPrint.Image = global::attendancemanagementsystem.Properties.Resources.printing;
            this.pictureBoxPrint.Location = new System.Drawing.Point(789, 2);
            this.pictureBoxPrint.Name = "pictureBoxPrint";
            this.pictureBoxPrint.Size = new System.Drawing.Size(30, 30);
            this.pictureBoxPrint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPrint.TabIndex = 3;
            this.pictureBoxPrint.TabStop = false;
            this.pictureBoxPrint.Click += new System.EventHandler(this.pictureBoxPrint_Click);
            this.pictureBoxPrint.MouseHover += new System.EventHandler(this.pictureBoxPrint_MouseHover);
            // 
            // dataGridViewClassReport
            // 
            this.dataGridViewClassReport.AllowUserToAddRows = false;
            this.dataGridViewClassReport.AllowUserToDeleteRows = false;
            this.dataGridViewClassReport.AllowUserToResizeColumns = false;
            this.dataGridViewClassReport.AllowUserToResizeRows = false;
            this.dataGridViewClassReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewClassReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewClassReport.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewClassReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewClassReport.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewClassReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClassReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dataGridViewClassReport.Location = new System.Drawing.Point(10, 124);
            this.dataGridViewClassReport.Name = "dataGridViewClassReport";
            this.dataGridViewClassReport.ReadOnly = true;
            this.dataGridViewClassReport.RowHeadersWidth = 51;
            this.dataGridViewClassReport.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewClassReport.RowTemplate.Height = 24;
            this.dataGridViewClassReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridViewClassReport.ShowCellErrors = false;
            this.dataGridViewClassReport.ShowEditingIcon = false;
            this.dataGridViewClassReport.ShowRowErrors = false;
            this.dataGridViewClassReport.Size = new System.Drawing.Size(902, 318);
            this.dataGridViewClassReport.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Student_Name";
            this.Column1.HeaderText = "Student Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Student_Reg";
            this.Column2.HeaderText = "Reg No.";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "Class_Name";
            this.Column3.HeaderText = "Class";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "Attendance_Date";
            this.Column4.HeaderText = "Date";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "Attendance_Status";
            this.Column5.HeaderText = "Status";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // panel10
            // 
            this.panel10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel10.BackColor = System.Drawing.Color.LightGray;
            this.panel10.Location = new System.Drawing.Point(549, 93);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(270, 2);
            this.panel10.TabIndex = 0;
            // 
            // comboBoxClass
            // 
            this.comboBoxClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxClass.FormattingEnabled = true;
            this.comboBoxClass.Location = new System.Drawing.Point(546, 70);
            this.comboBoxClass.Name = "comboBoxClass";
            this.comboBoxClass.Size = new System.Drawing.Size(270, 29);
            this.comboBoxClass.TabIndex = 2;
            this.comboBoxClass.SelectedIndexChanged += new System.EventHandler(this.comboBoxClass_SelectedIndexChanged);
            this.comboBoxClass.Click += new System.EventHandler(this.comboBoxClass_Click);
            // 
            // panel6
            // 
            this.panel6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel6.BackColor = System.Drawing.Color.LightGray;
            this.panel6.Location = new System.Drawing.Point(120, 93);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(270, 2);
            this.panel6.TabIndex = 0;
            // 
            // panel5
            // 
            this.panel5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel5.BackColor = System.Drawing.Color.Transparent;
            this.panel5.Location = new System.Drawing.Point(347, 67);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(10, 23);
            this.panel5.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.Location = new System.Drawing.Point(389, 67);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(10, 23);
            this.panel4.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Location = new System.Drawing.Point(111, 67);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(10, 23);
            this.panel3.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Location = new System.Drawing.Point(120, 89);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(270, 10);
            this.panel2.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Location = new System.Drawing.Point(120, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(270, 10);
            this.panel1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(546, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 19);
            this.label3.TabIndex = 0;
            this.label3.Text = "Class:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(117, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "Date:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(31)))), ((int)(((byte)(125)))));
            this.label1.Location = new System.Drawing.Point(6, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Class Report:";
            // 
            // dateTimePickerDate
            // 
            this.dateTimePickerDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerDate.Location = new System.Drawing.Point(123, 67);
            this.dateTimePickerDate.Name = "dateTimePickerDate";
            this.dateTimePickerDate.Size = new System.Drawing.Size(270, 28);
            this.dateTimePickerDate.TabIndex = 1;
            // 
            // tabPageStudentReport
            // 
            this.tabPageStudentReport.Controls.Add(this.panel8);
            this.tabPageStudentReport.Controls.Add(this.panel9);
            this.tabPageStudentReport.Controls.Add(this.panel11);
            this.tabPageStudentReport.Controls.Add(this.panel13);
            this.tabPageStudentReport.Controls.Add(this.panel14);
            this.tabPageStudentReport.Controls.Add(this.panel16);
            this.tabPageStudentReport.Controls.Add(this.dataGridViewStudentReport);
            this.tabPageStudentReport.Controls.Add(this.panel15);
            this.tabPageStudentReport.Controls.Add(this.comboBoxRegNo);
            this.tabPageStudentReport.Controls.Add(this.panel7);
            this.tabPageStudentReport.Controls.Add(this.comboBoxClass1);
            this.tabPageStudentReport.Controls.Add(this.panel12);
            this.tabPageStudentReport.Controls.Add(this.label7);
            this.tabPageStudentReport.Controls.Add(this.label4);
            this.tabPageStudentReport.Controls.Add(this.label5);
            this.tabPageStudentReport.Controls.Add(this.label6);
            this.tabPageStudentReport.Controls.Add(this.dateTimePickerDate1);
            this.tabPageStudentReport.Controls.Add(this.pictureBoxPrint1);
            this.tabPageStudentReport.Location = new System.Drawing.Point(4, 4);
            this.tabPageStudentReport.Name = "tabPageStudentReport";
            this.tabPageStudentReport.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStudentReport.Size = new System.Drawing.Size(934, 467);
            this.tabPageStudentReport.TabIndex = 1;
            this.tabPageStudentReport.Text = "Student Report";
            this.tabPageStudentReport.UseVisualStyleBackColor = true;
            // 
            // panel8
            // 
            this.panel8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel8.BackColor = System.Drawing.Color.LightGray;
            this.panel8.Location = new System.Drawing.Point(17, 102);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(270, 2);
            this.panel8.TabIndex = 16;
            // 
            // panel9
            // 
            this.panel9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel9.BackColor = System.Drawing.Color.Transparent;
            this.panel9.Location = new System.Drawing.Point(244, 76);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(10, 23);
            this.panel9.TabIndex = 17;
            // 
            // panel11
            // 
            this.panel11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel11.BackColor = System.Drawing.Color.Transparent;
            this.panel11.Location = new System.Drawing.Point(286, 76);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(10, 23);
            this.panel11.TabIndex = 18;
            // 
            // panel13
            // 
            this.panel13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel13.BackColor = System.Drawing.Color.Transparent;
            this.panel13.Location = new System.Drawing.Point(8, 76);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(10, 23);
            this.panel13.TabIndex = 19;
            // 
            // panel14
            // 
            this.panel14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel14.BackColor = System.Drawing.Color.Transparent;
            this.panel14.Location = new System.Drawing.Point(17, 98);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(270, 10);
            this.panel14.TabIndex = 20;
            // 
            // panel16
            // 
            this.panel16.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel16.BackColor = System.Drawing.Color.Transparent;
            this.panel16.Location = new System.Drawing.Point(17, 67);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(270, 10);
            this.panel16.TabIndex = 21;
            // 
            // dataGridViewStudentReport
            // 
            this.dataGridViewStudentReport.AllowUserToAddRows = false;
            this.dataGridViewStudentReport.AllowUserToDeleteRows = false;
            this.dataGridViewStudentReport.AllowUserToResizeColumns = false;
            this.dataGridViewStudentReport.AllowUserToResizeRows = false;
            this.dataGridViewStudentReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewStudentReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewStudentReport.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewStudentReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewStudentReport.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewStudentReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStudentReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column10});
            this.dataGridViewStudentReport.Location = new System.Drawing.Point(17, 127);
            this.dataGridViewStudentReport.Name = "dataGridViewStudentReport";
            this.dataGridViewStudentReport.ReadOnly = true;
            this.dataGridViewStudentReport.RowHeadersWidth = 51;
            this.dataGridViewStudentReport.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewStudentReport.RowTemplate.Height = 24;
            this.dataGridViewStudentReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridViewStudentReport.ShowCellErrors = false;
            this.dataGridViewStudentReport.ShowEditingIcon = false;
            this.dataGridViewStudentReport.ShowRowErrors = false;
            this.dataGridViewStudentReport.Size = new System.Drawing.Size(849, 318);
            this.dataGridViewStudentReport.TabIndex = 0;
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "Student_Name";
            this.Column6.HeaderText = "Student Name";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "Student_Reg";
            this.Column7.HeaderText = "Reg No.";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.DataPropertyName = "Class_Name";
            this.Column8.HeaderText = "Class";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.DataPropertyName = "Attendance_Date";
            this.Column9.HeaderText = "Date";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // Column10
            // 
            this.Column10.DataPropertyName = "Attendance_Status";
            this.Column10.HeaderText = "Status";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            // 
            // panel15
            // 
            this.panel15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel15.BackColor = System.Drawing.Color.LightGray;
            this.panel15.Location = new System.Drawing.Point(638, 104);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(227, 2);
            this.panel15.TabIndex = 0;
            // 
            // comboBoxRegNo
            // 
            this.comboBoxRegNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRegNo.FormattingEnabled = true;
            this.comboBoxRegNo.Location = new System.Drawing.Point(639, 72);
            this.comboBoxRegNo.Name = "comboBoxRegNo";
            this.comboBoxRegNo.Size = new System.Drawing.Size(227, 29);
            this.comboBoxRegNo.TabIndex = 3;
            this.comboBoxRegNo.SelectedIndexChanged += new System.EventHandler(this.comboBoxRegNo_SelectedIndexChanged);
            this.comboBoxRegNo.Click += new System.EventHandler(this.comboBoxRegNo_Click);
            // 
            // panel7
            // 
            this.panel7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel7.BackColor = System.Drawing.Color.LightGray;
            this.panel7.Location = new System.Drawing.Point(330, 101);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(270, 2);
            this.panel7.TabIndex = 0;
            // 
            // comboBoxClass1
            // 
            this.comboBoxClass1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxClass1.FormattingEnabled = true;
            this.comboBoxClass1.Location = new System.Drawing.Point(331, 70);
            this.comboBoxClass1.Name = "comboBoxClass1";
            this.comboBoxClass1.Size = new System.Drawing.Size(270, 29);
            this.comboBoxClass1.TabIndex = 2;
            this.comboBoxClass1.SelectedIndexChanged += new System.EventHandler(this.comboBoxClass1_SelectedIndexChanged);
            this.comboBoxClass1.Click += new System.EventHandler(this.comboBoxClass1_Click);
            // 
            // panel12
            // 
            this.panel12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel12.BackColor = System.Drawing.Color.Transparent;
            this.panel12.Location = new System.Drawing.Point(-81, 38);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(10, 23);
            this.panel12.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(635, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 19);
            this.label7.TabIndex = 0;
            this.label7.Text = "Reg No.:";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(327, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Class:";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(-75, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "Date:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(31)))), ((int)(((byte)(125)))));
            this.label6.Location = new System.Drawing.Point(3, 3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 23);
            this.label6.TabIndex = 0;
            this.label6.Text = "Student Report:";
            // 
            // dateTimePickerDate1
            // 
            this.dateTimePickerDate1.CustomFormat = "MM/yyyy";
            this.dateTimePickerDate1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerDate1.Location = new System.Drawing.Point(17, 75);
            this.dateTimePickerDate1.Name = "dateTimePickerDate1";
            this.dateTimePickerDate1.Size = new System.Drawing.Size(270, 28);
            this.dateTimePickerDate1.TabIndex = 14;
            // 
            // pictureBoxPrint1
            // 
            this.pictureBoxPrint1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBoxPrint1.Image = global::attendancemanagementsystem.Properties.Resources.printing;
            this.pictureBoxPrint1.Location = new System.Drawing.Point(789, 2);
            this.pictureBoxPrint1.Name = "pictureBoxPrint1";
            this.pictureBoxPrint1.Size = new System.Drawing.Size(30, 30);
            this.pictureBoxPrint1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPrint1.TabIndex = 15;
            this.pictureBoxPrint1.TabStop = false;
            this.pictureBoxPrint1.Click += new System.EventHandler(this.pictureBoxPrint1_Click);
            this.pictureBoxPrint1.MouseHover += new System.EventHandler(this.pictureBoxPrint1_MouseHover);
            // 
            // ktReport1
            // 
            this.ktReport1.AlternativeRowBackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.ktReport1.AlternativeRowGridColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(61)))), ((int)(((byte)(65)))));
            this.ktReport1.HeaderBackgroundColor = System.Drawing.Color.DodgerBlue;
            this.ktReport1.HeaderFontColor = System.Drawing.Color.White;
            this.ktReport1.HeaderGridColor = System.Drawing.Color.DodgerBlue;
            this.ktReport1.RowDefaultBackgroudColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ktReport1.RowDefaultFontColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(46)))));
            this.ktReport1.RowDefaultGridColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(61)))), ((int)(((byte)(65)))));
            // 
            // UserControlReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControlReport);
            this.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserControlReport";
            this.Size = new System.Drawing.Size(942, 501);
            this.tabControlReport.ResumeLayout(false);
            this.tabPageClassReport.ResumeLayout(false);
            this.tabPageClassReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClassReport)).EndInit();
            this.tabPageStudentReport.ResumeLayout(false);
            this.tabPageStudentReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudentReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPrint1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlReport;
        private System.Windows.Forms.TabPage tabPageClassReport;
        private System.Windows.Forms.DataGridView dataGridViewClassReport;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.ComboBox comboBoxClass;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.TabPage tabPageStudentReport;
        private System.Windows.Forms.DataGridView dataGridViewStudentReport;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.ComboBox comboBoxClass1;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate1;
        private System.Windows.Forms.Panel panel15;
        private System.Windows.Forms.ComboBox comboBoxRegNo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBoxPrint;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox pictureBoxPrint1;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Panel panel16;
        private Kimtoo.Reports.ktReport ktReport1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
    }
}
