using DrivingSchoolApp.AppCode;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingSchoolApp.Forms.Report {
  public partial class FleetUsageAnalyticsForm : Form {
    private readonly ReportBLL _RaportBLL = new ReportBLL();
    public FleetUsageAnalyticsForm() {
      InitializeComponent();
    }
    // Кнопка формування звіту по автопарку
    private void VehiclesUsageBtn_Click(object sender, EventArgs e) {
      // Варіант А: фільтруємо за періодом (якщо є чекбокс UsePeriodChk)
      DateTime? from = null;
      DateTime? toExclusive = null;

      bool usePeriod = (UsePeriodChk != null && UsePeriodChk.Checked); // якщо нема чекбокса — можете виставити true/false за замовчуванням
      if (usePeriod) {
        DateTime start = new DateTime(StartDTP.Value.Year, StartDTP.Value.Month, StartDTP.Value.Day, 0, 0, 0);
        DateTime end = new DateTime(EndDTP.Value.Year, EndDTP.Value.Month, EndDTP.Value.Day, 23, 59, 59);
        if (start > end) {
          ReportTBox.Text = "Початкова дата не може бути пізнішою за кінцеву.";
          return;
        }
        from = start;
        toExclusive = end.AddSeconds(1); // SQL використовує < @p_to
      }

      var list = _RaportBLL.GetVehiclesUsage(from, toExclusive);
      PrintVehiclesUsage(list, from, toExclusive);
    }

    private void PrintVehiclesUsage(List<VehicleUsageDto> list, DateTime? from, DateTime? toExclusive) {
      ReportTBox.Clear();

      string periodStr = (from.HasValue && toExclusive.HasValue)
        ? (from.Value.ToString("dd.MM.yyyy HH:mm") + " — " + toExclusive.Value.AddSeconds(-1).ToString("dd.MM.yyyy HH:mm"))
        : "без фільтру за періодом";

      ReportTBox.AppendText("АНАЛІТИКА ВИКОРИСТАННЯ АВТОПАРКУ\r\n");
      ReportTBox.AppendText("Період: " + periodStr + "\r\n");
      ReportTBox.AppendText("--------------------------------------------------------------------------------------------------------------------------------------------------\r\n");
      ReportTBox.AppendText(String.Format(
        "{0,3}|{1,-10}|{2,-22}|{3,6}|{4,-12}|{5,-11}|{6,-30}|{7,10}|{8,12}|{9,20}|\r\n",
        "№", "Номер", "Модель", "Рік", "КПП", "Статус", "Відповідальний", "Занять", "Хвилин", "Останнє використання"));
      ReportTBox.AppendText("--------------------------------------------------------------------------------------------------------------------------------------------------\r\n");

      if (list == null || list.Count == 0) {
        ReportTBox.AppendText("За вибрані умови даних не знайдено.");
        return;
      }

      int num = 0;
      int sumLessons = 0, sumMinutes = 0;
      foreach (var v in list) {
        string lastUsed = v.last_used_dt.HasValue ? v.last_used_dt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
        string row = String.Format(
          "{0,3}|{1,-10}|{2,-22}|{3,6}|{4,-12}|{5,-11}|{6,-30}|{7,10}|{8,12}|{9,20}|\r\n",
          ++num,
          Trunc(v.plate_no, 10),
          Trunc(v.make_model, 22),
          v.model_year.HasValue ? v.model_year.Value.ToString() : "-",
          Trunc(v.transmission, 12),
          Trunc(v.availability, 11),
          Trunc(v.responsible_instructor ?? "-", 30),
          v.lessons_cnt,
          v.total_minutes,
          lastUsed
        );
        ReportTBox.AppendText(row);

        sumLessons += v.lessons_cnt;
        sumMinutes += v.total_minutes;
      }

      ReportTBox.AppendText("--------------------------------------------------------------------------------------------------------------------------------------------------\r\n");
      double hours = sumMinutes / 60.0;
      ReportTBox.AppendText(String.Format("{0,3}|{1,-10}|{2,-22}|{3,6}|{4,-12}|{5,-11}|{6,-30}|{7,10}|{8,12}|{9,20}|\r\n",
        "", "РАЗОМ", "", "", "", "", "", sumLessons, sumMinutes, String.Format("{0:0.00} год (сумарно)", hours)));

      // локальна допоміжна
      string Trunc(string s, int max) {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Length <= max ? s : s.Substring(0, max - 1) + "…";
      }
    }


  }
}
