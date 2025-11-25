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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace DrivingSchoolApp.Forms.Dictionary {
  public partial class UpdateInstructorsForm : Form {
    private int _InstructorsId = 0;
    private Instructors _selectedInstructors = new Instructors();
    private InstructorsProvider _InstructorsProvider = new InstructorsProvider();
    private ValidationMy _validation = new ValidationMy();

    public UpdateInstructorsForm(int InstructorsId) {
      InitializeComponent();
      _InstructorsId = InstructorsId;
      LoadAllDate();
    }

    private void SaveBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _InstructorsProvider.UpdateInstructor(FullNameTBox.Text, PhoneTBox.Text, EmailTBox.Text, LicenseNoTBox.Text,
          CategoriesTBox.Text, HireDateDTP.Value, StatusCodeCBox.Text, _InstructorsId);
        this.Close();
      }
    }

    private void DeleteBtn_Click(object sender, EventArgs e) {
      if (MessageBox.Show("Ви дійсно хочете видалити цього інструктора?",
                          "Підтвердження видалення",
                          MessageBoxButtons.YesNo,
                          MessageBoxIcon.Question) == DialogResult.Yes) {
        bool deleted = _InstructorsProvider.DeleteInstructor(_InstructorsId);
        if (deleted)
          this.Close(); // форма закривається лише після успішного видалення
      }
    }


    private void ExitBtn_Click(object sender, EventArgs e) {
      this.Close();
    }

    private void LoadAllDate() {
      _selectedInstructors = _InstructorsProvider.SelectedInstructorById(_InstructorsId);
      FullNameTBox.Text = _selectedInstructors.FullName;
      PhoneTBox.Text = _selectedInstructors.Phone;
      EmailTBox.Text = _selectedInstructors.Email;
      LicenseNoTBox.Text = _selectedInstructors.LicenseNo;
      CategoriesTBox.Text = _selectedInstructors.Categories;
      HireDateDTP.Value = _selectedInstructors.HireDate;
      StatusCodeCBox.Text = _selectedInstructors.StatusCode;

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
