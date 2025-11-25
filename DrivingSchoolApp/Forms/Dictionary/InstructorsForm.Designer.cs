namespace DrivingSchoolApp.Forms.Dictionary {
  partial class InstructorsForm {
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
      this.InstructorsGridView = new System.Windows.Forms.DataGridView();
      this.FullNameValiadtionLbl = new System.Windows.Forms.Label();
      this.FullNameTBox = new System.Windows.Forms.TextBox();
      this.СomputerLbl = new System.Windows.Forms.Label();
      this.AddGBox = new System.Windows.Forms.GroupBox();
      this.StatusValiadtionLbl = new System.Windows.Forms.Label();
      this.StatusCodeCBox = new System.Windows.Forms.ComboBox();
      this.label8 = new System.Windows.Forms.Label();
      this.HireDateDTP = new System.Windows.Forms.DateTimePicker();
      this.label7 = new System.Windows.Forms.Label();
      this.label5 = new System.Windows.Forms.Label();
      this.CategoriesValiadtionLbl = new System.Windows.Forms.Label();
      this.CategoriesTBox = new System.Windows.Forms.TextBox();
      this.label6 = new System.Windows.Forms.Label();
      this.LicenseNoValiadtionLbl = new System.Windows.Forms.Label();
      this.LicenseNoTBox = new System.Windows.Forms.TextBox();
      this.label4 = new System.Windows.Forms.Label();
      this.EmailValiadtionLbl = new System.Windows.Forms.Label();
      this.EmailTBox = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.PhoneValiadtionLbl = new System.Windows.Forms.Label();
      this.PhoneTBox = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.ExitBtn = new System.Windows.Forms.Button();
      this.ClearBtn = new System.Windows.Forms.Button();
      this.AddBtn = new System.Windows.Forms.Button();
      this.AddPanel = new System.Windows.Forms.Panel();
      ((System.ComponentModel.ISupportInitialize)(this.InstructorsGridView)).BeginInit();
      this.AddGBox.SuspendLayout();
      this.AddPanel.SuspendLayout();
      this.SuspendLayout();
      // 
      // InstructorsGridView
      // 
      this.InstructorsGridView.AllowUserToAddRows = false;
      this.InstructorsGridView.AllowUserToDeleteRows = false;
      dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
      this.InstructorsGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
      this.InstructorsGridView.BackgroundColor = System.Drawing.SystemColors.Control;
      this.InstructorsGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.InstructorsGridView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.InstructorsGridView.GridColor = System.Drawing.SystemColors.Control;
      this.InstructorsGridView.Location = new System.Drawing.Point(404, 0);
      this.InstructorsGridView.MultiSelect = false;
      this.InstructorsGridView.Name = "InstructorsGridView";
      this.InstructorsGridView.ReadOnly = true;
      this.InstructorsGridView.RowHeadersWidth = 20;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.InstructorsGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
      this.InstructorsGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.InstructorsGridView.Size = new System.Drawing.Size(396, 259);
      this.InstructorsGridView.TabIndex = 135;
      this.InstructorsGridView.TabStop = false;
      this.InstructorsGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.InstructorsGridView_CellClick);
      // 
      // FullNameValiadtionLbl
      // 
      this.FullNameValiadtionLbl.AutoSize = true;
      this.FullNameValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.FullNameValiadtionLbl.Location = new System.Drawing.Point(131, 17);
      this.FullNameValiadtionLbl.Name = "FullNameValiadtionLbl";
      this.FullNameValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.FullNameValiadtionLbl.TabIndex = 23;
      this.FullNameValiadtionLbl.Text = "*";
      // 
      // FullNameTBox
      // 
      this.FullNameTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.FullNameTBox.Location = new System.Drawing.Point(149, 14);
      this.FullNameTBox.MaxLength = 199;
      this.FullNameTBox.Name = "FullNameTBox";
      this.FullNameTBox.Size = new System.Drawing.Size(225, 22);
      this.FullNameTBox.TabIndex = 1;
      // 
      // СomputerLbl
      // 
      this.СomputerLbl.AutoSize = true;
      this.СomputerLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.СomputerLbl.Location = new System.Drawing.Point(11, 17);
      this.СomputerLbl.Name = "СomputerLbl";
      this.СomputerLbl.Size = new System.Drawing.Size(114, 16);
      this.СomputerLbl.TabIndex = 0;
      this.СomputerLbl.Text = "ПІБ інструктора:";
      // 
      // AddGBox
      // 
      this.AddGBox.Controls.Add(this.StatusValiadtionLbl);
      this.AddGBox.Controls.Add(this.StatusCodeCBox);
      this.AddGBox.Controls.Add(this.label8);
      this.AddGBox.Controls.Add(this.HireDateDTP);
      this.AddGBox.Controls.Add(this.label7);
      this.AddGBox.Controls.Add(this.label5);
      this.AddGBox.Controls.Add(this.CategoriesValiadtionLbl);
      this.AddGBox.Controls.Add(this.CategoriesTBox);
      this.AddGBox.Controls.Add(this.label6);
      this.AddGBox.Controls.Add(this.LicenseNoValiadtionLbl);
      this.AddGBox.Controls.Add(this.LicenseNoTBox);
      this.AddGBox.Controls.Add(this.label4);
      this.AddGBox.Controls.Add(this.EmailValiadtionLbl);
      this.AddGBox.Controls.Add(this.EmailTBox);
      this.AddGBox.Controls.Add(this.label3);
      this.AddGBox.Controls.Add(this.PhoneValiadtionLbl);
      this.AddGBox.Controls.Add(this.PhoneTBox);
      this.AddGBox.Controls.Add(this.label2);
      this.AddGBox.Controls.Add(this.ExitBtn);
      this.AddGBox.Controls.Add(this.ClearBtn);
      this.AddGBox.Controls.Add(this.AddBtn);
      this.AddGBox.Controls.Add(this.FullNameValiadtionLbl);
      this.AddGBox.Controls.Add(this.FullNameTBox);
      this.AddGBox.Controls.Add(this.СomputerLbl);
      this.AddGBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.AddGBox.Location = new System.Drawing.Point(9, -1);
      this.AddGBox.Name = "AddGBox";
      this.AddGBox.Size = new System.Drawing.Size(386, 251);
      this.AddGBox.TabIndex = 0;
      this.AddGBox.TabStop = false;
      // 
      // StatusValiadtionLbl
      // 
      this.StatusValiadtionLbl.AutoSize = true;
      this.StatusValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.StatusValiadtionLbl.Location = new System.Drawing.Point(131, 180);
      this.StatusValiadtionLbl.Name = "StatusValiadtionLbl";
      this.StatusValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.StatusValiadtionLbl.TabIndex = 131;
      this.StatusValiadtionLbl.Text = "*";
      // 
      // StatusCodeCBox
      // 
      this.StatusCodeCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.StatusCodeCBox.FormattingEnabled = true;
      this.StatusCodeCBox.Items.AddRange(new object[] {
            "active",
            "on_leave",
            "inactive"});
      this.StatusCodeCBox.Location = new System.Drawing.Point(149, 177);
      this.StatusCodeCBox.Name = "StatusCodeCBox";
      this.StatusCodeCBox.Size = new System.Drawing.Size(167, 24);
      this.StatusCodeCBox.TabIndex = 7;
      // 
      // label8
      // 
      this.label8.AutoSize = true;
      this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label8.Location = new System.Drawing.Point(11, 180);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(56, 16);
      this.label8.TabIndex = 130;
      this.label8.Text = "Статус:";
      // 
      // HireDateDTP
      // 
      this.HireDateDTP.Location = new System.Drawing.Point(149, 149);
      this.HireDateDTP.Name = "HireDateDTP";
      this.HireDateDTP.Size = new System.Drawing.Size(167, 22);
      this.HireDateDTP.TabIndex = 6;
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label7.Location = new System.Drawing.Point(11, 152);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(113, 16);
      this.label7.TabIndex = 128;
      this.label7.Text = "Дата прийняття:";
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label5.Location = new System.Drawing.Point(289, 126);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(85, 16);
      this.label5.TabIndex = 36;
      this.label5.Text = "(A, B, C, D, E)";
      // 
      // CategoriesValiadtionLbl
      // 
      this.CategoriesValiadtionLbl.AutoSize = true;
      this.CategoriesValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.CategoriesValiadtionLbl.Location = new System.Drawing.Point(131, 126);
      this.CategoriesValiadtionLbl.Name = "CategoriesValiadtionLbl";
      this.CategoriesValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.CategoriesValiadtionLbl.TabIndex = 35;
      this.CategoriesValiadtionLbl.Text = "*";
      // 
      // CategoriesTBox
      // 
      this.CategoriesTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.CategoriesTBox.Location = new System.Drawing.Point(149, 123);
      this.CategoriesTBox.MaxLength = 12;
      this.CategoriesTBox.Name = "CategoriesTBox";
      this.CategoriesTBox.Size = new System.Drawing.Size(134, 22);
      this.CategoriesTBox.TabIndex = 5;
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label6.Location = new System.Drawing.Point(11, 126);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(69, 16);
      this.label6.TabIndex = 34;
      this.label6.Text = "Категорії:";
      // 
      // LicenseNoValiadtionLbl
      // 
      this.LicenseNoValiadtionLbl.AutoSize = true;
      this.LicenseNoValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.LicenseNoValiadtionLbl.Location = new System.Drawing.Point(131, 99);
      this.LicenseNoValiadtionLbl.Name = "LicenseNoValiadtionLbl";
      this.LicenseNoValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.LicenseNoValiadtionLbl.TabIndex = 32;
      this.LicenseNoValiadtionLbl.Text = "*";
      // 
      // LicenseNoTBox
      // 
      this.LicenseNoTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.LicenseNoTBox.Location = new System.Drawing.Point(149, 96);
      this.LicenseNoTBox.MaxLength = 50;
      this.LicenseNoTBox.Name = "LicenseNoTBox";
      this.LicenseNoTBox.Size = new System.Drawing.Size(225, 22);
      this.LicenseNoTBox.TabIndex = 4;
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label4.Location = new System.Drawing.Point(11, 99);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(108, 16);
      this.label4.TabIndex = 30;
      this.label4.Text = "№ посвідчення:";
      // 
      // EmailValiadtionLbl
      // 
      this.EmailValiadtionLbl.AutoSize = true;
      this.EmailValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.EmailValiadtionLbl.Location = new System.Drawing.Point(131, 71);
      this.EmailValiadtionLbl.Name = "EmailValiadtionLbl";
      this.EmailValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.EmailValiadtionLbl.TabIndex = 29;
      this.EmailValiadtionLbl.Text = "*";
      // 
      // EmailTBox
      // 
      this.EmailTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.EmailTBox.Location = new System.Drawing.Point(149, 68);
      this.EmailTBox.MaxLength = 120;
      this.EmailTBox.Name = "EmailTBox";
      this.EmailTBox.Size = new System.Drawing.Size(225, 22);
      this.EmailTBox.TabIndex = 3;
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label3.Location = new System.Drawing.Point(11, 71);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(65, 16);
      this.label3.TabIndex = 27;
      this.label3.Text = "Е-пошта:";
      // 
      // PhoneValiadtionLbl
      // 
      this.PhoneValiadtionLbl.AutoSize = true;
      this.PhoneValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.PhoneValiadtionLbl.Location = new System.Drawing.Point(131, 43);
      this.PhoneValiadtionLbl.Name = "PhoneValiadtionLbl";
      this.PhoneValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.PhoneValiadtionLbl.TabIndex = 26;
      this.PhoneValiadtionLbl.Text = "*";
      // 
      // PhoneTBox
      // 
      this.PhoneTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.PhoneTBox.Location = new System.Drawing.Point(149, 40);
      this.PhoneTBox.MaxLength = 25;
      this.PhoneTBox.Name = "PhoneTBox";
      this.PhoneTBox.Size = new System.Drawing.Size(225, 22);
      this.PhoneTBox.TabIndex = 2;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label2.Location = new System.Drawing.Point(11, 43);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(93, 16);
      this.label2.TabIndex = 24;
      this.label2.Text = "№ телефону:";
      // 
      // ExitBtn
      // 
      this.ExitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.ExitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.ExitBtn.Location = new System.Drawing.Point(281, 212);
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
      this.ClearBtn.Location = new System.Drawing.Point(179, 212);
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
      this.AddBtn.Location = new System.Drawing.Point(77, 212);
      this.AddBtn.Name = "AddBtn";
      this.AddBtn.Size = new System.Drawing.Size(93, 28);
      this.AddBtn.TabIndex = 21;
      this.AddBtn.Text = "Додати";
      this.AddBtn.UseVisualStyleBackColor = false;
      this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
      // 
      // AddPanel
      // 
      this.AddPanel.Controls.Add(this.AddGBox);
      this.AddPanel.Dock = System.Windows.Forms.DockStyle.Left;
      this.AddPanel.Location = new System.Drawing.Point(0, 0);
      this.AddPanel.Name = "AddPanel";
      this.AddPanel.Size = new System.Drawing.Size(404, 259);
      this.AddPanel.TabIndex = 134;
      // 
      // InstructorsForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 259);
      this.Controls.Add(this.InstructorsGridView);
      this.Controls.Add(this.AddPanel);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "InstructorsForm";
      this.ShowIcon = false;
      this.Text = "Інструктори";
      ((System.ComponentModel.ISupportInitialize)(this.InstructorsGridView)).EndInit();
      this.AddGBox.ResumeLayout(false);
      this.AddGBox.PerformLayout();
      this.AddPanel.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.DataGridView InstructorsGridView;
    private System.Windows.Forms.Label FullNameValiadtionLbl;
    private System.Windows.Forms.TextBox FullNameTBox;
    private System.Windows.Forms.Label СomputerLbl;
    private System.Windows.Forms.GroupBox AddGBox;
    private System.Windows.Forms.Button ExitBtn;
    private System.Windows.Forms.Button ClearBtn;
    private System.Windows.Forms.Button AddBtn;
    private System.Windows.Forms.Panel AddPanel;
    private System.Windows.Forms.Label PhoneValiadtionLbl;
    private System.Windows.Forms.TextBox PhoneTBox;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label EmailValiadtionLbl;
    private System.Windows.Forms.TextBox EmailTBox;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label LicenseNoValiadtionLbl;
    private System.Windows.Forms.TextBox LicenseNoTBox;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label CategoriesValiadtionLbl;
    private System.Windows.Forms.TextBox CategoriesTBox;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.DateTimePicker HireDateDTP;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label StatusValiadtionLbl;
    private System.Windows.Forms.ComboBox StatusCodeCBox;
    private System.Windows.Forms.Label label8;
  }
}