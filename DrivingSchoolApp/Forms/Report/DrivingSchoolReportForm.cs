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
using System.Xml.Linq;

namespace DrivingSchoolApp.Forms.Report {
  public partial class DrivingSchoolReportForm : Form {
    private readonly ReportBLL _RaportBLL = new ReportBLL();
    public DrivingSchoolReportForm() {
      InitializeComponent();
    }

    // Кнопка формування звіту по інструкторах за період
    private void InstructorsLoadBtn_Click(object sender, EventArgs e) {
      // Межі періоду: включно з кінцевим днем
      DateTime start = new DateTime(StartDTP.Value.Year, StartDTP.Value.Month, StartDTP.Value.Day, 0, 0, 0);
      DateTime end = new DateTime(EndDTP.Value.Year, EndDTP.Value.Month, EndDTP.Value.Day, 23, 59, 59);

      if (start > end) {
        ReportTBox.Text = "Початкова дата не може бути пізнішою за кінцеву.";
        return;
      }

      // SQL має умову l.lesson_dt < @p_to, тож робимо верхню межу напіввідкритою
      DateTime endExclusive = end.AddSeconds(1);

      var list = _RaportBLL.GetInstructorsUtilization(start, endExclusive);
      PrintInstructorsUtilization(list, start, end);
    }

    private void PrintInstructorsUtilization(List<InstructorUtilizationDto> list, DateTime start, DateTime end) {
      ReportTBox.Clear();

      string periodStr = start.ToString("dd.MM.yyyy HH:mm") + " — " + end.ToString("dd.MM.yyyy HH:mm");
      if (list == null || list.Count == 0) {
        ReportTBox.Text = "ЗВІТ ПО ІНСТРУКТОРАХ ЗА ПЕРІОД\r\n";
        ReportTBox.AppendText("Період: " + periodStr + "\r\n");
        ReportTBox.AppendText("За вибраний період даних не знайдено.");
        return;
      }

      ReportTBox.AppendText("ЗВІТ ПО ІНСТРУКТОРАХ ЗА ПЕРІОД\r\n");
      ReportTBox.AppendText("Період: " + periodStr + "\r\n");
      ReportTBox.AppendText("-----------------------------------------------------------------------------------------------\r\n");
      ReportTBox.AppendText(String.Format(
        "{0,3}|{1,-36}|{2,10}|{3,12}|{4,12}|{5,16}|\r\n",
        "№", "Інструктор", "Занять", "Хвилин", "Днів", "Коеф. вик./день"));
      ReportTBox.AppendText("-----------------------------------------------------------------------------------------------\r\n");

      int num = 0;
      int sumLessons = 0, sumMinutes = 0, sumDays = 0;

      foreach (var r in list) {
        string row = String.Format(
          "{0,3}|{1,-36}|{2,10}|{3,12}|{4,12}|{5,16:0.000}|\r\n",
          ++num,
          TruncateForTable(r.full_name, 36),
          r.lessons_cnt,
          r.total_minutes,
          r.teaching_days,
          r.utilization_per_teaching_day
        );
        ReportTBox.AppendText(row);

        sumLessons += r.lessons_cnt;
        sumMinutes += r.total_minutes;
        sumDays += r.teaching_days;
      }

      ReportTBox.AppendText("-----------------------------------------------------------------------------------------------\r\n");
      // Підсумок (середній коеф. за «викладацький день» обчислюємо як середнє по інструкторах)
      double avgUtil = 0.0;
      if (list.Count > 0) {
        double acc = 0.0;
        foreach (var r in list) acc += r.utilization_per_teaching_day;
        avgUtil = acc / list.Count;
      }
      ReportTBox.AppendText(String.Format(
        "{0,3}|{1,-36}|{2,10}|{3,12}|{4,12}|{5,16:0.000}|\r\n",
        "", "РАЗОМ/СЕРЕДНЄ", sumLessons, sumMinutes, sumDays, avgUtil));
    }

    // Допоміжна обрізка ПІБ для табличного виводу
    private string TruncateForTable(string s, int maxLen) {
      if (string.IsNullOrEmpty(s)) return "";
      return s.Length <= maxLen ? s : s.Substring(0, maxLen - 1) + "…";
    }

    private void ExpBtn_Click(object sender, EventArgs e) {
      if (ReportTBox.Text != "") {
        SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
        saveFileDialog.FilterIndex = 2;
        saveFileDialog.RestoreDirectory = true;

        if (saveFileDialog.ShowDialog() == DialogResult.OK) {
          PdfDocument document = new PdfDocument();
          document.Info.Title = "Generated PDF";

          PdfPage page = document.AddPage();
          XGraphics gfx = XGraphics.FromPdfPage(page);
          var font = new XFont("Courier New", 8, XFontStyle.Regular);


          XTextFormatter tf = new XTextFormatter(gfx);
          XRect rect = new XRect(0, 0, page.Width, page.Height);
          gfx.DrawRectangle(XBrushes.White, rect);

          tf.DrawString(ReportTBox.Text, font, XBrushes.Black, rect, XStringFormats.TopLeft);

          document.Save(saveFileDialog.FileName);
          document.Close();
          MessageBox.Show("PDF звіт успішно створений.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
      } else {
        MessageBox.Show("Спочатку створіть звіт", "Увага!");
      }
    }
  }

}



