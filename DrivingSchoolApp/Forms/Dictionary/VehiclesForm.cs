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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DrivingSchoolApp.Forms.Dictionary {
  public partial class VehiclesForm : Form {
    private int _selectedRowIndex = 0;
    private ValidationMy _validation = new ValidationMy();
    private InstructorsProvider _InstructorsProvider = new InstructorsProvider();
    private List<Instructors> _GroupList = new List<Instructors>();
    private VehiclesProvider _VehiclesProvider = new VehiclesProvider();
    private List<Vehicles> _VehiclesList = new List<Vehicles>();

    public VehiclesForm() {
      InitializeComponent();
      LoadAllDate();
      DataLoad();
    }

    private void AddBtn_Click(object sender, EventArgs e) {
      if (IsDataEnteringCorrect()) {
        _VehiclesProvider.InsertVehicle(PlateNoTBox.Text, MakeModelTBox.Text, Convert.ToInt32(ModelYearTBox.Text), TransmissionCBox.Text,
           Convert.ToInt32(InstructorCBox.SelectedValue), AvailabilityCBox.Text, Convert.ToInt32(OdometerKmTBox.Text));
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

    private void VehiclesGridView_CellClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && VehiclesGridView[0, e.RowIndex].Value.ToString() != _VehiclesList[0].Message) {
        _selectedRowIndex = e.RowIndex;
        UpdateVehiclesForm updateCategoriesForm =
          new UpdateVehiclesForm(Convert.ToInt32(VehiclesGridView[0, e.RowIndex].Value.ToString()));
        updateCategoriesForm.ShowDialog();
        DataLoad();
      }
    }

    private void LoadAllDate() {
      _GroupList = _InstructorsProvider.GetAllInstructors();
      InstructorCBox.DataSource = _GroupList;
      InstructorCBox.ValueMember = "InstructorId";
      InstructorCBox.DisplayMember = "FullName";
    }

    private void DataLoad() {
      int firstRowIndex = 0;
      TransmissionCBox.SelectedIndex = 0;
      AvailabilityCBox.SelectedIndex = 0;
      if (VehiclesGridView.FirstDisplayedScrollingRowIndex > 0) {
        firstRowIndex = VehiclesGridView.FirstDisplayedScrollingRowIndex;
      }
      try {
        _VehiclesList = _VehiclesProvider.GetAllVehicles();
        LoadDataInDoctorGridView(_VehiclesList);
        if (_selectedRowIndex == VehiclesGridView.Rows.Count) {
          _selectedRowIndex = VehiclesGridView.Rows.Count - 1;
        }
        if (_selectedRowIndex >= 0) {
          VehiclesGridView.FirstDisplayedScrollingRowIndex = firstRowIndex;
          VehiclesGridView.Rows[_selectedRowIndex].Selected = true;
        }
      } catch { }
    }

    private void LoadDataInDoctorGridView(List<Vehicles> VehiclesList) {
      VehiclesGridView.DataSource = null;
      VehiclesGridView.Columns.Clear();
      VehiclesGridView.AutoGenerateColumns = false;
      VehiclesGridView.RowHeadersVisible = false;
      VehiclesGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
      VehiclesGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

      VehiclesGridView.DataSource = VehiclesList;

      if (VehiclesList.Count > 0) {
        if (VehiclesList[0].Message == NamesMy.NoDataNames.NoDataInVehicles) {
          DataGridViewColumn messageColumn = new DataGridViewTextBoxColumn();
          messageColumn.DataPropertyName = "Message";
          messageColumn.Width = VehiclesGridView.Width - NamesMy.SizeOptins.MinusSizePanel;
          VehiclesGridView.Columns.Add(messageColumn);
        } else {
          DataGridViewColumn VehicleIdColumn = new DataGridViewTextBoxColumn();
          VehicleIdColumn.DataPropertyName = "VehicleId";
          VehiclesGridView.Columns.Add(VehicleIdColumn);
          VehiclesGridView.Columns[0].Visible = false;

          DataGridViewColumn numberColumn = new DataGridViewTextBoxColumn();
          numberColumn.HeaderText = "№ ";
          numberColumn.DataPropertyName = "Number";
          numberColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          numberColumn.Width = NamesMy.SizeOptins.NumberSize;
          VehiclesGridView.Columns.Add(numberColumn);

          DataGridViewColumn PlateNoColumn = new DataGridViewTextBoxColumn();
          PlateNoColumn.HeaderText = "Державний номер";
          PlateNoColumn.DataPropertyName = "FullName";
          PlateNoColumn.Width = 160;
          VehiclesGridView.Columns.Add(PlateNoColumn);

          DataGridViewColumn MakeModelColumn = new DataGridViewTextBoxColumn();
          MakeModelColumn.HeaderText = "Марка/модель";
          MakeModelColumn.DataPropertyName = "MakeModel";
          MakeModelColumn.Width = 140;
          VehiclesGridView.Columns.Add(MakeModelColumn);

          DataGridViewColumn ModelYearColumn = new DataGridViewTextBoxColumn();
          ModelYearColumn.HeaderText = "Рік";
          ModelYearColumn.DataPropertyName = "ModelYear";
          ModelYearColumn.Width = 60;
          ModelYearColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          VehiclesGridView.Columns.Add(ModelYearColumn);

          DataGridViewColumn OdometerKmColumn = new DataGridViewTextBoxColumn();
          OdometerKmColumn.HeaderText = "Пробіг";
          OdometerKmColumn.DataPropertyName = "OdometerKm";
          OdometerKmColumn.Width = 90;
          OdometerKmColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
          VehiclesGridView.Columns.Add(OdometerKmColumn);

          DataGridViewColumn FullNameColumn = new DataGridViewTextBoxColumn();
          FullNameColumn.HeaderText = "Відповідальний";
          FullNameColumn.DataPropertyName = "FullName";
          FullNameColumn.Width = 220;
          VehiclesGridView.Columns.Add(FullNameColumn);

        }
        for (int i = 0; i < VehiclesGridView.Columns.Count; i++) {
          VehiclesGridView.Columns[i].HeaderCell.Style.BackColor = Color.LightGray;
        }
      }
    }

    private void ClearAllControls() {
      TransmissionCBox.SelectedIndex = 0;
      AvailabilityCBox.SelectedIndex = 0;

      PlateNoTBox.Text = String.Empty;
      MakeModelTBox.Text = String.Empty;
      ModelYearTBox.Text = String.Empty;
      OdometerKmTBox.Text = String.Empty;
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
