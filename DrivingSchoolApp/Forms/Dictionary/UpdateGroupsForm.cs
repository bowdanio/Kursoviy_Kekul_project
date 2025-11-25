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
  public partial class UpdateGroupsForm : Form {
    private int _GroupsId = 0;
    private Groups _selectedGroups = new Groups();
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private ValidationMy _validation = new ValidationMy();

    public UpdateGroupsForm(int GroupsId) {
      InitializeComponent();
      _GroupsId = GroupsId;
      LoadAllDate();
    }

    private void SaveBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _GroupsProvider.UpdateGroup(GroupNameTBox.Text, GroupsCodeTBox.Text, ScheduleNoteTBox.Text, _GroupsId);
        this.Close();
      }
    }

    private void DeleteBtn_Click(object sender, EventArgs e) {
      if (MessageBox.Show("Ви дійсно хочете видалити цю групу?",
                          "Підтвердження видалення",
                          MessageBoxButtons.YesNo,
                          MessageBoxIcon.Question) == DialogResult.Yes) {
        bool deleted = _GroupsProvider.DeleteGroup(_GroupsId);
        if (deleted)
          this.Close(); // закриваємо форму лише якщо видалення виконано
      }
    }


    private void ExitBtn_Click(object sender, EventArgs e) {
      this.Close();
    }

    private void LoadAllDate() {
      _selectedGroups = _GroupsProvider.SelectedGroupByGroupId(_GroupsId);
      GroupNameTBox.Text = _selectedGroups.GroupName;
      GroupsCodeTBox.Text = _selectedGroups.GroupsCode;
      ScheduleNoteTBox.Text = _selectedGroups.ScheduleNote;
    }


    private bool IsDataEnteringCorrect() {
      bool isCorrect = true;
      if (_validation.IsDataEntering(GroupNameTBox.Text)) {
        GroupNameValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        GroupNameValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsDataEntering(GroupsCodeTBox.Text)) {
        GroupsCodeValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        GroupsCodeValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      return isCorrect;
    }
  }
}
