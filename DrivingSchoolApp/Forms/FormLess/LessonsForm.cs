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

namespace DrivingSchoolApp.Forms.FormLess {
  public partial class LessonsForm : Form {
    private int _selectedRowIndex = 0;
    private ValidationMy _validation = new ValidationMy();
    private InstructorsProvider _InstructorsProvider = new InstructorsProvider();
    private List<Instructors> _InstructorsList = new List<Instructors>();
    private LessonsProvider _LessonsProvider = new LessonsProvider();
    private List<Lessons> _LessonsList = new List<Lessons>();
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupsList = new List<Groups>();
    private VehiclesProvider _VehiclesProvider = new VehiclesProvider();
    private List<Vehicles> _VehiclesList = new List<Vehicles>();


    public LessonsForm() {
      InitializeComponent();
      LoadAllDate();
      DataLoad();
    }

    private void AddBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        DateTime dt = new DateTime(LessonDateDtDTP.Value.Year, LessonDateDtDTP.Value.Month, LessonDateDtDTP.Value.Day,
          LessonTimeDtDTP.Value.Hour, LessonTimeDtDTP.Value.Minute, LessonTimeDtDTP.Value.Second);
        int? selectedVehicleId = (int)VehicleCBox.SelectedValue;
        if (selectedVehicleId == 0) selectedVehicleId = null; // теорія => без авто
        _LessonsProvider.InsertLessons(Convert.ToInt32(GroupCBox.SelectedValue), Convert.ToInt32(InstructorCBox.SelectedValue),
          selectedVehicleId, dt, Convert.ToInt32(DurationMinTBox.Text), 
          LessonTypeCBox.Text, LocationTBox.Text, NotesTBox.Text);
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

