using DrivingSchoolApp.AppCode;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingSchoolApp.Providers {
  internal class GroupsProvider {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];

    // --- Додавання нового запису до таблиці groups ---
    public void InsertGroup(string GroupName, string GroupsCode, string ScheduleNote) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "INSERT INTO `groups` (group_name, groups_code, schedule_note) " +
                       "VALUES (@GroupName, @GroupsCode, @ScheduleNote)";
        MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@GroupName", GroupName);        // Назва групи
        cmd.Parameters.AddWithValue("@GroupsCode", GroupsCode);      // Категорія (A–E)
        cmd.Parameters.AddWithValue("@ScheduleNote", ScheduleNote);  // Примітка до розкладу

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }
    }

    // --- Отримання всіх записів із таблиці groups ---
    public List<Groups> GetAllGroups() {
      int i = 0;
      List<Groups> GroupsList = new List<Groups>();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM `groups`";
      MySqlCommand command = new MySqlCommand(query, connection);
      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        Groups selectedGroup = new Groups();
        selectedGroup.Number = ++i;
        selectedGroup.GroupId = Convert.ToInt32(reader["group_id"]);
        selectedGroup.GroupName = reader["group_name"].ToString();
        selectedGroup.GroupsCode = reader["groups_code"].ToString();
        selectedGroup.ScheduleNote = reader["schedule_note"].ToString();
        GroupsList.Add(selectedGroup);
      }

      reader.Close();
      connection.Close();

      // Якщо дані відсутні — повідомлення для користувача
      if (GroupsList.Count == 0) {
        Groups noGroup = new Groups();
        noGroup.GroupId = 0;
        noGroup.Message = NamesMy.NoDataNames.NoDataInGroups; // Константа з текстом "Дані відсутні у таблиці груп"
        GroupsList.Add(noGroup);
      }
      return GroupsList;
    }

    public Groups SelectedGroupByGroupId(int GroupId) {
      Groups selectedGroup = new Groups();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM `groups` WHERE group_id = " + GroupId.ToString();
      MySqlCommand command = new MySqlCommand(query, connection);
      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        selectedGroup.GroupId = Convert.ToInt32(reader["group_id"]);
        selectedGroup.GroupName = reader["group_name"].ToString();
        selectedGroup.GroupsCode = reader["groups_code"].ToString();
        selectedGroup.ScheduleNote = reader["schedule_note"].ToString();
      }

      reader.Close();
      connection.Close();
      return selectedGroup;
    }

    public void UpdateGroup(string GroupName, string GroupsCode, string ScheduleNote, int GroupId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "UPDATE `groups` SET group_name = @GroupName, groups_code = @GroupsCode, " +
                     "schedule_note = @ScheduleNote WHERE group_id = @GroupId";
      MySqlCommand cmd = new MySqlCommand(query, connection);

      cmd.Parameters.AddWithValue("@GroupName", GroupName);       // Назва групи
      cmd.Parameters.AddWithValue("@GroupsCode", GroupsCode);     // Категорія (A–E)
      cmd.Parameters.AddWithValue("@ScheduleNote", ScheduleNote); // Опис або примітка
      cmd.Parameters.AddWithValue("@GroupId", GroupId);           // Ідентифікатор групи

      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }

    public bool DeleteGroup(int GroupId) {
      // 1) Перевірити, чи група використовується
      if (IsGroupUsed(GroupId)) {
        MessageBox.Show(
            "Неможливо видалити цю групу, оскільки вона використовується у таблицях 'Студенти' або 'Заняття'.",
            "Видалення заборонено",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
        return false;
      }

      // 2) Якщо група не використовується — видалити
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "DELETE FROM `groups` WHERE group_id = @GroupId";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@GroupId", GroupId);
        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }

      MessageBox.Show(
          "Групу успішно видалено.",
          "Видалення виконано",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information
      );

      return true;
    }


    public bool IsGroupUsed(int groupId) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = @"
            SELECT 
                (SELECT COUNT(*) FROM students WHERE group_id = @GroupId) +
                (SELECT COUNT(*) FROM lessons WHERE group_id = @GroupId)
            AS total_refs;";

        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@GroupId", groupId);

        connection.Open();
        long count = (long)cmd.ExecuteScalar();
        connection.Close();

        return count > 0; // якщо використовується хоча б в одній таблиці
      }
    }




  }
}

public class Groups {
  // --- Поля класу ---
  private int _Number;              // Порядковий номер у звіті або таблиці
  private int _GroupId;             // Унікальний ідентифікатор групи (PK)
  private string _GroupName;        // Назва групи, наприклад "B-2025-01 (вечірня)"
  private string _GroupsCode;       // Код категорії (A, B, C, D, E)
  private string _ScheduleNote;     // Опис або примітка до розкладу занять
  private string _Message;          // Повідомлення для виведення або логування

  // --- Конструктор за замовчуванням ---
  public Groups() {
    _Number = 0;
    _GroupId = 0;
    _GroupName = String.Empty;
    _GroupsCode = String.Empty;
    _ScheduleNote = String.Empty;
    _Message = String.Empty;
  }

  // --- Властивості (Properties) ---
  public int Number {
    set { _Number = value; }
    get { return _Number; }
  }

  public int GroupId {
    set { _GroupId = value; }
    get { return _GroupId; }
  }

  public string GroupName {
    set { _GroupName = value; }
    get { return _GroupName; }
  }

  public string GroupsCode {
    set { _GroupsCode = value; }
    get { return _GroupsCode; }
  }

  public string ScheduleNote {
    set { _ScheduleNote = value; }
    get { return _ScheduleNote; }
  }

  public string Message {
    set { _Message = value; }
    get { return _Message; }
  }
}
