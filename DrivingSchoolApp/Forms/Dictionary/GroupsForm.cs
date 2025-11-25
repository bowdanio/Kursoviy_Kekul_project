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
  public partial class GroupsForm : Form {
    private int _selectedRowIndex = 0;
    private ValidationMy _validation = new ValidationMy();
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupsList = new List<Groups>();

    public GroupsForm() {
      InitializeComponent();
      DataLoad();
    }

    private void AddBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _GroupsProvider.InsertGroup(GroupNameTBox.Text, GroupsCodeTBox.Text, ScheduleNoteTBox.Text);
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

    private void GroupsGridView_CellClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && GroupsGridView[0, e.RowIndex].Value.ToString() != _GroupsList[0].Message) {
        _selectedRowIndex = e.RowIndex;
        UpdateGroupsForm updateGroupsForm = new UpdateGroupsForm(Convert.ToInt32(GroupsGridView[0, e.RowIndex].Value.ToString()));
        updateGroupsForm.ShowDialog();
        DataLoad();
      }
    }

    private void DataLoad() {
      int firstRowIndex = 0;
      if (GroupsGridView.FirstDisplayedScrollingRowIndex > 0) {
        firstRowIndex = GroupsGridView.FirstDisplayedScrollingRowIndex;
      }
      try {
        _GroupsList = _GroupsProvider.GetAllGroups();
        LoadDataInGroupsGridView(_GroupsList);
        if (_selectedRowIndex == GroupsGridView.Rows.Count) {
          _selectedRowIndex = GroupsGridView.Rows.Count - 1;
        }
        if (_selectedRowIndex >= 0) {
          GroupsGridView.FirstDisplayedScrollingRowIndex = firstRowIndex;
          GroupsGridView.Rows[_selectedRowIndex].Selected = true;
        }
      } catch { }
    }

    private void LoadDataInGroupsGridView(List<Groups> GroupsList) {
      GroupsGridView.DataSource = null;
      GroupsGridView.Columns.Clear();
      GroupsGridView.AutoGenerateColumns = false;
      GroupsGridView.RowHeadersVisible = false;

      GroupsGridView.DataSource = GroupsList;

      if (GroupsList.Count > 0) {
        if (GroupsList[0].Message == NamesMy.NoDataNames.NoDataInGroups) {
          DataGridViewColumn messageColumn = new DataGridViewTextBoxColumn();
          messageColumn.DataPropertyName = "Message";
          messageColumn.Width = GroupsGridView.Width - NamesMy.SizeOptins.MinusSizePanel;
          GroupsGridView.Columns.Add(messageColumn);
        } else {
          DataGridViewColumn GroupsIdColumn = new DataGridViewTextBoxColumn();
          GroupsIdColumn.DataPropertyName = "GroupId";
          GroupsGridView.Columns.Add(GroupsIdColumn);
          GroupsGridView.Columns[0].Visible = false;

          DataGridViewColumn numberColumn = new DataGridViewTextBoxColumn();
          numberColumn.HeaderText = "№ ";
          numberColumn.DataPropertyName = "Number";
          numberColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          numberColumn.Width = NamesMy.SizeOptins.NumberSize;
          GroupsGridView.Columns.Add(numberColumn);

          DataGridViewColumn GroupsNameColumn = new DataGridViewTextBoxColumn();
          GroupsNameColumn.HeaderText = "Група";
          GroupsNameColumn.DataPropertyName = "GroupName";
          GroupsNameColumn.Width = NamesMy.SizeOptins.NameSize;
          GroupsGridView.Columns.Add(GroupsNameColumn);

          DataGridViewColumn GroupsCodeColumn = new DataGridViewTextBoxColumn();
          GroupsCodeColumn.HeaderText = "Категорія";
          GroupsCodeColumn.DataPropertyName = "GroupsCode";
          GroupsCodeColumn.Width = 60;
          GroupsGridView.Columns.Add(GroupsCodeColumn);

        }
        for (int i = 0; i < GroupsGridView.Columns.Count; i++) {
          GroupsGridView.Columns[i].HeaderCell.Style.BackColor = Color.LightGray;
        }
      }
    }

    private void ClearAllControls() {
      GroupNameTBox.Text = String.Empty;
      GroupsCodeTBox.Text = String.Empty;
      ScheduleNoteTBox.Text = String.Empty;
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
