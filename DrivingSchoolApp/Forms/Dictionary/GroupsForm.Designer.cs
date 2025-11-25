namespace DrivingSchoolApp.Forms.Dictionary {
  partial class GroupsForm {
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
      this.GroupsGridView = new System.Windows.Forms.DataGridView();
      this.GroupNameValiadtionLbl = new System.Windows.Forms.Label();
      this.ScheduleNoteTBox = new System.Windows.Forms.TextBox();
      this.GroupNameTBox = new System.Windows.Forms.TextBox();
      this.DescriptionLbl = new System.Windows.Forms.Label();
      this.СomputerLbl = new System.Windows.Forms.Label();
      this.AddGBox = new System.Windows.Forms.GroupBox();
      this.ExitBtn = new System.Windows.Forms.Button();
      this.ClearBtn = new System.Windows.Forms.Button();
      this.AddBtn = new System.Windows.Forms.Button();
      this.AddPanel = new System.Windows.Forms.Panel();
      this.GroupsCodeValiadtionLbl = new System.Windows.Forms.Label();
      this.GroupsCodeTBox = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      ((System.ComponentModel.ISupportInitialize)(this.GroupsGridView)).BeginInit();
      this.AddGBox.SuspendLayout();
      this.AddPanel.SuspendLayout();
      this.SuspendLayout();
      // 
      // GroupsGridView
      // 
      this.GroupsGridView.AllowUserToAddRows = false;
      this.GroupsGridView.AllowUserToDeleteRows = false;
      dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
      this.GroupsGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
      this.GroupsGridView.BackgroundColor = System.Drawing.SystemColors.Control;
      this.GroupsGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.GroupsGridView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.GroupsGridView.GridColor = System.Drawing.SystemColors.Control;
      this.GroupsGridView.Location = new System.Drawing.Point(365, 0);
      this.GroupsGridView.MultiSelect = false;
      this.GroupsGridView.Name = "GroupsGridView";
      this.GroupsGridView.ReadOnly = true;
      this.GroupsGridView.RowHeadersWidth = 20;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.GroupsGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
      this.GroupsGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.GroupsGridView.Size = new System.Drawing.Size(435, 305);
      this.GroupsGridView.TabIndex = 133;
      this.GroupsGridView.TabStop = false;
      this.GroupsGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GroupsGridView_CellClick);
      // 
      // GroupNameValiadtionLbl
      // 
      this.GroupNameValiadtionLbl.AutoSize = true;
      this.GroupNameValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.GroupNameValiadtionLbl.Location = new System.Drawing.Point(99, 18);
      this.GroupNameValiadtionLbl.Name = "GroupNameValiadtionLbl";
      this.GroupNameValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.GroupNameValiadtionLbl.TabIndex = 23;
      this.GroupNameValiadtionLbl.Text = "*";
      // 
      // ScheduleNoteTBox
      // 
      this.ScheduleNoteTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.ScheduleNoteTBox.Location = new System.Drawing.Point(9, 90);
      this.ScheduleNoteTBox.MaxLength = 1500;
      this.ScheduleNoteTBox.Multiline = true;
      this.ScheduleNoteTBox.Name = "ScheduleNoteTBox";
      this.ScheduleNoteTBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.ScheduleNoteTBox.Size = new System.Drawing.Size(319, 156);
      this.ScheduleNoteTBox.TabIndex = 3;
      // 
      // GroupNameTBox
      // 
      this.GroupNameTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.GroupNameTBox.Location = new System.Drawing.Point(117, 15);
      this.GroupNameTBox.MaxLength = 250;
      this.GroupNameTBox.Name = "GroupNameTBox";
      this.GroupNameTBox.Size = new System.Drawing.Size(211, 22);
      this.GroupNameTBox.TabIndex = 1;
      // 
      // DescriptionLbl
      // 
      this.DescriptionLbl.AutoSize = true;
      this.DescriptionLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.DescriptionLbl.Location = new System.Drawing.Point(6, 71);
      this.DescriptionLbl.Name = "DescriptionLbl";
      this.DescriptionLbl.Size = new System.Drawing.Size(203, 16);
      this.DescriptionLbl.TabIndex = 1;
      this.DescriptionLbl.Text = "Примітка до розкладу занять:";
      // 
      // СomputerLbl
      // 
      this.СomputerLbl.AutoSize = true;
      this.СomputerLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.СomputerLbl.Location = new System.Drawing.Point(6, 16);
      this.СomputerLbl.Name = "СomputerLbl";
      this.СomputerLbl.Size = new System.Drawing.Size(93, 16);
      this.СomputerLbl.TabIndex = 0;
      this.СomputerLbl.Text = "Назва групи:";
      // 
      // AddGBox
      // 
      this.AddGBox.Controls.Add(this.label3);
      this.AddGBox.Controls.Add(this.GroupsCodeValiadtionLbl);
      this.AddGBox.Controls.Add(this.GroupsCodeTBox);
      this.AddGBox.Controls.Add(this.label2);
      this.AddGBox.Controls.Add(this.ExitBtn);
      this.AddGBox.Controls.Add(this.ClearBtn);
      this.AddGBox.Controls.Add(this.AddBtn);
      this.AddGBox.Controls.Add(this.GroupNameValiadtionLbl);
      this.AddGBox.Controls.Add(this.ScheduleNoteTBox);
      this.AddGBox.Controls.Add(this.GroupNameTBox);
      this.AddGBox.Controls.Add(this.DescriptionLbl);
      this.AddGBox.Controls.Add(this.СomputerLbl);
      this.AddGBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.AddGBox.Location = new System.Drawing.Point(12, 5);
      this.AddGBox.Name = "AddGBox";
      this.AddGBox.Size = new System.Drawing.Size(341, 293);
      this.AddGBox.TabIndex = 0;
      this.AddGBox.TabStop = false;
      // 
      // ExitBtn
      // 
      this.ExitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      this.ExitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.ExitBtn.Location = new System.Drawing.Point(235, 252);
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
      this.ClearBtn.Location = new System.Drawing.Point(133, 252);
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
      this.AddBtn.Location = new System.Drawing.Point(31, 252);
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
      this.AddPanel.Size = new System.Drawing.Size(365, 305);
      this.AddPanel.TabIndex = 132;
      // 
      // GroupsCodeValiadtionLbl
      // 
      this.GroupsCodeValiadtionLbl.AutoSize = true;
      this.GroupsCodeValiadtionLbl.ForeColor = System.Drawing.Color.Red;
      this.GroupsCodeValiadtionLbl.Location = new System.Drawing.Point(99, 46);
      this.GroupsCodeValiadtionLbl.Name = "GroupsCodeValiadtionLbl";
      this.GroupsCodeValiadtionLbl.Size = new System.Drawing.Size(12, 16);
      this.GroupsCodeValiadtionLbl.TabIndex = 26;
      this.GroupsCodeValiadtionLbl.Text = "*";
      // 
      // GroupsCodeTBox
      // 
      this.GroupsCodeTBox.BackColor = System.Drawing.SystemColors.HighlightText;
      this.GroupsCodeTBox.Location = new System.Drawing.Point(117, 43);
      this.GroupsCodeTBox.MaxLength = 1;
      this.GroupsCodeTBox.Name = "GroupsCodeTBox";
      this.GroupsCodeTBox.Size = new System.Drawing.Size(61, 22);
      this.GroupsCodeTBox.TabIndex = 2;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label2.Location = new System.Drawing.Point(6, 44);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(95, 16);
      this.label2.TabIndex = 24;
      this.label2.Text = "Код категорії:";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label3.Location = new System.Drawing.Point(184, 46);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(85, 16);
      this.label3.TabIndex = 27;
      this.label3.Text = "(A, B, C, D, E)";
      // 
      // GroupsForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 305);
      this.Controls.Add(this.GroupsGridView);
      this.Controls.Add(this.AddPanel);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "GroupsForm";
      this.ShowIcon = false;
      this.Text = "Групи";
      ((System.ComponentModel.ISupportInitialize)(this.GroupsGridView)).EndInit();
      this.AddGBox.ResumeLayout(false);
      this.AddGBox.PerformLayout();
      this.AddPanel.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.DataGridView GroupsGridView;
    private System.Windows.Forms.Label GroupNameValiadtionLbl;
    private System.Windows.Forms.TextBox ScheduleNoteTBox;
    private System.Windows.Forms.TextBox GroupNameTBox;
    private System.Windows.Forms.Label DescriptionLbl;
    private System.Windows.Forms.Label СomputerLbl;
    private System.Windows.Forms.GroupBox AddGBox;
    private System.Windows.Forms.Button ExitBtn;
    private System.Windows.Forms.Button ClearBtn;
    private System.Windows.Forms.Button AddBtn;
    private System.Windows.Forms.Panel AddPanel;
    private System.Windows.Forms.Label GroupsCodeValiadtionLbl;
    private System.Windows.Forms.TextBox GroupsCodeTBox;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
  }
}