    private void LessonsGridView_CellClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && LessonsGridView[0, e.RowIndex].Value.ToString() != _LessonsList[0].Message) {
        _selectedRowIndex = e.RowIndex;
        UpdateLessonsForm updateCategoriesForm =
          new UpdateLessonsForm(Convert.ToInt32(LessonsGridView[0, e.RowIndex].Value.ToString()));
        updateCategoriesForm.ShowDialog();
        DataLoad();
      }
    }

    private void LoadAllDate() {
      _InstructorsList = _InstructorsProvider.GetAllInstructors();
      InstructorCBox.DataSource = _InstructorsList;
      InstructorCBox.ValueMember = "InstructorId";
      InstructorCBox.DisplayMember = "FullName";

      _GroupsList = _GroupsProvider.GetAllGroups();
      GroupCBox.DataSource = _GroupsList;
      GroupCBox.ValueMember = "GroupId";
      GroupCBox.DisplayMember = "GroupName";

      _VehiclesList = _VehiclesProvider.GetVehiclesForComboBox();
      VehicleCBox.DataSource = _VehiclesList;
      VehicleCBox.ValueMember = "VehicleId";
      VehicleCBox.DisplayMember = "PlateNo";
    }

    private void DataLoad() {
      int firstRowIndex = 0;
      LessonTypeCBox.SelectedIndex = 0;
      if (LessonsGridView.FirstDisplayedScrollingRowIndex > 0) {
        firstRowIndex = LessonsGridView.FirstDisplayedScrollingRowIndex;
      }
      try {
        _LessonsList = _LessonsProvider.GetAllLessons();
        LoadDataInDoctorGridView(_LessonsList);
        if (_selectedRowIndex == LessonsGridView.Rows.Count) {
          _selectedRowIndex = LessonsGridView.Rows.Count - 1;
        }
        if (_selectedRowIndex >= 0) {
          LessonsGridView.FirstDisplayedScrollingRowIndex = firstRowIndex;
          LessonsGridView.Rows[_selectedRowIndex].Selected = true;
        }
      } catch { }
    }

    private void LoadDataInDoctorGridView(List<Lessons> LessonsList) {
      LessonsGridView.DataSource = null;
      LessonsGridView.Columns.Clear();
      LessonsGridView.AutoGenerateColumns = false;
      LessonsGridView.RowHeadersVisible = false;
      LessonsGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
      LessonsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

      LessonsGridView.DataSource = LessonsList;

      if (LessonsList.Count > 0) {
        if (LessonsList[0].Message == NamesMy.NoDataNames.NoDataInLessons) {
          DataGridViewColumn messageColumn = new DataGridViewTextBoxColumn();
          messageColumn.DataPropertyName = "Message";
          messageColumn.Width = LessonsGridView.Width - NamesMy.SizeOptins.MinusSizePanel;
          LessonsGridView.Columns.Add(messageColumn);
        } else {
          DataGridViewColumn LessonIdColumn = new DataGridViewTextBoxColumn();
          LessonIdColumn.DataPropertyName = "LessonId";
          LessonsGridView.Columns.Add(LessonIdColumn);
          LessonsGridView.Columns[0].Visible = false;

          DataGridViewColumn numberColumn = new DataGridViewTextBoxColumn();
          numberColumn.HeaderText = "№ ";
          numberColumn.DataPropertyName = "Number";
          numberColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          numberColumn.Width = NamesMy.SizeOptins.NumberSize;
          LessonsGridView.Columns.Add(numberColumn);

          DataGridViewColumn LessonDtColumn = new DataGridViewTextBoxColumn();
          LessonDtColumn.HeaderText = "Початок заняття";
          LessonDtColumn.DataPropertyName = "LessonDt";
          LessonDtColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          LessonDtColumn.Width = 140;
          LessonsGridView.Columns.Add(LessonDtColumn);

          DataGridViewColumn DurationMinColumn = new DataGridViewTextBoxColumn();
          DurationMinColumn.HeaderText = "Тривалість";
          DurationMinColumn.DataPropertyName = "DurationMin";
          DurationMinColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          DurationMinColumn.Width = NamesMy.SizeOptins.NumberSize;
          LessonsGridView.Columns.Add(DurationMinColumn);


          DataGridViewColumn LessonTypeColumn = new DataGridViewTextBoxColumn();
          LessonTypeColumn.HeaderText = "Тип заняття";
          LessonTypeColumn.DataPropertyName = "LessonType";
          LessonTypeColumn.Width = 100;
          LessonsGridView.Columns.Add(LessonTypeColumn);

          DataGridViewColumn InstructorNameColumn = new DataGridViewTextBoxColumn();
          InstructorNameColumn.HeaderText = "ПІБ";
          InstructorNameColumn.DataPropertyName = "InstructorName";
          InstructorNameColumn.Width = 220;
          LessonsGridView.Columns.Add(InstructorNameColumn);

          DataGridViewColumn GroupNameColumn = new DataGridViewTextBoxColumn();
          GroupNameColumn.HeaderText = "Група";
          GroupNameColumn.DataPropertyName = "GroupName";
          GroupNameColumn.Width = 140;
          LessonsGridView.Columns.Add(GroupNameColumn);

          DataGridViewColumn PlateNoColumn = new DataGridViewTextBoxColumn();
          PlateNoColumn.HeaderText = "№ автомобіля";
          PlateNoColumn.DataPropertyName = "PlateNo";
          PlateNoColumn.Width = 110;
          LessonsGridView.Columns.Add(PlateNoColumn);

        }
        for (int i = 0; i < LessonsGridView.Columns.Count; i++) {
          LessonsGridView.Columns[i].HeaderCell.Style.BackColor = Color.LightGray;
        }
      }
    }

    private void ClearAllControls() {
      LessonDateDtDTP.Value = DateTime.Now.AddDays(1);
      LessonTimeDtDTP.Value = DateTime.Now.AddDays(1);

      DurationMinTBox.Text = "80";
      LocationTBox.Text = String.Empty;
      NotesTBox.Text = String.Empty;
    }

    private bool IsDataEnteringCorrect() {
      bool isCorrect = true;
      if (Convert.ToInt32(GroupCBox.SelectedValue) > 0) {
        GroupValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        GroupValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (Convert.ToInt32(InstructorCBox.SelectedValue) > 0) {
        InstructorValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        InstructorValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsIntInScope(30, 240, DurationMinTBox.Text)) {
        DurationMinValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        DurationMinValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsDataEntering(LocationTBox.Text)) {
        LocationValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        LocationValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      return isCorrect;
    }

    private void LessonsGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e) {
      if (LessonsGridView.Columns[e.ColumnIndex].DataPropertyName == "PlateNo") {
        if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString())) {
          e.Value = "— без авто —";
          e.FormattingApplied = true;
        }
      }
    }
  }
}
