namespace DrivingSchoolApp.Forms.Report {
  partial class LessonVolumesForm {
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
      this.ReportTBox = new System.Windows.Forms.TextBox();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.groupBox3 = new System.Windows.Forms.GroupBox();
      this.GroupValiadtionLbl = new System.Windows.Forms.Label();
      this.GroupCBox = new System.Windows.Forms.ComboBox();
      this.label5 = new System.Windows.Forms.Label();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.StartDTP = new System.Windows.Forms.DateTimePicker();
      this.label1 = new System.Windows.Forms.Label();
      this.LastNameLbl = new System.Windows.Forms.Label();
      this.EndDTP = new System.Windows.Forms.DateTimePicker();
      this.FormBtn = new System.Windows.Forms.Button();
      this.ExpBtn = new System.Windows.Forms.Button();
      this.groupBox2.SuspendLayout();
      this.groupBox3.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // ReportTBox
      // 
      this.ReportTBox.BackColor = System.Drawing.SystemColors.Info;
      this.ReportTBox.Dock = System.Windows.Forms.DockStyle.Fill;
      this.ReportTBox.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.ReportTBox.Location = new System.Drawing.Point(0, 126);
      this.ReportTBox.Multiline = true;
      this.ReportTBox.Name = "ReportTBox";
      this.ReportTBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.ReportTBox.Size = new System.Drawing.Size(800, 324);
      this.ReportTBox.TabIndex = 112;
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.ExpBtn);
      this.groupBox2.Controls.Add(this.groupBox3);
      this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
      this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.groupBox2.Location = new System.Drawing.Point(0, 0);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(800, 126);
      this.groupBox2.TabIndex = 111;
      this.groupBox2.TabStop = false;
      // 
      // groupBox3
      // 
      this.groupBox3.Controls.Add(this.GroupValiadtionLbl);
      this.groupBox3.Controls.Add(this.GroupCBox);
      this.groupBox3.Controls.Add(this.label5);
      this.groupBox3.Controls.Add(this.groupBox1);
      this.groupBox3.Controls.Add(this.FormBtn);
      this.groupBox3.Location = new System.Drawing.Point(6, 11);
      this.groupBox3.Name = "groupBox3";
      this.groupBox3.Size = new System.Drawing.Size(505, 109);
      this.groupBox3.TabIndex = 121;
      this.groupBox3.TabStop = false;
      this.groupBox3.Text = "Параметри:";
      // 
      // GroupValiadtionLbl
      // 
      this.GroupValiadtionLbl.AutoSize = true;
      this.GroupValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.GroupValiadtionLbl.Location = new System.Drawing.Point(78, 80);
      this.GroupValiadtionLbl.Name = "GroupValiadtionLbl";
      this.GroupValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.GroupValiadtionLbl.TabIndex = 137;
      this.GroupValiadtionLbl.Text = "*";
      // 
      // GroupCBox
      // 
      this.GroupCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.GroupCBox.FormattingEnabled = true;
      this.GroupCBox.Location = new System.Drawing.Point(96, 76);
      this.GroupCBox.Name = "GroupCBox";
      this.GroupCBox.Size = new System.Drawing.Size(251, 24);
      this.GroupCBox.TabIndex = 135;
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label5.Location = new System.Drawing.Point(20, 80);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(49, 16);
      this.label5.TabIndex = 136;
      this.label5.Text = "Група:";
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.StartDTP);
      this.groupBox1.Controls.Add(this.label1);
      this.groupBox1.Controls.Add(this.LastNameLbl);
      this.groupBox1.Controls.Add(this.EndDTP);
      this.groupBox1.Location = new System.Drawing.Point(6, 21);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(492, 51);
      this.groupBox1.TabIndex = 120;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Період часу:";
      // 
      // StartDTP
      // 
      this.StartDTP.Location = new System.Drawing.Point(49, 21);
      this.StartDTP.Name = "StartDTP";
      this.StartDTP.Size = new System.Drawing.Size(191, 22);
      this.StartDTP.TabIndex = 116;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label1.Location = new System.Drawing.Point(259, 24);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(27, 16);
      this.label1.TabIndex = 119;
      this.label1.Text = "До:";
      // 
      // LastNameLbl
      // 
      this.LastNameLbl.AutoSize = true;
      this.LastNameLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.LastNameLbl.Location = new System.Drawing.Point(13, 24);
      this.LastNameLbl.Name = "LastNameLbl";
      this.LastNameLbl.Size = new System.Drawing.Size(30, 16);
      this.LastNameLbl.TabIndex = 117;
      this.LastNameLbl.Text = "Від:";
      // 
      // EndDTP
      // 
      this.EndDTP.Location = new System.Drawing.Point(295, 21);
      this.EndDTP.Name = "EndDTP";
      this.EndDTP.Size = new System.Drawing.Size(191, 22);
      this.EndDTP.TabIndex = 118;
      // 
      // FormBtn
      // 
      this.FormBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.FormBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.FormBtn.Location = new System.Drawing.Point(354, 75);
      this.FormBtn.Name = "FormBtn";
      this.FormBtn.Size = new System.Drawing.Size(109, 25);
      this.FormBtn.TabIndex = 102;
      this.FormBtn.Text = "Формувати";
      this.FormBtn.UseVisualStyleBackColor = false;
      this.FormBtn.Click += new System.EventHandler(this.FormBtn_Click);
      // 
      // ExpBtn
      // 
      this.ExpBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.ExpBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.ExpBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.ExpBtn.Location = new System.Drawing.Point(678, 87);
      this.ExpBtn.Margin = new System.Windows.Forms.Padding(4);
      this.ExpBtn.Name = "ExpBtn";
      this.ExpBtn.Size = new System.Drawing.Size(109, 25);
      this.ExpBtn.TabIndex = 138;
      this.ExpBtn.Text = "Експорт";
      this.ExpBtn.UseVisualStyleBackColor = false;
      this.ExpBtn.Click += new System.EventHandler(this.ExpBtn_Click);
      // 
      // LessonVolumesForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 450);
      this.Controls.Add(this.ReportTBox);
      this.Controls.Add(this.groupBox2);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "LessonVolumesForm";
      this.ShowIcon = false;
      this.Text = "Аналіз обсягів занять та ресурсів";
      this.groupBox2.ResumeLayout(false);
      this.groupBox3.ResumeLayout(false);
      this.groupBox3.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.TextBox ReportTBox;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.DateTimePicker EndDTP;
    private System.Windows.Forms.Label LastNameLbl;
    private System.Windows.Forms.DateTimePicker StartDTP;
    private System.Windows.Forms.Button FormBtn;
    private System.Windows.Forms.GroupBox groupBox3;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.Label GroupValiadtionLbl;
    private System.Windows.Forms.ComboBox GroupCBox;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Button ExpBtn;
  }
}