using DrivingSchoolApp.Forms.Dictionary;
using DrivingSchoolApp.Forms.FormLess;
using DrivingSchoolApp.Forms.Report;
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

namespace DrivingSchoolApp {
  public partial class DrivingMDI : Form {
    GenereteData _GenereteData = new GenereteData();
    public DrivingMDI() {
      InitializeComponent();
      //_GenereteData.SeedDrivingCategories();
      //_GenereteData.SeedInstructors();
      //_GenereteData.SeedStudents();
      //_GenereteData.SeedVehicles();
      //_GenereteData.SeedLessonsForCurrentMonth();
    }

    public void CloseAllForms() {
      Form[] childArray = this.MdiChildren;
      foreach (Form childForm in childArray) {
        childForm.Close();
      }
    }


    private void розкладЗанятьToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      LessonsForm lessonsForm = new LessonsForm();
      lessonsForm.MdiParent = this;
      lessonsForm.WindowState = FormWindowState.Maximized;
      lessonsForm.Show();
    }

    private void вихідToolStripMenuItem_Click(object sender, EventArgs e) {
      this.Close();
    }

    private void групиToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      GroupsForm groupsForm = new GroupsForm();
      groupsForm.MdiParent = this;
      groupsForm.WindowState = FormWindowState.Maximized;
      groupsForm.Show();
    }

    private void інструкториToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      InstructorsForm instructorsForm = new InstructorsForm();
      instructorsForm.MdiParent = this;
      instructorsForm.WindowState = FormWindowState.Maximized;
      instructorsForm.Show();
    }

    private void транспортніЗасобиToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      VehiclesForm vehiclesForm = new VehiclesForm();
      vehiclesForm.MdiParent = this;
      vehiclesForm.WindowState = FormWindowState.Maximized;
      vehiclesForm.Show();
    }

    private void студентиToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      StudentsForm studentsForm = new StudentsForm();
      studentsForm.MdiParent = this;
      studentsForm.WindowState = FormWindowState.Maximized;
      studentsForm.Show();
    }

    private void аналізОбсягівЗанятьТаРесурсівToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      LessonVolumesForm lessonVolumesForm = new LessonVolumesForm();
      lessonVolumesForm.MdiParent = this;
      lessonVolumesForm.WindowState = FormWindowState.Maximized;
      lessonVolumesForm.Show();
    }

    private void завантаженістьІнструкторівІКоефіцієнтВикористанняЧасуToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      DrivingSchoolReportForm drivingSchoolReportForm = new DrivingSchoolReportForm();
      drivingSchoolReportForm.MdiParent = this;
      drivingSchoolReportForm.WindowState = FormWindowState.Maximized;
      drivingSchoolReportForm.Show();
    }

    private void аналітикаВикористанняАвтопаркуToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      FleetUsageAnalyticsForm fleetUsageAnalyticsForm = new FleetUsageAnalyticsForm();
      fleetUsageAnalyticsForm.MdiParent = this;
      fleetUsageAnalyticsForm.WindowState = FormWindowState.Maximized;
      fleetUsageAnalyticsForm.Show();
    }

    private void переглядРозкладуToolStripMenuItem_Click(object sender, EventArgs e) {
      CloseAllForms();
      ViewScheduleForm viewScheduleForm = new ViewScheduleForm();
      viewScheduleForm.MdiParent = this;
      viewScheduleForm.WindowState = FormWindowState.Maximized;
      viewScheduleForm.Show();
    }
  }
}
