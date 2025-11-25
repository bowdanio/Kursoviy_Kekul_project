using DrivingSchoolApp.AppCode;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingSchoolApp.Providers {
  internal class InstructorsProvider {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];

    // --- Додавання нового запису до таблиці instructors ---
    public void InsertInstructor(string FullName, string Phone, string Email, 
      string LicenseNo, string Categories, DateTime? HireDate, string StatusCode) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "INSERT INTO instructors (full_name, phone, email, license_no," +
          " categories, hire_date, status_code) " +
                       "VALUES (@FullName, @Phone, @Email, @LicenseNo," +
                       " @Categories, @HireDate, @StatusCode)";
        MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@FullName", FullName);          // ПІБ інструктора
        cmd.Parameters.AddWithValue("@Phone", Phone);                // Телефон
        cmd.Parameters.AddWithValue("@Email", Email);                // Email
        cmd.Parameters.AddWithValue("@LicenseNo", LicenseNo);        // Номер посвідчення
        cmd.Parameters.AddWithValue("@Categories", Categories);      // Категорії (CSV)
        cmd.Parameters.AddWithValue("@HireDate", HireDate.HasValue ?
          (object)HireDate.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@StatusCode", StatusCode);      // Статус ("active", "on_leave", "inactive")
        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }
    }

    // --- Отримання всіх записів із таблиці instructors ---
    public List<Instructors> GetAllInstructors() {
      int i = 0;
      List<Instructors> InstructorsList = new List<Instructors>();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM instructors";
      MySqlCommand command = new MySqlCommand(query, connection);

      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        Instructors selectedInstructor = new Instructors();
        selectedInstructor.Number = ++i;
        selectedInstructor.InstructorId = Convert.ToInt32(reader["instructor_id"]);
        selectedInstructor.FullName = reader["full_name"].ToString();
        selectedInstructor.Phone = reader["phone"].ToString();
        selectedInstructor.Email = reader["email"].ToString();
        selectedInstructor.LicenseNo = reader["license_no"].ToString();
        selectedInstructor.Categories = reader["categories"].ToString();
        selectedInstructor.HireDate = Convert.ToDateTime(reader["hire_date"]);
        selectedInstructor.StatusCode = reader["status_code"].ToString();

        InstructorsList.Add(selectedInstructor);
      }

      reader.Close();
      connection.Close();

      // Якщо даних немає — повідомлення про відсутність
      if (InstructorsList.Count == 0) {
        Instructors noInstructor = new Instructors();
        noInstructor.InstructorId = 0;
        noInstructor.Message = NamesMy.NoDataNames.NoDataInInstructors;  // "Дані у таблиці інструкторів відсутні"
        InstructorsList.Add(noInstructor);
      }

      return InstructorsList;
    }


    public Instructors SelectedInstructorById(int InstructorId) {
      Instructors selectedInstructor = new Instructors();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM instructors WHERE instructor_id = " + InstructorId.ToString();
      MySqlCommand command = new MySqlCommand(query, connection);
      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        selectedInstructor.InstructorId = Convert.ToInt32(reader["instructor_id"]);
        selectedInstructor.FullName = reader["full_name"].ToString();
        selectedInstructor.Phone = reader["phone"].ToString();
        selectedInstructor.Email = reader["email"].ToString();
        selectedInstructor.LicenseNo = reader["license_no"].ToString();
        selectedInstructor.Categories = reader["categories"].ToString();
        selectedInstructor.HireDate = Convert.ToDateTime(reader["hire_date"]);
        selectedInstructor.StatusCode = reader["status_code"].ToString();
      }

      reader.Close();
      connection.Close();
      return selectedInstructor;
    }

    public void UpdateInstructor(string FullName, string Phone, string Email, string LicenseNo, string Categories, DateTime? HireDate, string StatusCode, int InstructorId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "UPDATE instructors SET full_name = @FullName, phone = @Phone, email = @Email, " +
                     "license_no = @LicenseNo, categories = @Categories, hire_date = @HireDate, status_code = @StatusCode " +
                     "WHERE instructor_id = @InstructorId";
      MySqlCommand cmd = new MySqlCommand(query, connection);

      cmd.Parameters.AddWithValue("@FullName", FullName);
      cmd.Parameters.AddWithValue("@Phone", Phone);
      cmd.Parameters.AddWithValue("@Email", Email);
      cmd.Parameters.AddWithValue("@LicenseNo", LicenseNo);
      cmd.Parameters.AddWithValue("@Categories", Categories);
      cmd.Parameters.AddWithValue("@HireDate", HireDate.HasValue ? (object)HireDate.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@StatusCode", StatusCode);
      cmd.Parameters.AddWithValue("@InstructorId", InstructorId);

      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }

    public bool DeleteInstructor(int InstructorId) {
      // 1) Перевірити, чи інструктор використовується
      if (IsInstructorUsed(InstructorId)) {
        MessageBox.Show(
            "Неможливо видалити цього інструктора, оскільки він призначений для занять або транспортних засобів.",
            "Видалення заборонено",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
        return false;
      }

      // 2) Якщо не використовується — дозволити видалення
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "DELETE FROM instructors WHERE instructor_id = @InstructorId";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@InstructorId", InstructorId);

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }

      MessageBox.Show(
          "Інструктора успішно видалено.",
          "Видалення виконано",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information
      );

      return true;
    }



    public bool IsInstructorUsed(int instructorId) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = @"
            SELECT 
                (SELECT COUNT(*) FROM vehicles WHERE responsible_instructor_id = @InstructorId) +
                (SELECT COUNT(*) FROM lessons WHERE instructor_id = @InstructorId)
            AS total_refs;";

        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@InstructorId", instructorId);

        connection.Open();
        long count = (long)cmd.ExecuteScalar();
        connection.Close();

        return count > 0; // якщо інструктор використовується у принаймні одній таблиці
      }
    }


  }
}

