namespace DrivingSchoolApp.Forms.FormLess {
  partial class UpdateLessonsForm {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.AddGBox = new System.Windows.Forms.GroupBox();
      this.NotesTBox = new System.Windows.Forms.TextBox();
      this.label12 = new System.Windows.Forms.Label();
      this.LessonTypeValiadtionLbl = new System.Windows.Forms.Label();
      this.LessonTypeCBox = new System.Windows.Forms.ComboBox();
      this.label11 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.LessonTimeDtDTP = new System.Windows.Forms.DateTimePicker();
      this.LessonDateDtDTP = new System.Windows.Forms.DateTimePicker();
      this.InstructorCBox = new System.Windows.Forms.ComboBox();
      this.label5 = new System.Windows.Forms.Label();
      this.DurationMinValiadtionLbl = new System.Windows.Forms.Label();
      this.InstructorValiadtionLbl = new System.Windows.Forms.Label();
      this.DurationMinTBox = new System.Windows.Forms.TextBox();
      this.label9 = new System.Windows.Forms.Label();
      this.VehicleValiadtionLbl = new System.Windows.Forms.Label();
      this.VehicleCBox = new System.Windows.Forms.ComboBox();
      this.label8 = new System.Windows.Forms.Label();
      this.GroupValiadtionLbl = new System.Windows.Forms.Label();
      this.GroupCBox = new System.Windows.Forms.ComboBox();
      this.label6 = new System.Windows.Forms.Label();
      this.LocationValiadtionLbl = new System.Windows.Forms.Label();
      this.LocationTBox = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.ExitBtn = new System.Windows.Forms.Button();
      this.DeleteBtn = new System.Windows.Forms.Button();
      this.SaveBtn = new System.Windows.Forms.Button();
      this.AddGBox.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // AddGBox
      // 
      this.AddGBox.Controls.Add(this.ExitBtn);
      this.AddGBox.Controls.Add(this.DeleteBtn);
      this.AddGBox.Controls.Add(this.SaveBtn);
      this.AddGBox.Controls.Add(this.NotesTBox);
      this.AddGBox.Controls.Add(this.label12);
      this.AddGBox.Controls.Add(this.LessonTypeValiadtionLbl);
      this.AddGBox.Controls.Add(this.LessonTypeCBox);
      this.AddGBox.Controls.Add(this.label11);
      this.AddGBox.Controls.Add(this.label1);
      this.AddGBox.Controls.Add(this.groupBox1);
      this.AddGBox.Controls.Add(this.InstructorCBox);
      this.AddGBox.Controls.Add(this.label5);
      this.AddGBox.Controls.Add(this.DurationMinValiadtionLbl);
      this.AddGBox.Controls.Add(this.InstructorValiadtionLbl);
      this.AddGBox.Controls.Add(this.DurationMinTBox);
      this.AddGBox.Controls.Add(this.label9);
      this.AddGBox.Controls.Add(this.VehicleValiadtionLbl);
      this.AddGBox.Controls.Add(this.VehicleCBox);
      this.AddGBox.Controls.Add(this.label8);
      this.AddGBox.Controls.Add(this.GroupValiadtionLbl);
      this.AddGBox.Controls.Add(this.GroupCBox);
      this.AddGBox.Controls.Add(this.label6);
      this.AddGBox.Controls.Add(this.LocationValiadtionLbl);
      this.AddGBox.Controls.Add(this.LocationTBox);
      this.AddGBox.Controls.Add(this.label2);
      this.AddGBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.AddGBox.Location = new System.Drawing.Point(8, -1);
      this.AddGBox.Name = "AddGBox";
      this.AddGBox.Size = new System.Drawing.Size(411, 469);
      this.AddGBox.TabIndex = 1;
      this.AddGBox.TabStop = false;
      // 
      // NotesTBox
      // 
      this.NotesTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.NotesTBox.Location = new System.Drawing.Point(13, 321);
      this.NotesTBox.MaxLength = 499;
      this.NotesTBox.Multiline = true;
      this.NotesTBox.Name = "NotesTBox";
      this.NotesTBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.NotesTBox.Size = new System.Drawing.Size(388, 105);
      this.NotesTBox.TabIndex = 10;
      // 
      // label12
      // 
      this.label12.AutoSize = true;
      this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label12.Location = new System.Drawing.Point(10, 302);
      this.label12.Name = "label12";
      this.label12.Size = new System.Drawing.Size(137, 16);
      this.label12.TabIndex = 151;
      this.label12.Text = "Додаткові примітки:";
      // 
      // LessonTypeValiadtionLbl
      // 
      this.LessonTypeValiadtionLbl.AutoSize = true;
      this.LessonTypeValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.LessonTypeValiadtionLbl.Location = new System.Drawing.Point(155, 223);
      this.LessonTypeValiadtionLbl.Name = "LessonTypeValiadtionLbl";
      this.LessonTypeValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.LessonTypeValiadtionLbl.TabIndex = 149;
      this.LessonTypeValiadtionLbl.Text = "*";
      // 
      // LessonTypeCBox
      // 
      this.LessonTypeCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.LessonTypeCBox.FormattingEnabled = true;
      this.LessonTypeCBox.Items.AddRange(new object[] {
            "theory",
            "practice",
            "exam_prep"});
      this.LessonTypeCBox.Location = new System.Drawing.Point(173, 220);
      this.LessonTypeCBox.Name = "LessonTypeCBox";
      this.LessonTypeCBox.Size = new System.Drawing.Size(154, 24);
      this.LessonTypeCBox.TabIndex = 8;
      // 
      // label11
      // 
      this.label11.AutoSize = true;
      this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label11.Location = new System.Drawing.Point(10, 223);
      this.label11.Name = "label11";
      this.label11.Size = new System.Drawing.Size(90, 16);
      this.label11.TabIndex = 148;
      this.label11.Text = "Тип заняття:";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label1.Location = new System.Drawing.Point(266, 195);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(69, 16);
      this.label1.TabIndex = 146;
      this.label1.Text = "(хвилини)";
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.LessonTimeDtDTP);
      this.groupBox1.Controls.Add(this.LessonDateDtDTP);
      this.groupBox1.Location = new System.Drawing.Point(173, 107);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(228, 76);
      this.groupBox1.TabIndex = 4;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Дата та час початку заняття:";
      // 
      // LessonTimeDtDTP
      // 
      this.LessonTimeDtDTP.Format = System.Windows.Forms.DateTimePickerFormat.Time;
      this.LessonTimeDtDTP.Location = new System.Drawing.Point(6, 46);
      this.LessonTimeDtDTP.Name = "LessonTimeDtDTP";
      this.LessonTimeDtDTP.Size = new System.Drawing.Size(76, 22);
      this.LessonTimeDtDTP.TabIndex = 6;
      // 
      // LessonDateDtDTP
      // 
      this.LessonDateDtDTP.Location = new System.Drawing.Point(6, 18);
      this.LessonDateDtDTP.Name = "LessonDateDtDTP";
      this.LessonDateDtDTP.Size = new System.Drawing.Size(170, 22);
      this.LessonDateDtDTP.TabIndex = 5;
      // 
      // InstructorCBox
      // 
      this.InstructorCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.InstructorCBox.FormattingEnabled = true;
      this.InstructorCBox.Location = new System.Drawing.Point(173, 47);
      this.InstructorCBox.Name = "InstructorCBox";
      this.InstructorCBox.Size = new System.Drawing.Size(228, 24);
      this.InstructorCBox.TabIndex = 2;
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label5.Location = new System.Drawing.Point(10, 50);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(81, 16);
      this.label5.TabIndex = 133;
      this.label5.Text = "Інструктор:";
      // 
      // DurationMinValiadtionLbl
      // 
      this.DurationMinValiadtionLbl.AutoSize = true;
      this.DurationMinValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.DurationMinValiadtionLbl.Location = new System.Drawing.Point(155, 195);
      this.DurationMinValiadtionLbl.Name = "DurationMinValiadtionLbl";
      this.DurationMinValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.DurationMinValiadtionLbl.TabIndex = 143;
      this.DurationMinValiadtionLbl.Text = "*";
      // 
      // InstructorValiadtionLbl
      // 
      this.InstructorValiadtionLbl.AutoSize = true;
      this.InstructorValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.InstructorValiadtionLbl.Location = new System.Drawing.Point(155, 50);
      this.InstructorValiadtionLbl.Name = "InstructorValiadtionLbl";
      this.InstructorValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.InstructorValiadtionLbl.TabIndex = 134;
      this.InstructorValiadtionLbl.Text = "*";
      // 
      // DurationMinTBox
      // 
      this.DurationMinTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.DurationMinTBox.Location = new System.Drawing.Point(173, 192);
      this.DurationMinTBox.MaxLength = 3;
      this.DurationMinTBox.Name = "DurationMinTBox";
      this.DurationMinTBox.Size = new System.Drawing.Size(82, 22);
      this.DurationMinTBox.TabIndex = 7;
      this.DurationMinTBox.Text = "80";
      this.DurationMinTBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
      // 
      // label9
      // 
      this.label9.AutoSize = true;
      this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label9.Location = new System.Drawing.Point(10, 195);
      this.label9.Name = "label9";
      this.label9.Size = new System.Drawing.Size(83, 16);
      this.label9.TabIndex = 142;
      this.label9.Text = "Тривалість:";
      // 
      // VehicleValiadtionLbl
      // 
      this.VehicleValiadtionLbl.AutoSize = true;
      this.VehicleValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.VehicleValiadtionLbl.Location = new System.Drawing.Point(155, 80);
      this.VehicleValiadtionLbl.Name = "VehicleValiadtionLbl";
      this.VehicleValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.VehicleValiadtionLbl.TabIndex = 140;
      this.VehicleValiadtionLbl.Text = "*";
      // 
      // VehicleCBox
      // 
      this.VehicleCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.VehicleCBox.FormattingEnabled = true;
      this.VehicleCBox.Items.AddRange(new object[] {
            "available",
            "maintenance",
            "inactive"});
      this.VehicleCBox.Location = new System.Drawing.Point(173, 77);
      this.VehicleCBox.Name = "VehicleCBox";
      this.VehicleCBox.Size = new System.Drawing.Size(228, 24);
      this.VehicleCBox.TabIndex = 3;
      // 
      // label8
      // 
      this.label8.AutoSize = true;
      this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label8.Location = new System.Drawing.Point(10, 80);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(142, 16);
      this.label8.TabIndex = 139;
      this.label8.Text = "Транспортний засіб:";
      // 
      // GroupValiadtionLbl
      // 
      this.GroupValiadtionLbl.AutoSize = true;
      this.GroupValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.GroupValiadtionLbl.Location = new System.Drawing.Point(155, 20);
      this.GroupValiadtionLbl.Name = "GroupValiadtionLbl";
      this.GroupValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.GroupValiadtionLbl.TabIndex = 137;
      this.GroupValiadtionLbl.Text = "*";
      // 
      // GroupCBox
      // 
      this.GroupCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.GroupCBox.FormattingEnabled = true;
      this.GroupCBox.Items.AddRange(new object[] {
            "manual",
            "automatic"});
      this.GroupCBox.Location = new System.Drawing.Point(173, 17);
      this.GroupCBox.Name = "GroupCBox";
      this.GroupCBox.Size = new System.Drawing.Size(228, 24);
      this.GroupCBox.TabIndex = 1;
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label6.Location = new System.Drawing.Point(10, 20);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(49, 16);
      this.label6.TabIndex = 136;
      this.label6.Text = "Група:";
      // 
      // LocationValiadtionLbl
      // 
      this.LocationValiadtionLbl.AutoSize = true;
      this.LocationValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.LocationValiadtionLbl.Location = new System.Drawing.Point(76, 248);
      this.LocationValiadtionLbl.Name = "LocationValiadtionLbl";
      this.LocationValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.LocationValiadtionLbl.TabIndex = 36;
      this.LocationValiadtionLbl.Text = "*";
      // 
      // LocationTBox
      // 
      this.LocationTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.LocationTBox.Location = new System.Drawing.Point(13, 267);
      this.LocationTBox.MaxLength = 150;
      this.LocationTBox.Name = "LocationTBox";
      this.LocationTBox.Size = new System.Drawing.Size(388, 22);
      this.LocationTBox.TabIndex = 9;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label2.Location = new System.Drawing.Point(10, 248);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(60, 16);
      this.label2.TabIndex = 149;
      this.label2.Text = "Локація:";
      // 
      // ExitBtn
      // 
      this.ExitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.ExitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.ExitBtn.ForeColor = System.Drawing.Color.Black;
      this.ExitBtn.Location = new System.Drawing.Point(308, 432);
      this.ExitBtn.Name = "ExitBtn";
      this.ExitBtn.Size = new System.Drawing.Size(93, 28);
      this.ExitBtn.TabIndex = 154;
      this.ExitBtn.Text = "Вихід";
      this.ExitBtn.UseVisualStyleBackColor = false;
      this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
      // 
      // DeleteBtn
      // 
      this.DeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.DeleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.DeleteBtn.ForeColor = System.Drawing.Color.Black;
      this.DeleteBtn.Location = new System.Drawing.Point(200, 432);
      this.DeleteBtn.Name = "DeleteBtn";
      this.DeleteBtn.Size = new System.Drawing.Size(93, 28);
      this.DeleteBtn.TabIndex = 153;
      this.DeleteBtn.Text = "Видалити";
      this.DeleteBtn.UseVisualStyleBackColor = false;
      this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
      // 
      // SaveBtn
      // 
      this.SaveBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.SaveBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.SaveBtn.ForeColor = System.Drawing.Color.Black;
      this.SaveBtn.Location = new System.Drawing.Point(98, 432);
      this.SaveBtn.Name = "SaveBtn";
      this.SaveBtn.Size = new System.Drawing.Size(93, 28);
      this.SaveBtn.TabIndex = 152;
      this.SaveBtn.Text = "Зберегти";
      this.SaveBtn.UseVisualStyleBackColor = false;
      this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
      // 
      // UpdateLessonsForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(426, 472);
      this.Controls.Add(this.AddGBox);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "UpdateLessonsForm";
      this.ShowIcon = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Редагувати";
      this.AddGBox.ResumeLayout(false);
      this.AddGBox.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox AddGBox;
    private System.Windows.Forms.TextBox NotesTBox;
    private System.Windows.Forms.Label label12;
    private System.Windows.Forms.Label LessonTypeValiadtionLbl;
    private System.Windows.Forms.ComboBox LessonTypeCBox;
    private System.Windows.Forms.Label label11;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.DateTimePicker LessonTimeDtDTP;
    private System.Windows.Forms.DateTimePicker LessonDateDtDTP;
    private System.Windows.Forms.ComboBox InstructorCBox;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label DurationMinValiadtionLbl;
    private System.Windows.Forms.Label InstructorValiadtionLbl;
    private System.Windows.Forms.TextBox DurationMinTBox;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label VehicleValiadtionLbl;
    private System.Windows.Forms.ComboBox VehicleCBox;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label GroupValiadtionLbl;
    private System.Windows.Forms.ComboBox GroupCBox;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label LocationValiadtionLbl;
    private System.Windows.Forms.TextBox LocationTBox;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Button ExitBtn;
    private System.Windows.Forms.Button DeleteBtn;
    private System.Windows.Forms.Button SaveBtn;
  }
}