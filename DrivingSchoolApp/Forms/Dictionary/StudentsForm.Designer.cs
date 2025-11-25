namespace DrivingSchoolApp.Forms.Dictionary {
  partial class StudentsForm {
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
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
      this.StudentsGridView = new System.Windows.Forms.DataGridView();
      this.AddGBox = new System.Windows.Forms.GroupBox();
      this.AddPanel = new System.Windows.Forms.Panel();
      this.ExitBtn = new System.Windows.Forms.Button();
      this.ClearBtn = new System.Windows.Forms.Button();
      this.AddBtn = new System.Windows.Forms.Button();
      this.EmailValiadtionLbl = new System.Windows.Forms.Label();
      this.EmailTBox = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.PhoneValiadtionLbl = new System.Windows.Forms.Label();
      this.PhoneTBox = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.FullNameValiadtionLbl = new System.Windows.Forms.Label();
      this.FullNameTBox = new System.Windows.Forms.TextBox();
      this.СomputerLbl = new System.Windows.Forms.Label();
      this.BirthDateDTP = new System.Windows.Forms.DateTimePicker();
      this.label7 = new System.Windows.Forms.Label();
      this.DocNoValiadtionLbl = new System.Windows.Forms.Label();
      this.DocNoTBox = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.GroupValiadtionLbl = new System.Windows.Forms.Label();
      this.GroupCBox = new System.Windows.Forms.ComboBox();
      this.label5 = new System.Windows.Forms.Label();
      ((System.ComponentModel.ISupportInitialize)(this.StudentsGridView)).BeginInit();
      this.AddGBox.SuspendLayout();
      this.AddPanel.SuspendLayout();
      this.SuspendLayout();
      // 
      // StudentsGridView
      // 
      this.StudentsGridView.AllowUserToAddRows = false;
      this.StudentsGridView.AllowUserToDeleteRows = false;
      dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
      this.StudentsGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
      this.StudentsGridView.BackgroundColor = System.Drawing.SystemColors.Control;
      this.StudentsGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.StudentsGridView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.StudentsGridView.GridColor = System.Drawing.SystemColors.Control;
      this.StudentsGridView.Location = new System.Drawing.Point(435, 0);
      this.StudentsGridView.MultiSelect = false;
      this.StudentsGridView.Name = "StudentsGridView";
      this.StudentsGridView.ReadOnly = true;
      this.StudentsGridView.RowHeadersWidth = 20;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.StudentsGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
      this.StudentsGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.StudentsGridView.Size = new System.Drawing.Size(542, 529);
      this.StudentsGridView.TabIndex = 135;
      this.StudentsGridView.TabStop = false;
      this.StudentsGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.StudentsGridView_CellClick);
      // 
      // AddGBox
      // 
      this.AddGBox.Controls.Add(this.GroupValiadtionLbl);
      this.AddGBox.Controls.Add(this.GroupCBox);
      this.AddGBox.Controls.Add(this.label5);
      this.AddGBox.Controls.Add(this.DocNoValiadtionLbl);
      this.AddGBox.Controls.Add(this.DocNoTBox);
      this.AddGBox.Controls.Add(this.label4);
      this.AddGBox.Controls.Add(this.BirthDateDTP);
      this.AddGBox.Controls.Add(this.label7);
      this.AddGBox.Controls.Add(this.EmailValiadtionLbl);
      this.AddGBox.Controls.Add(this.EmailTBox);
      this.AddGBox.Controls.Add(this.label3);
      this.AddGBox.Controls.Add(this.PhoneValiadtionLbl);
      this.AddGBox.Controls.Add(this.PhoneTBox);
      this.AddGBox.Controls.Add(this.label2);
      this.AddGBox.Controls.Add(this.FullNameValiadtionLbl);
      this.AddGBox.Controls.Add(this.FullNameTBox);
      this.AddGBox.Controls.Add(this.СomputerLbl);
      this.AddGBox.Controls.Add(this.ExitBtn);
      this.AddGBox.Controls.Add(this.ClearBtn);
      this.AddGBox.Controls.Add(this.AddBtn);
      this.AddGBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.AddGBox.Location = new System.Drawing.Point(12, 5);
      this.AddGBox.Name = "AddGBox";
      this.AddGBox.Size = new System.Drawing.Size(411, 231);
      this.AddGBox.TabIndex = 0;
      this.AddGBox.TabStop = false;
      // 
      // AddPanel
      // 
      this.AddPanel.Controls.Add(this.AddGBox);
      this.AddPanel.Dock = System.Windows.Forms.DockStyle.Left;
      this.AddPanel.Location = new System.Drawing.Point(0, 0);
      this.AddPanel.Name = "AddPanel";
      this.AddPanel.Size = new System.Drawing.Size(435, 529);
      this.AddPanel.TabIndex = 134;
      // 
      // ExitBtn
      // 
      this.ExitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.ExitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.ExitBtn.Location = new System.Drawing.Point(307, 187);
      this.ExitBtn.Name = "ExitBtn";
      this.ExitBtn.Size = new System.Drawing.Size(93, 28);
      this.ExitBtn.TabIndex = 23;
      this.ExitBtn.Text = "Вихід";
      this.ExitBtn.UseVisualStyleBackColor = false;
      this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
      // 
      // ClearBtn
      // 
      this.ClearBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.ClearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.ClearBtn.Location = new System.Drawing.Point(205, 187);
      this.ClearBtn.Name = "ClearBtn";
      this.ClearBtn.Size = new System.Drawing.Size(93, 28);
      this.ClearBtn.TabIndex = 22;
      this.ClearBtn.Text = "Очистити";
      this.ClearBtn.UseVisualStyleBackColor = false;
      this.ClearBtn.Click += new System.EventHandler(this.ClearBtn_Click);
      // 
      // AddBtn
      // 
      this.AddBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.AddBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.AddBtn.Location = new System.Drawing.Point(103, 187);
      this.AddBtn.Name = "AddBtn";
      this.AddBtn.Size = new System.Drawing.Size(93, 28);
      this.AddBtn.TabIndex = 21;
      this.AddBtn.Text = "Додати";
      this.AddBtn.UseVisualStyleBackColor = false;
      this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
      // 
      // EmailValiadtionLbl
      // 
      this.EmailValiadtionLbl.AutoSize = true;
      this.EmailValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.EmailValiadtionLbl.Location = new System.Drawing.Point(131, 104);
      this.EmailValiadtionLbl.Name = "EmailValiadtionLbl";
      this.EmailValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.EmailValiadtionLbl.TabIndex = 38;
      this.EmailValiadtionLbl.Text = "*";
      // 
      // EmailTBox
      // 
      this.EmailTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.EmailTBox.Location = new System.Drawing.Point(149, 101);
      this.EmailTBox.MaxLength = 120;
      this.EmailTBox.Name = "EmailTBox";
      this.EmailTBox.Size = new System.Drawing.Size(251, 22);
      this.EmailTBox.TabIndex = 4;
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label3.Location = new System.Drawing.Point(11, 104);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(65, 16);
      this.label3.TabIndex = 37;
      this.label3.Text = "Е-пошта:";
      // 
      // PhoneValiadtionLbl
      // 
      this.PhoneValiadtionLbl.AutoSize = true;
      this.PhoneValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.PhoneValiadtionLbl.Location = new System.Drawing.Point(131, 76);
      this.PhoneValiadtionLbl.Name = "PhoneValiadtionLbl";
      this.PhoneValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.PhoneValiadtionLbl.TabIndex = 36;
      this.PhoneValiadtionLbl.Text = "*";
      // 
      // PhoneTBox
      // 
      this.PhoneTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.PhoneTBox.Location = new System.Drawing.Point(149, 73);
      this.PhoneTBox.MaxLength = 25;
      this.PhoneTBox.Name = "PhoneTBox";
      this.PhoneTBox.Size = new System.Drawing.Size(251, 22);
      this.PhoneTBox.TabIndex = 3;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label2.Location = new System.Drawing.Point(11, 76);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(93, 16);
      this.label2.TabIndex = 35;
      this.label2.Text = "№ телефону:";
      // 
      // FullNameValiadtionLbl
      // 
      this.FullNameValiadtionLbl.AutoSize = true;
      this.FullNameValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.FullNameValiadtionLbl.Location = new System.Drawing.Point(131, 20);
      this.FullNameValiadtionLbl.Name = "FullNameValiadtionLbl";
      this.FullNameValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.FullNameValiadtionLbl.TabIndex = 34;
      this.FullNameValiadtionLbl.Text = "*";
      // 
      // FullNameTBox
      // 
      this.FullNameTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.FullNameTBox.Location = new System.Drawing.Point(149, 17);
      this.FullNameTBox.MaxLength = 199;
      this.FullNameTBox.Name = "FullNameTBox";
      this.FullNameTBox.Size = new System.Drawing.Size(251, 22);
      this.FullNameTBox.TabIndex = 1;
      // 
      // СomputerLbl
      // 
      this.СomputerLbl.AutoSize = true;
      this.СomputerLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.СomputerLbl.Location = new System.Drawing.Point(11, 20);
      this.СomputerLbl.Name = "СomputerLbl";
      this.СomputerLbl.Size = new System.Drawing.Size(96, 16);
      this.СomputerLbl.TabIndex = 30;
      this.СomputerLbl.Text = "ПІБ студента:";
      // 
      // BirthDateDTP
      // 
      this.BirthDateDTP.Location = new System.Drawing.Point(149, 45);
      this.BirthDateDTP.Name = "BirthDateDTP";
      this.BirthDateDTP.Size = new System.Drawing.Size(167, 22);
      this.BirthDateDTP.TabIndex = 2;
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label7.Location = new System.Drawing.Point(18, 47);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(125, 16);
      this.label7.TabIndex = 128;
      this.label7.Text = "Дата народження:";
      // 
      // DocNoValiadtionLbl
      // 
      this.DocNoValiadtionLbl.AutoSize = true;
      this.DocNoValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.DocNoValiadtionLbl.Location = new System.Drawing.Point(131, 132);
      this.DocNoValiadtionLbl.Name = "DocNoValiadtionLbl";
      this.DocNoValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.DocNoValiadtionLbl.TabIndex = 131;
      this.DocNoValiadtionLbl.Text = "*";
      // 
      // DocNoTBox
      // 
      this.DocNoTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.DocNoTBox.Location = new System.Drawing.Point(149, 129);
      this.DocNoTBox.MaxLength = 120;
      this.DocNoTBox.Name = "DocNoTBox";
      this.DocNoTBox.Size = new System.Drawing.Size(251, 22);
      this.DocNoTBox.TabIndex = 5;
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label4.Location = new System.Drawing.Point(11, 132);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(98, 16);
      this.label4.TabIndex = 130;
      this.label4.Text = "№ паспорт/ID:";
      // 
      // GroupValiadtionLbl
      // 
      this.GroupValiadtionLbl.AutoSize = true;
      this.GroupValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.GroupValiadtionLbl.Location = new System.Drawing.Point(131, 160);
      this.GroupValiadtionLbl.Name = "GroupValiadtionLbl";
      this.GroupValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.GroupValiadtionLbl.TabIndex = 134;
      this.GroupValiadtionLbl.Text = "*";
      // 
      // GroupCBox
      // 
      this.GroupCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.GroupCBox.FormattingEnabled = true;
      this.GroupCBox.Location = new System.Drawing.Point(149, 157);
      this.GroupCBox.Name = "GroupCBox";
      this.GroupCBox.Size = new System.Drawing.Size(251, 24);
      this.GroupCBox.TabIndex = 6;
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label5.Location = new System.Drawing.Point(11, 160);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(49, 16);
      this.label5.TabIndex = 133;
      this.label5.Text = "Група:";
      // 
      // StudentsForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(977, 529);
      this.Controls.Add(this.StudentsGridView);
      this.Controls.Add(this.AddPanel);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "StudentsForm";
      this.ShowIcon = false;
      this.Text = "Студенти";
      ((System.ComponentModel.ISupportInitialize)(this.StudentsGridView)).EndInit();
      this.AddGBox.ResumeLayout(false);
      this.AddGBox.PerformLayout();
      this.AddPanel.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.DataGridView StudentsGridView;
    private System.Windows.Forms.GroupBox AddGBox;
    private System.Windows.Forms.Panel AddPanel;
    private System.Windows.Forms.Button ExitBtn;
    private System.Windows.Forms.Button ClearBtn;
    private System.Windows.Forms.Button AddBtn;
    private System.Windows.Forms.Label EmailValiadtionLbl;
    private System.Windows.Forms.TextBox EmailTBox;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label PhoneValiadtionLbl;
    private System.Windows.Forms.TextBox PhoneTBox;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label FullNameValiadtionLbl;
    private System.Windows.Forms.TextBox FullNameTBox;
    private System.Windows.Forms.Label СomputerLbl;
    private System.Windows.Forms.DateTimePicker BirthDateDTP;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label DocNoValiadtionLbl;
    private System.Windows.Forms.TextBox DocNoTBox;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label GroupValiadtionLbl;
    private System.Windows.Forms.ComboBox GroupCBox;
    private System.Windows.Forms.Label label5;
  }
}