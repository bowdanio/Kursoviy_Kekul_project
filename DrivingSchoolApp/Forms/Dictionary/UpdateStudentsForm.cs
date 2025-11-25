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

  public partial class UpdateStudentsForm : Form {
    private int _StudentsId = 0;
    private Students _selectedStudents = new Students();
    private StudentsProvider _StudentsProvider = new StudentsProvider();
    private ValidationMy _validation = new ValidationMy();
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupList = new List<Groups>();



    public UpdateStudentsForm(int StudentsId) {
      InitializeComponent();
      _StudentsId = StudentsId;
      LoadAllDate();
    }

    private void SaveBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _StudentsProvider.UpdateStudent(FullNameTBox.Text, BirthDateDTP.Value, PhoneTBox.Text,
           EmailTBox.Text, DocNoTBox.Text, Convert.ToInt32(GroupCBox.SelectedValue), _StudentsId);
        this.Close();
      }
    }

    private void DeleteBtn_Click(object sender, EventArgs e) {
      if (MessageBox.Show("Ви дійсно хочете видалити цей елемент?", "Видалити", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        _StudentsProvider.DeleteStudent(_StudentsId);
        this.Close();
      }
    }

    private void ExitBtn_Click(object sender, EventArgs e) {
      this.Close();
    }

    private void LoadAllDate() {
      _GroupList = _GroupsProvider.GetAllGroups();
      GroupCBox.DataSource = _GroupList;
      GroupCBox.ValueMember = "GroupId";
      GroupCBox.DisplayMember = "GroupName";

      _selectedStudents = _StudentsProvider.SelectedStudentById(_StudentsId);
      FullNameTBox.Text = _selectedStudents.FullName;
      BirthDateDTP.Value = _selectedStudents.BirthDate;
      PhoneTBox.Text = _selectedStudents.Phone;
      EmailTBox.Text = _selectedStudents.Email;
      DocNoTBox.Text = _selectedStudents.DocNo;
      GroupCBox.SelectedValue = _selectedStudents.GroupId;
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
