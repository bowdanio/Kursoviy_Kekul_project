using DrivingSchoolApp.AppCode;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrivingSchoolApp.Providers {
  internal class LessonsProvider {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];

    // --- Додавання нового запису у таблицю lessons ---
    public void InsertLessons(int? GroupId, int InstructorId, int? VehicleId, DateTime LessonDt, int DurationMin, string LessonType, string Location, string Notes) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "INSERT INTO lessons (group_id, instructor_id, vehicle_id, lesson_dt, duration_min, lesson_type, location, notes) " +
                       "VALUES (@GroupId, @InstructorId, @VehicleId, @LessonDt, @DurationMin, @LessonType, @Location, @Notes)";
        MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@GroupId", GroupId.HasValue ? (object)GroupId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@InstructorId", InstructorId);
        cmd.Parameters.AddWithValue("@VehicleId", VehicleId.HasValue ? (object)VehicleId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@LessonDt", LessonDt);
        cmd.Parameters.AddWithValue("@DurationMin", DurationMin);
        cmd.Parameters.AddWithValue("@LessonType", LessonType);
        cmd.Parameters.AddWithValue("@Location", Location);
        cmd.Parameters.AddWithValue("@Notes", Notes);

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }
    }

    // --- Отримання всіх записів з таблиці lessons ---
    public List<Lessons> GetAllLessons() {
      int i = 0;
      List<Lessons> LessonsList = new List<Lessons>();
      MySqlConnection connection = new MySqlConnection(_ConnString);

      string query = @"
        SELECT 
            l.*, 
            i.full_name AS instructor_name,
            g.group_name AS group_name,
            v.plate_no AS plate_no
        FROM lessons l
        LEFT JOIN instructors i ON l.instructor_id = i.instructor_id
        LEFT JOIN `groups` g ON l.group_id = g.group_id
        LEFT JOIN vehicles v ON l.vehicle_id = v.vehicle_id
        ORDER BY l.lesson_dt DESC;";

      MySqlCommand command = new MySqlCommand(query, connection);

      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        Lessons selectedLesson = new Lessons();
        selectedLesson.Number = ++i;
        selectedLesson.LessonId = Convert.ToInt32(reader["lesson_id"]);
        selectedLesson.GroupId = reader["group_id"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["group_id"]);
        selectedLesson.InstructorId = Convert.ToInt32(reader["instructor_id"]);
        selectedLesson.VehicleId = reader["vehicle_id"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["vehicle_id"]);
        selectedLesson.LessonDt = Convert.ToDateTime(reader["lesson_dt"]);
        selectedLesson.DurationMin = Convert.ToInt16(reader["duration_min"]);
        selectedLesson.LessonType = reader["lesson_type"].ToString();
        selectedLesson.Location = reader["location"].ToString();
        selectedLesson.Notes = reader["notes"].ToString();

        // --- Поля з JOIN ---
        selectedLesson.InstructorName = reader["instructor_name"].ToString();  // з таблиці instructors
        selectedLesson.GroupName = reader["group_name"].ToString();            // з таблиці groups
        selectedLesson.PlateNo = reader["plate_no"].ToString();                // з таблиці vehicles

        LessonsList.Add(selectedLesson);
      }

      reader.Close();
      connection.Close();

      // Якщо таблиця порожня — службове повідомлення
      if (LessonsList.Count == 0) {
        Lessons noLesson = new Lessons();
        noLesson.LessonId = 0;
        noLesson.Message = NamesMy.NoDataNames.NoDataInLessons;
        LessonsList.Add(noLesson);
      }

      return LessonsList;
    }


    public Lessons SelectedLessonById(int LessonId) {
      Lessons selectedLesson = new Lessons();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM lessons WHERE lesson_id = " + LessonId.ToString();
      MySqlCommand command = new MySqlCommand(query, connection);
      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        selectedLesson.LessonId = Convert.ToInt32(reader["lesson_id"]);
        selectedLesson.GroupId = reader["group_id"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["group_id"]);
        selectedLesson.InstructorId = Convert.ToInt32(reader["instructor_id"]);
        selectedLesson.VehicleId = reader["vehicle_id"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["vehicle_id"]);
        selectedLesson.LessonDt = Convert.ToDateTime(reader["lesson_dt"]);
        selectedLesson.DurationMin = Convert.ToInt16(reader["duration_min"]);
        selectedLesson.LessonType = reader["lesson_type"].ToString();
        selectedLesson.Location = reader["location"].ToString();
        selectedLesson.Notes = reader["notes"].ToString();
      }

      reader.Close();
      connection.Close();
      return selectedLesson;
    }

    public void UpdateLesson(int? GroupId, int InstructorId, int? VehicleId, DateTime LessonDt, int DurationMin, string LessonType, string Location, string Notes, int LessonId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "UPDATE lessons SET group_id = @GroupId, instructor_id = @InstructorId, vehicle_id = @VehicleId, " +
                     "lesson_dt = @LessonDt, duration_min = @DurationMin, lesson_type = @LessonType, location = @Location, notes = @Notes " +
                     "WHERE lesson_id = @LessonId";
      MySqlCommand cmd = new MySqlCommand(query, connection);

      cmd.Parameters.AddWithValue("@GroupId", GroupId.HasValue ? (object)GroupId.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@InstructorId", InstructorId);
      cmd.Parameters.AddWithValue("@VehicleId", VehicleId.HasValue ? (object)VehicleId.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@LessonDt", LessonDt);
      cmd.Parameters.AddWithValue("@DurationMin", DurationMin);
      cmd.Parameters.AddWithValue("@LessonType", LessonType);
      cmd.Parameters.AddWithValue("@Location", Location);
      cmd.Parameters.AddWithValue("@Notes", Notes);
      cmd.Parameters.AddWithValue("@LessonId", LessonId);

      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }

    public void DeleteLesson(int LessonId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "DELETE FROM lessons WHERE lesson_id = @LessonId";
      MySqlCommand cmd = new MySqlCommand(query, connection);
      cmd.Parameters.AddWithValue("@LessonId", LessonId);
      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }


  }
}

