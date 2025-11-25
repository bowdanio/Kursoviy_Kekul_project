using DrivingSchoolApp.AppCode;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrivingSchoolApp.Providers {
  internal class StudentsProvider {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];

    // --- Додавання нового запису до таблиці students ---
    public void InsertStudent(string FullName, DateTime? BirthDate, string Phone, string Email, string DocNo, int? GroupId) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "INSERT INTO students (full_name, birth_date, phone, email, doc_no, group_id) " +
                       "VALUES (@FullName, @BirthDate, @Phone, @Email, @DocNo, @GroupId)";
        MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@FullName", FullName);   // ПІБ слухача
        cmd.Parameters.AddWithValue("@BirthDate", BirthDate.HasValue ? (object)BirthDate.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Phone", Phone);         // Телефон
        cmd.Parameters.AddWithValue("@Email", Email);         // Електронна пошта
        cmd.Parameters.AddWithValue("@DocNo", DocNo);         // Номер документа
        cmd.Parameters.AddWithValue("@GroupId", GroupId.HasValue ? (object)GroupId.Value : DBNull.Value); // FK → groups

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }
    }

    // --- Отримання всіх записів із таблиці students ---
    public List<Students> GetAllStudents() {
      int i = 0;
      List<Students> StudentsList = new List<Students>();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM students";
      MySqlCommand command = new MySqlCommand(query, connection);

      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        Students selectedStudent = new Students();
        selectedStudent.Number = ++i;
        selectedStudent.StudentId = Convert.ToInt32(reader["student_id"]);
        selectedStudent.FullName = reader["full_name"].ToString();
        selectedStudent.BirthDate = Convert.ToDateTime(reader["birth_date"]);
        selectedStudent.Phone = reader["phone"].ToString();
        selectedStudent.Email = reader["email"].ToString();
        selectedStudent.DocNo = reader["doc_no"].ToString();
        selectedStudent.GroupId = Convert.ToInt32(reader["group_id"]);
        selectedStudent.CreatedAt = Convert.ToDateTime(reader["created_at"]);
        StudentsList.Add(selectedStudent);
      }

      reader.Close();
      connection.Close();

      // Якщо дані відсутні — створюється службовий об’єкт із повідомленням
      if (StudentsList.Count == 0) {
        Students noStudent = new Students();
        noStudent.StudentId = 0;
        noStudent.Message = NamesMy.NoDataNames.NoDataInStudents; // константа "Дані у таблиці студентів відсутні"
        StudentsList.Add(noStudent);
      }

      return StudentsList;
    }

    public Students SelectedStudentById(int StudentId) {
      Students selectedStudent = new Students();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM students WHERE student_id = " + StudentId.ToString();
      MySqlCommand command = new MySqlCommand(query, connection);
      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        selectedStudent.StudentId = Convert.ToInt32(reader["student_id"]);
        selectedStudent.FullName = reader["full_name"].ToString();
        selectedStudent.BirthDate = Convert.ToDateTime(reader["birth_date"]);
        selectedStudent.Phone = reader["phone"].ToString();
        selectedStudent.Email = reader["email"].ToString();
        selectedStudent.DocNo = reader["doc_no"].ToString();
        selectedStudent.GroupId = Convert.ToInt32(reader["group_id"]);
        selectedStudent.CreatedAt = Convert.ToDateTime(reader["created_at"]);
      }

      reader.Close();
      connection.Close();
      return selectedStudent;
    }

    public void UpdateStudent(string FullName, DateTime? BirthDate, string Phone, string Email, string DocNo, int? GroupId, int StudentId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "UPDATE students SET full_name = @FullName, birth_date = @BirthDate, phone = @Phone, " +
                     "email = @Email, doc_no = @DocNo, group_id = @GroupId WHERE student_id = @StudentId";
      MySqlCommand cmd = new MySqlCommand(query, connection);

      cmd.Parameters.AddWithValue("@FullName", FullName);
      cmd.Parameters.AddWithValue("@BirthDate", BirthDate.HasValue ? (object)BirthDate.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@Phone", Phone);
      cmd.Parameters.AddWithValue("@Email", Email);
      cmd.Parameters.AddWithValue("@DocNo", DocNo);
      cmd.Parameters.AddWithValue("@GroupId", GroupId.HasValue ? (object)GroupId.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@StudentId", StudentId);

      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }

    public void DeleteStudent(int StudentId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "DELETE FROM students WHERE student_id = @StudentId";
      MySqlCommand cmd = new MySqlCommand(query, connection);
      cmd.Parameters.AddWithValue("@StudentId", StudentId);
      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }

  }
}

public class Students {
  // --- Поля класу ---
  private int _Number;                 // Порядковий номер у звіті/таблиці (службове поле UI)
  private int _StudentId;              // Унікальний ідентифікатор студента (PK)
  private string _FullName;            // ПІБ слухача (full_name)
  private System.DateTime _BirthDate; // Дата народження (може бути відсутня)
  private string _Phone;               // Телефон
  private string _Email;               // Email (унікальний)
  private string _DocNo;               // Номер документа (паспорт/ID)
  private int _GroupId;               // Посилання на групу (FK → groups.group_id), необов’язкове
  private System.DateTime _CreatedAt;  // Дата/час створення запису (за замовчуванням у БД)
  private string _Message;             // Службове повідомлення (наприклад, "дані відсутні")

  // --- Конструктор за замовчуванням ---
  public Students() {
    _Number = 0;
    _StudentId = 0;
    _FullName = string.Empty;
    _BirthDate = DateTime.MinValue;
    _Phone = string.Empty;
    _Email = string.Empty;
    _DocNo = string.Empty;
    _GroupId = 0;
    _CreatedAt = System.DateTime.Now;   // У БД виставляється CURRENT_TIMESTAMP; тут — тимчасове локальне значення
    _Message = string.Empty;
  }

  // --- Властивості ---
  public int Number {
    get { return _Number; }
    set { _Number = value; }
  }

  public int StudentId {
    get { return _StudentId; }
    set { _StudentId = value; }
  }

  public string FullName {
    get { return _FullName; }
    set { _FullName = value; }
  }

  public System.DateTime BirthDate {
    get { return _BirthDate; }
    set { _BirthDate = value; }
  }

  public string Phone {
    get { return _Phone; }
    set { _Phone = value; }
  }

  public string Email {
    get { return _Email; }
    set { _Email = value; }
  }

  public string DocNo {
    get { return _DocNo; }
    set { _DocNo = value; }
  }

  public int GroupId {
    get { return _GroupId; }
    set { _GroupId = value; }
  }

  public System.DateTime CreatedAt {
    get { return _CreatedAt; }
    set { _CreatedAt = value; }
  }

  public string Message {
    get { return _Message; }
    set { _Message = value; }
  }
}
