using DrivingSchoolApp.AppCode;
using DrivingSchoolApp.Providers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingSchoolApp.Forms.Dictionary {
  public partial class InstructorsForm : Form {
    private int _selectedRowIndex = 0;
    private ValidationMy _validation = new ValidationMy();
    private InstructorsProvider _InstructorsProvider = new InstructorsProvider();
    private List<Instructors> _InstructorsList = new List<Instructors>();


    public InstructorsForm() {
      InitializeComponent();
      DataLoad();
    }

    private void AddBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _InstructorsProvider.InsertInstructor(FullNameTBox.Text, PhoneTBox.Text, EmailTBox.Text, LicenseNoTBox.Text,
          CategoriesTBox.Text, HireDateDTP.Value, StatusCodeCBox.Text);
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

    private void InstructorsGridView_CellClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && InstructorsGridView[0, e.RowIndex].Value.ToString() != _InstructorsList[0].Message) {
        _selectedRowIndex = e.RowIndex;
        UpdateInstructorsForm updateInstructorsForm = new UpdateInstructorsForm(Convert.ToInt32(InstructorsGridView[0, e.RowIndex].Value.ToString()));
        updateInstructorsForm.ShowDialog();
        DataLoad();
      }
    }

    private void DataLoad() {
      StatusCodeCBox.SelectedIndex = 0;
      int firstRowIndex = 0;
      if (InstructorsGridView.FirstDisplayedScrollingRowIndex > 0) {
        firstRowIndex = InstructorsGridView.FirstDisplayedScrollingRowIndex;
      }
      try {
        _InstructorsList = _InstructorsProvider.GetAllInstructors();
        LoadDataInInstructorsGridView(_InstructorsList);
        if (_selectedRowIndex == InstructorsGridView.Rows.Count) {
          _selectedRowIndex = InstructorsGridView.Rows.Count - 1;
        }
        if (_selectedRowIndex >= 0) {
          InstructorsGridView.FirstDisplayedScrollingRowIndex = firstRowIndex;
          InstructorsGridView.Rows[_selectedRowIndex].Selected = true;
        }
      } catch { }
    }

    private void LoadDataInInstructorsGridView(List<Instructors> InstructorsList) {
      InstructorsGridView.DataSource = null;
      InstructorsGridView.Columns.Clear();
      InstructorsGridView.AutoGenerateColumns = false;
      InstructorsGridView.RowHeadersVisible = false;

      InstructorsGridView.DataSource = InstructorsList;

      if (InstructorsList.Count > 0) {
        if (InstructorsList[0].Message == NamesMy.NoDataNames.NoDataInInstructors) {
          DataGridViewColumn messageColumn = new DataGridViewTextBoxColumn();
          messageColumn.DataPropertyName = "Message";
          messageColumn.Width = InstructorsGridView.Width - NamesMy.SizeOptins.MinusSizePanel;
          InstructorsGridView.Columns.Add(messageColumn);
        } else {
          DataGridViewColumn InstructorsIdColumn = new DataGridViewTextBoxColumn();
          InstructorsIdColumn.DataPropertyName = "InstructorId";
          InstructorsGridView.Columns.Add(InstructorsIdColumn);
          InstructorsGridView.Columns[0].Visible = false;

          DataGridViewColumn numberColumn = new DataGridViewTextBoxColumn();
          numberColumn.HeaderText = "№ ";
          numberColumn.DataPropertyName = "Number";
          numberColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          numberColumn.Width = NamesMy.SizeOptins.NumberSize;
          InstructorsGridView.Columns.Add(numberColumn);

          DataGridViewColumn FullNameColumn = new DataGridViewTextBoxColumn();
          FullNameColumn.HeaderText = "ПІБ";
          FullNameColumn.DataPropertyName = "FullName";
          FullNameColumn.Width = 220;
          InstructorsGridView.Columns.Add(FullNameColumn);

          DataGridViewColumn PhoneColumn = new DataGridViewTextBoxColumn();
          PhoneColumn.HeaderText = "№ телефону";
          PhoneColumn.DataPropertyName = "Phone";
          PhoneColumn.Width = 160;
          InstructorsGridView.Columns.Add(PhoneColumn);

          DataGridViewColumn LicenseNoColumn = new DataGridViewTextBoxColumn();
          LicenseNoColumn.HeaderText = "№ посвідчення";
          LicenseNoColumn.DataPropertyName = "LicenseNo";
          LicenseNoColumn.Width = 150;
          InstructorsGridView.Columns.Add(LicenseNoColumn);

          DataGridViewColumn CategoriesColumn = new DataGridViewTextBoxColumn();
          CategoriesColumn.HeaderText = "Категорії";
          CategoriesColumn.DataPropertyName = "LicenseNo";
          CategoriesColumn.Width = 100;
          InstructorsGridView.Columns.Add(CategoriesColumn);

          DataGridViewColumn HireDateColumn = new DataGridViewTextBoxColumn();
          HireDateColumn.HeaderText = "Дата прийняття";
          HireDateColumn.DataPropertyName = "HireDate";
          // Формат дати: день.місяць.рік
          HireDateColumn.DefaultCellStyle.Format = "dd.MM.yyyy";
          HireDateColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          HireDateColumn.Width = 140;
          InstructorsGridView.Columns.Add(HireDateColumn);

          DataGridViewColumn StatusCodeColumn = new DataGridViewTextBoxColumn();
          StatusCodeColumn.HeaderText = "Статус";
          StatusCodeColumn.DataPropertyName = "StatusCode";
          StatusCodeColumn.Width = 100;
          InstructorsGridView.Columns.Add(StatusCodeColumn);
        }
        for (int i = 0; i < InstructorsGridView.Columns.Count; i++) {
          InstructorsGridView.Columns[i].HeaderCell.Style.BackColor = Color.LightGray;
        }
      }
    }

    private void ClearAllControls() {
      StatusCodeCBox.SelectedIndex = 0;
      FullNameTBox.Text = String.Empty;
      PhoneTBox.Text = String.Empty;
      EmailTBox.Text = String.Empty;
      LicenseNoTBox.Text = String.Empty;
      CategoriesTBox.Text = String.Empty;
      HireDateDTP.Value = DateTime.Now;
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
      if (_validation.IsDataEntering(LicenseNoTBox.Text)) {
        LicenseNoValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        LicenseNoValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsDataEntering(CategoriesTBox.Text)) {
        CategoriesValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        CategoriesValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      return isCorrect;
    }


  }
}
