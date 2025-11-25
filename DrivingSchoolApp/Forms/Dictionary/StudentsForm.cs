using DrivingSchoolApp.AppCode;
using DrivingSchoolApp.Providers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingSchoolApp.Forms.Dictionary {
  public partial class StudentsForm : Form {
    private int _selectedRowIndex = 0;
    private ValidationMy _validation = new ValidationMy();
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupList = new List<Groups>();
    private StudentsProvider _StudentsProvider = new StudentsProvider();
    private List<Students> _StudentsList = new List<Students>();


    public StudentsForm() {
      InitializeComponent();
      LoadAllDate();
      DataLoad();
    }

    private void AddBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _StudentsProvider.InsertStudent(FullNameTBox.Text, BirthDateDTP.Value, PhoneTBox.Text,
           EmailTBox.Text, DocNoTBox.Text, Convert.ToInt32(GroupCBox.SelectedValue));
        DataLoad();
        ClearAllControls();
      }
    }

    private void ClearBtn_Click(object sender, EventArgs e) {
      ClearAllControls();
    }

    private void ExitBtn_Click(object sender, EventArgs e) {
      this.Close();
    }

    private void StudentsGridView_CellClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && StudentsGridView[0, e.RowIndex].Value.ToString() != _StudentsList[0].Message) {
        _selectedRowIndex = e.RowIndex;
        UpdateStudentsForm updateCategoriesForm =
          new UpdateStudentsForm(Convert.ToInt32(StudentsGridView[0, e.RowIndex].Value.ToString()));
        updateCategoriesForm.ShowDialog();
        DataLoad();
      }
    }


    private void LoadAllDate() {
      _GroupList = _GroupsProvider.GetAllGroups();
      GroupCBox.DataSource = _GroupList;
      GroupCBox.ValueMember = "GroupId";
      GroupCBox.DisplayMember = "GroupName";
    }

    private void DataLoad() {
      int firstRowIndex = 0;
      if (StudentsGridView.FirstDisplayedScrollingRowIndex > 0) {
        firstRowIndex = StudentsGridView.FirstDisplayedScrollingRowIndex;
      }
      try {
        _StudentsList = _StudentsProvider.GetAllStudents();
        LoadDataInDoctorGridView(_StudentsList);
        if (_selectedRowIndex == StudentsGridView.Rows.Count) {
          _selectedRowIndex = StudentsGridView.Rows.Count - 1;
        }
        if (_selectedRowIndex >= 0) {
          StudentsGridView.FirstDisplayedScrollingRowIndex = firstRowIndex;
          StudentsGridView.Rows[_selectedRowIndex].Selected = true;
        }
      } catch { }
    }

    private void LoadDataInDoctorGridView(List<Students> StudentsList) {
      StudentsGridView.DataSource = null;
      StudentsGridView.Columns.Clear();
      StudentsGridView.AutoGenerateColumns = false;
      StudentsGridView.RowHeadersVisible = false;
      StudentsGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
      StudentsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

      StudentsGridView.DataSource = StudentsList;

      if (StudentsList.Count > 0) {
        if (StudentsList[0].Message == NamesMy.NoDataNames.NoDataInStudents) {
          DataGridViewColumn messageColumn = new DataGridViewTextBoxColumn();
          messageColumn.DataPropertyName = "Message";
          messageColumn.Width = StudentsGridView.Width - NamesMy.SizeOptins.MinusSizePanel;
          StudentsGridView.Columns.Add(messageColumn);
        } else {
          DataGridViewColumn StudentIdColumn = new DataGridViewTextBoxColumn();
          StudentIdColumn.DataPropertyName = "StudentId";
          StudentsGridView.Columns.Add(StudentIdColumn);
          StudentsGridView.Columns[0].Visible = false;

          DataGridViewColumn numberColumn = new DataGridViewTextBoxColumn();
          numberColumn.HeaderText = "№ ";
          numberColumn.DataPropertyName = "Number";
          numberColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          numberColumn.Width = NamesMy.SizeOptins.NumberSize;
          StudentsGridView.Columns.Add(numberColumn);

          DataGridViewColumn FullNameColumn = new DataGridViewTextBoxColumn();
          FullNameColumn.HeaderText = "ПІБ";
          FullNameColumn.DataPropertyName = "FullName";
          FullNameColumn.Width = 220;
          StudentsGridView.Columns.Add(FullNameColumn);

          DataGridViewColumn BirthDateColumn = new DataGridViewTextBoxColumn();
          BirthDateColumn.HeaderText = "Дата народження";
          BirthDateColumn.DataPropertyName = "BirthDate";
          BirthDateColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          BirthDateColumn.DefaultCellStyle.Format = "dd.MM.yyyy";
          BirthDateColumn.Width = 140;
          StudentsGridView.Columns.Add(BirthDateColumn);

          DataGridViewColumn PhoneColumn = new DataGridViewTextBoxColumn();
          PhoneColumn.HeaderText = "№ телефону";
          PhoneColumn.DataPropertyName = "Phone";
          PhoneColumn.Width = 140;
          PhoneColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          StudentsGridView.Columns.Add(PhoneColumn);

          DataGridViewColumn DocNoColumn = new DataGridViewTextBoxColumn();
          DocNoColumn.HeaderText = "Паспорт/ID";
          DocNoColumn.DataPropertyName = "DocNo";
          DocNoColumn.Width = 140;
          StudentsGridView.Columns.Add(DocNoColumn);

        }
        for (int i = 0; i < StudentsGridView.Columns.Count; i++) {
          StudentsGridView.Columns[i].HeaderCell.Style.BackColor = Color.LightGray;
        }
      }
    }

    private void ClearAllControls() {
      FullNameTBox.Text = String.Empty;
      BirthDateDTP.Value = DateTime.Now.AddYears(-18);
      PhoneTBox.Text = String.Empty;
      EmailTBox.Text = String.Empty;
      DocNoTBox.Text = String.Empty;
    }

    private bool IsDataEnteringCorrect() {
      bool isCorrect = true;
      if (_validation.IsDataEntering(FullNameTBox.Text)) {
        FullNameValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        FullNameValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsDataEntering(PhoneTBox.Text)) {
        PhoneValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        PhoneValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsDataEntering(EmailTBox.Text)) {
        EmailValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        EmailValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (Convert.ToInt32(GroupCBox.SelectedValue) > 0) {
        GroupValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        GroupValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      return isCorrect;
    }



  }
}
