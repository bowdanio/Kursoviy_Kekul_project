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
  public partial class UpdateLessonsForm : Form {
    private int _LessonsId = 0;
    private ValidationMy _validation = new ValidationMy();

    private Lessons _selectedLessons = new Lessons();
    private LessonsProvider _LessonsProvider = new LessonsProvider();
    private InstructorsProvider _InstructorsProvider = new InstructorsProvider();
    private List<Instructors> _InstructorsList = new List<Instructors>();
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupsList = new List<Groups>();
    private VehiclesProvider _VehiclesProvider = new VehiclesProvider();
    private List<Vehicles> _VehiclesList = new List<Vehicles>();


    public UpdateLessonsForm(int LessonsId) {
      InitializeComponent();
      _LessonsId = LessonsId;
      LoadAllDate();
    }

    private void SaveBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        DateTime dt = new DateTime(LessonDateDtDTP.Value.Year, LessonDateDtDTP.Value.Month, LessonDateDtDTP.Value.Day,
  LessonTimeDtDTP.Value.Hour, LessonTimeDtDTP.Value.Minute, LessonTimeDtDTP.Value.Second);
        int? selectedVehicleId = (int)VehicleCBox.SelectedValue;
        if (selectedVehicleId == 0) selectedVehicleId = null; // теорія => без авто

        _LessonsProvider.UpdateLesson(Convert.ToInt32(GroupCBox.SelectedValue), Convert.ToInt32(InstructorCBox.SelectedValue),
          selectedVehicleId, dt, Convert.ToInt32(DurationMinTBox.Text),
          LessonTypeCBox.Text, LocationTBox.Text, NotesTBox.Text, _LessonsId);
        this.Close();
      }
    }

    private void DeleteBtn_Click(object sender, EventArgs e) {
      if (MessageBox.Show("Ви дійсно хочете видалити цей елемент?", "Видалити", MessageBoxButtons.YesNo) == DialogResult.Yes) {
        _LessonsProvider.DeleteLesson(_LessonsId);
        this.Close();
      }
    }

    private void ExitBtn_Click(object sender, EventArgs e) {
      this.Close();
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

      _selectedLessons = _LessonsProvider.SelectedLessonById(_LessonsId);
      GroupCBox.SelectedValue = _selectedLessons.GroupId;
      InstructorCBox.SelectedValue = _selectedLessons.InstructorId;
      if (_selectedLessons.VehicleId.HasValue) {
        VehicleCBox.SelectedValue = _selectedLessons.VehicleId.Value;
      } else {
        VehicleCBox.SelectedValue = 0; // теоретичне заняття → пункт "Без транспортного засобу"
      }
      LessonDateDtDTP.Value = _selectedLessons.LessonDt;
      LessonTimeDtDTP.Value = _selectedLessons.LessonDt;
      DurationMinTBox.Text = _selectedLessons.DurationMin.ToString();
      LessonTypeCBox.Text = _selectedLessons.LessonType;
      LocationTBox.Text = _selectedLessons.Location;
      NotesTBox.Text = _selectedLessons.Notes;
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


  }
}
