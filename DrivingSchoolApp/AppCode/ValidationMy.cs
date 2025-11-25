using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DrivingSchoolApp.AppCode {
  class ValidationMy {
    public bool IsDataEntering(string dataEnter) {
      if (String.IsNullOrEmpty(dataEnter) || dataEnter == "") {
        return false;
      } else {
        return true;
      }
    }

    public bool IsDataSelected(int SelectedIndex) {
      if ((SelectedIndex == 0)) {
        return false;
      } else {
        return true;
      }
    }

    public bool IsDataInThisScope(double MinValue, double MaxValue, string DataText) {
      // 1) Перевірка: чи порожній рядок
      if (string.IsNullOrWhiteSpace(DataText)) {
        MessageBox.Show(
          "Поле не може бути порожнім. Будь ласка, введіть числове значення.",
          "Помилка введення",
          MessageBoxButtons.OK,
          MessageBoxIcon.Warning
        );
        return false;
      }

      // 2) Спроба перетворення введеного тексту на число
      double Data;
      if (!double.TryParse(DataText, out Data)) {
        MessageBox.Show(
          "У полі введено некоректне значення. Очікується числове значення.",
          "Помилка формату даних",
          MessageBoxButtons.OK,
          MessageBoxIcon.Error
        );
        return false;
      }

      // 3) Перевірка меж діапазону
      if (Data >= MinValue && Data <= MaxValue) {
        return true;
      } else {
        MessageBox.Show(
          $"Значення {Data} виходить за межі допустимого діапазону ({MinValue} – {MaxValue}).",
          "Помилка діапазону",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information
        );
        return false;
      }
    }

    public bool IsIntInScope(int MinValue, int MaxValue, string DataText) {
      // 1) Перевірка: чи порожній рядок
      if (string.IsNullOrWhiteSpace(DataText)) {
        MessageBox.Show(
            "Поле не може бути порожнім. Будь ласка, введіть ціле число.",
            "Помилка введення",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
        return false;
      }

      // 2) Спроба перетворення введеного тексту на ціле число
      int Data;
      if (!int.TryParse(DataText, out Data)) {
        MessageBox.Show(
            "У полі введено некоректне значення. Очікується ціле число.",
            "Помилка формату даних",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
        return false;
      }

      // 3) Перевірка меж діапазону
      if (Data >= MinValue && Data <= MaxValue) {
        return true;
      } else {
        MessageBox.Show(
            $"Значення {Data} виходить за межі допустимого діапазону ({MinValue} – {MaxValue}).",
            "Помилка діапазону",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        return false;
      }
    }


    public bool IsDataConvertToInt(string dataEnter) {
      if (String.IsNullOrEmpty(dataEnter)) {
        return false;
      }
      try {
        Convert.ToInt64(dataEnter);
        return true;
      } catch {
        return false;
      }
    }

    public bool IsValidEmail(string email) {
      if (string.IsNullOrEmpty(email))
        return false;

      try {
        // Перевірка електронної адреси за допомогою регулярного виразу
        var regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
        return regex.IsMatch(email);
      } catch (Exception) {
        return false;
      }
    }

    public bool IsDataConvertToDouble(string dataEnter) {
      if (String.IsNullOrEmpty(dataEnter)) {
        return false;
      }
      try {
        Convert.ToDouble(dataEnter);
        return true;
      } catch {
        return false;
      }
    }

    public bool IsDataDateTime(string dataEnter) {
      if (!String.IsNullOrEmpty(dataEnter)) {
        try {
          DateTime myDateTime = Convert.ToDateTime(dataEnter);
          return true;
        } catch { return false; }
      } else if (dataEnter == "") {
        return false;
      } else {
        return false;
      }
    }

    public bool IsPasswordMatch(string password, string rePassword) {
      if (String.Compare(password, rePassword) == 0) {
        return true;
      } else {
        return false;
      }
    }

    public bool IsDateOff(DateTime TermDate) {
      if (DateTime.Now > TermDate) {
        return false;
      } else {
        return true;
      }
    }

    public bool IsDataYear(string dataEnter) {
      if (!String.IsNullOrEmpty(dataEnter)) {
        try {
          int Year = Convert.ToInt32(dataEnter);
          if ((Year >= 1980) && (Year <= DateTime.Now.Year)) {
            return true;
          } else {
            return false;
          }
        } catch { return false; }
      } else if (dataEnter == "") {
        return true;
      } else {
        return false;
      }
    }

    public bool IsDataHour(string dataEnter) {
      if (!String.IsNullOrEmpty(dataEnter) && IsDataConvertToInt(dataEnter)) {
        if (Convert.ToInt16(dataEnter) > 0 && Convert.ToInt16(dataEnter) < 24) {
          return true;
        } else {
          return false;
        }
      } else { return false; }
    }

    public bool IsDataMinuts(string dataEnter) {
      if (!String.IsNullOrEmpty(dataEnter) && IsDataConvertToInt(dataEnter)) {
        if (Convert.ToInt16(dataEnter) > 0 && Convert.ToInt16(dataEnter) < 60) {
          return true;
        } else {
          return false;
        }
      } else { return false; }
    }


    public bool IsValidTimeFormat(string time) {
      TimeSpan dummyOutput;
      return TimeSpan.TryParse(time, out dummyOutput);
    }
  }
}
