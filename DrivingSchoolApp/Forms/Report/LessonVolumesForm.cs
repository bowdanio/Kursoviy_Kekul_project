using DrivingSchoolApp.AppCode;
using DrivingSchoolApp.Providers;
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
  public partial class LessonVolumesForm : Form {
    private GroupsProvider _GroupsProvider = new GroupsProvider();
    private List<Groups> _GroupList = new List<Groups>();
    ReportBLL _RaportBLL = new ReportBLL();

    public LessonVolumesForm() {
      InitializeComponent();
      LoadAllDate();
    }

    private void FormBtn_Click(object sender, EventArgs e) {
      DateTime start = new DateTime(StartDTP.Value.Year, StartDTP.Value.Month, StartDTP.Value.Day, 0, 0, 0);
      DateTime end = new DateTime(EndDTP.Value.Year, EndDTP.Value.Month, EndDTP.Value.Day, 23, 59, 59);

      if (GroupCBox.SelectedValue == null) {
        ReportTBox.Text = "Не обрано групу. Будь ласка, виберіть групу зі списку.";
        return;
      }

      int groupId;
      if (!int.TryParse(GroupCBox.SelectedValue.ToString(), out groupId)) {
        ReportTBox.Text = "Некоректний ідентифікатор групи.";
        return;
      }
      var panel = _RaportBLL.GetGroupPanelForPeriod(groupId, start, end);
      PrintGroupPanelReport(panel, start, end);
    }

    private void LoadAllDate() {
      _GroupList = _GroupsProvider.GetAllGroups();
      GroupCBox.DataSource = _GroupList;
      GroupCBox.ValueMember = "GroupId";
      GroupCBox.DisplayMember = "GroupName";
    }


    private void PrintGroupPanelReport(GroupPeriodPanelDto panel, DateTime start, DateTime end) {
      ReportTBox.Clear();

      if (panel == null) {
        ReportTBox.Text = "За вказаними параметрами дані не знайдені.";
        return;
      }

      string periodStr = start.ToString("dd.MM.yyyy HH:mm") + " — " + end.ToString("dd.MM.yyyy HH:mm");

      ReportTBox.AppendText("ЗВІТ ПО ГРУПІ ЗА ПЕРІОД\r\n");
      ReportTBox.AppendText("Період: " + periodStr + "\r\n");
      ReportTBox.AppendText("Група: " + panel.group_name + " (ID: " + panel.group_id + ")\r\n");
      ReportTBox.AppendText("--------------------------------------------------------------------------------\r\n");

      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "К-сть занять (усього)", panel.total_lessons));
      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Тривалість (хв) сумарно", panel.total_minutes));
      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Теорія (занять)", panel.cnt_theory));
      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Практика (занять)", panel.cnt_practice));
      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Підг. до іспиту (занять)", panel.cnt_exam_prep));
      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Унікальних інструкторів", panel.distinct_instructors));
      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Унікальних авто", panel.distinct_vehicles));

      if (panel.first_lesson_dt.HasValue)
        ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Перше заняття", panel.first_lesson_dt.Value.ToString("yyyy-MM-dd HH:mm")));
      else
        ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Перше заняття", "-"));

      if (panel.last_lesson_dt.HasValue)
        ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Останнє заняття", panel.last_lesson_dt.Value.ToString("yyyy-MM-dd HH:mm")));
      else
        ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Останнє заняття", "-"));

      ReportTBox.AppendText(String.Format("{0,-32}: {1,10}\r\n", "Слухачів у групі", panel.students_in_group));
      ReportTBox.AppendText("--------------------------------------------------------------------------------\r\n");

      if (panel.total_minutes > 0) {
        double hours = panel.total_minutes / 60.0;
        ReportTBox.AppendText(String.Format("{0,-32}: {1,10:0.00}\r\n", "Сумарно годин", hours));
      } else {
        ReportTBox.AppendText("За вибраний період занять не зафіксовано.\r\n");
      }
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