public class Lessons {
  // --- Поля класу ---
  private int _Number;               // Порядковий номер у таблиці/звіті (службове поле UI)
  private int _LessonId;             // Унікальний ідентифікатор заняття (PK)
  private int? _GroupId;             // Посилання на групу (FK → groups.group_id), може бути NULL для індивідуальних/вільних слотів
  private int _InstructorId;         // Посилання на інструктора (FK → instructors.instructor_id), обов'язкове
  private int? _VehicleId;           // Посилання на ТЗ (FK → vehicles.vehicle_id), NULL для теорії
  private System.DateTime _LessonDt; // Дата та час початку заняття
  private int _DurationMin;        // Тривалість у хвилинах (контроль 30–240 на рівні застосунку)
  private string _LessonType;        // Тип заняття: "theory" | "practice" | "exam_prep"
  private string _Location;          // Локація: "Клас №1","Клас №2","Автодром","Місто" тощо
  private string _Notes;             // Додаткові примітки
  private string _Message;           // Службове повідомлення (наприклад, коли даних немає)
  private string _InstructorName; // ПІБ інструктора (з таблиці instructors)
  private string _GroupName;      // Назва групи (з таблиці groups)
  private string _PlateNo;        // Номер автомобіля (з таблиці vehicles)

  // --- Конструктор за замовчуванням ---
  public Lessons() {
    _Number = 0;
    _LessonId = 0;
    _GroupId = null;
    _InstructorId = 0;
    _VehicleId = null;
    _LessonDt = System.DateTime.Now;
    _DurationMin = 60;
    _LessonType = string.Empty;
    _Location = string.Empty;
    _Notes = string.Empty;
    _Message = string.Empty;
  }

  // --- Властивості ---
  public int Number {
    get { return _Number; }
    set { _Number = value; }
  }

  public int LessonId {
    get { return _LessonId; }
    set { _LessonId = value; }
  }

  public int? GroupId {
    get { return _GroupId; }
    set { _GroupId = value; }
  }

  public int InstructorId {
    get { return _InstructorId; }
    set { _InstructorId = value; }
  }

  public int? VehicleId {
    get { return _VehicleId; }
    set { _VehicleId = value; }
  }

  public System.DateTime LessonDt {
    get { return _LessonDt; }
    set { _LessonDt = value; }
  }

  public int DurationMin {
    get { return _DurationMin; }
    set { _DurationMin = value; }
  }

  public string LessonType {
    get { return _LessonType; }
    set { _LessonType = value; }
  }

  public string Location {
    get { return _Location; }
    set { _Location = value; }
  }

  public string Notes {
    get { return _Notes; }
    set { _Notes = value; }
  }

  public string Message {
    get { return _Message; }
    set { _Message = value; }
  }

  public string InstructorName {
    get { return _InstructorName; }
    set { _InstructorName = value; }
  }

  public string GroupName {
    get { return _GroupName; }
    set { _GroupName = value; }
  }

  public string PlateNo {
    get { return _PlateNo; }
    set { _PlateNo = value; }
  }
}
