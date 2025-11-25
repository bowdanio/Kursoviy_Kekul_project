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
  public partial class UpdateVehiclesForm : Form {
    private int _VehicleId = 0;
    private ValidationMy _validation = new ValidationMy();
    private VehiclesProvider _VehiclesProvider = new VehiclesProvider();
    private List<Instructors> _InstructorsList = new List<Instructors>();
    private InstructorsProvider _InstructorsProvider = new InstructorsProvider();
    private Vehicles _selectedVehicles = new Vehicles();


    public UpdateVehiclesForm(int VehicleId) {
      InitializeComponent();
      _VehicleId = VehicleId;
      LoadAllDate();
    }


    private void SaveBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _VehiclesProvider.UpdateVehicle(PlateNoTBox.Text, MakeModelTBox.Text, Convert.ToInt32(ModelYearTBox.Text), TransmissionCBox.Text,
           Convert.ToInt32(InstructorCBox.SelectedValue), AvailabilityCBox.Text, Convert.ToInt32(OdometerKmTBox.Text), _VehicleId);
        this.Close();
      }
    }

    private void DeleteBtn_Click(object sender, EventArgs e) {
      if (MessageBox.Show("Ви дійсно хочете видалити цей транспортний засіб?",
                          "Підтвердження видалення",
                          MessageBoxButtons.YesNo,
                          MessageBoxIcon.Question) == DialogResult.Yes) {
        bool deleted = _VehiclesProvider.DeleteVehicle(_VehicleId);
        if (deleted)
          this.Close(); // форма закривається лише якщо видалення виконано успішно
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

      _selectedVehicles = _VehiclesProvider.SelectedVehicleById(_VehicleId);
      PlateNoTBox.Text = _selectedVehicles.PlateNo;
      MakeModelTBox.Text = _selectedVehicles.MakeModel;
      ModelYearTBox.Text = _selectedVehicles.ModelYear.ToString();
      TransmissionCBox.Text = _selectedVehicles.Transmission;
      InstructorCBox.SelectedValue = _selectedVehicles.ResponsibleInstructorId;
      AvailabilityCBox.Text = _selectedVehicles.Availability;
      OdometerKmTBox.Text = _selectedVehicles.OdometerKm.ToString();

    }

    private bool IsDataEnteringCorrect() {
      bool isCorrect = true;
      if (_validation.IsDataEntering(PlateNoTBox.Text)) {
        PlateNoValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        PlateNoValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsDataEntering(MakeModelTBox.Text)) {
        MakeModelValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        MakeModelValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsIntInScope(1980, 2030, ModelYearTBox.Text)) {
        ModelYearValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        ModelYearValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (_validation.IsIntInScope(0, 2000000, OdometerKmTBox.Text)) {
        OdometerKmValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        OdometerKmValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      if (Convert.ToInt32(InstructorCBox.SelectedValue) > 0) {
        InstructorValiadtionLbl.Text = NamesMy.ProgramButtons.RequiredValidation;
      } else {
        InstructorValiadtionLbl.Text = NamesMy.ProgramButtons.ErrorValidation;
        isCorrect = false;
      }
      return isCorrect;
    }


  }
}