public class Instructors {
  // --- Поля класу ---
  private int _Number;               // Порядковий номер запису у таблиці (службове поле для відображення)
  private int _InstructorId;         // Унікальний ідентифікатор інструктора (PK)
  private string _FullName;          // ПІБ інструктора
  private string _Phone;             // Номер телефону
  private string _Email;             // Електронна пошта (унікальна)
  private string _LicenseNo;         // Номер посвідчення або сертифіката
  private string _Categories;        // Категорії, які має інструктор (CSV-рядок: "A,B,C,D,E")
  private System.DateTime _HireDate;// Дата прийняття на роботу
  private string _StatusCode;        // Статус працівника ("active", "on_leave", "inactive")
  private string _Message;           // Службове повідомлення ("Дані відсутні" тощо)

  // --- Конструктор за замовчуванням ---
  public Instructors() {
    _Number = 0;
    _InstructorId = 0;
    _FullName = string.Empty;
    _Phone = string.Empty;
    _Email = string.Empty;
    _LicenseNo = string.Empty;
    _Categories = string.Empty;
    _HireDate = DateTime.MinValue;
    _StatusCode = "active";  // Значення за замовчуванням як у БД
    _Message = string.Empty;
  }

  // --- Властивості (Properties) ---
  public int Number {
    get { return _Number; }
    set { _Number = value; }
  }

  public int InstructorId {
    get { return _InstructorId; }
    set { _InstructorId = value; }
  }

  public string FullName {
    get { return _FullName; }
    set { _FullName = value; }
  }

  public string Phone {
    get { return _Phone; }
    set { _Phone = value; }
  }

  public string Email {
    get { return _Email; }
    set { _Email = value; }
  }

  public string LicenseNo {
    get { return _LicenseNo; }
    set { _LicenseNo = value; }
  }

  public string Categories {
    get { return _Categories; }
    set { _Categories = value; }
  }

  public System.DateTime HireDate {
    get { return _HireDate; }
    set { _HireDate = value; }
  }

  public string StatusCode {
    get { return _StatusCode; }
    set { _StatusCode = value; }
  }

  public string Message {
    get { return _Message; }
    set { _Message = value; }
  }
}
