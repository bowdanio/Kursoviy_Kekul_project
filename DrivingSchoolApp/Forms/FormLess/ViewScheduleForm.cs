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

namespace DrivingSchoolApp.Forms.FormLess {
  public partial class ViewScheduleForm : Form {
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupList = new List<Groups>();
    ReportBLL _RaportBLL = new ReportBLL();


    public ViewScheduleForm() {
      InitializeComponent();
      LoadAllDate();
      InitScheduleGrid(); // разове налаштування колонок
    }

    private void ScheduleFormBtn_Click(object sender, EventArgs e) {
      try {
        DateTime start = new DateTime(StartDTP.Value.Year, StartDTP.Value.Month, StartDTP.Value.Day, 0, 0, 0);
        DateTime end = new DateTime(EndDTP.Value.Year, EndDTP.Value.Month, EndDTP.Value.Day, 23, 59, 59);

        if (start > end) {
          MessageBox.Show("Початкова дата не може бути пізнішою за кінцеву.", "Невірний період",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
          return;
        }

        if (GroupCBox.SelectedValue == null) {
          MessageBox.Show("Будь ласка, оберіть групу зі списку.", "Не обрано групу",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
          return;
        }

        int groupId;
        if (!int.TryParse(GroupCBox.SelectedValue.ToString(), out groupId)) {
          MessageBox.Show("Некоректний ідентифікатор групи.", "Помилка",
                          MessageBoxButtons.OK, MessageBoxIcon.Error);
          return;
        }

        // SQL використовує умову < @p_to, тому верхню межу робимо напіввідкритою
        DateTime toExclusive = end.AddSeconds(1);

        var rows = _RaportBLL.GetGroupSchedule(groupId, start, toExclusive);

        if (rows == null || rows.Count == 0) {
          ScheduleDataGridView.DataSource = null;
          MessageBox.Show("За вибраний період занять не знайдено.", "Порожній розклад",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
          return;
        }

        ScheduleDataGridView.AutoGenerateColumns = false;
        ScheduleDataGridView.DataSource = rows;
      } catch (Exception ex) {
        MessageBox.Show("Помилка формування розкладу: " + ex.Message, "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void LoadAllDate() {
      _GroupList = _GroupsProvider.GetAllGroups();
      GroupCBox.DataSource = _GroupList;
      GroupCBox.ValueMember = "GroupId";
      GroupCBox.DisplayMember = "GroupName";
    }

    // Разове створення зрозумілих колонок для грида
    private void InitScheduleGrid() {
      ScheduleDataGridView.AutoGenerateColumns = false;
      ScheduleDataGridView.Columns.Clear();

      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "LessonDt",
        HeaderText = "Дата та час",
        Width = 150,
        DefaultCellStyle = { Format = "yyyy-MM-dd HH:mm" }
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "DurationMin",
        HeaderText = "Тривалість, хв",
        Width = 110
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "LessonType",
        HeaderText = "Тип заняття",
        Width = 120
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "InstructorName",
        HeaderText = "Інструктор",
        Width = 220
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "VehiclePlate",
        HeaderText = "Авто (номер)",
        Width = 110
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "MakeModel",
        HeaderText = "Модель авто",
        Width = 180
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "Transmission",
        HeaderText = "КПП",
        Width = 80
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "Location",
        HeaderText = "Локація",
        Width = 180
      });
      ScheduleDataGridView.Columns.Add(new DataGridViewTextBoxColumn {
        DataPropertyName = "Notes",
        HeaderText = "Нотатки",
        Width = 220
      });

      ScheduleDataGridView.ReadOnly = true;
      ScheduleDataGridView.AllowUserToAddRows = false;
      ScheduleDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
      ScheduleDataGridView.MultiSelect = false;
      ScheduleDataGridView.RowHeadersVisible = false;
      ScheduleDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
    }

  }
}
