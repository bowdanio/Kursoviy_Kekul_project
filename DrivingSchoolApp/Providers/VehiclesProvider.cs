using DrivingSchoolApp.AppCode;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrivingSchoolApp.Providers {
  internal class VehiclesProvider {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];

    // --- Додавання нового транспортного засобу ---
    public void InsertVehicle(string PlateNo, string MakeModel, int? ModelYear, string Transmission, int? ResponsibleInstructorId, string Availability, int? OdometerKm) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "INSERT INTO vehicles (plate_no, make_model, model_year, transmission, responsible_instructor_id, availability, odometer_km) " +
                       "VALUES (@PlateNo, @MakeModel, @ModelYear, @Transmission, @ResponsibleInstructorId, @Availability, @OdometerKm)";
        MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@PlateNo", PlateNo);                                   // Держ. номер
        cmd.Parameters.AddWithValue("@MakeModel", MakeModel);                               // Марка/модель
        cmd.Parameters.AddWithValue("@ModelYear", ModelYear.HasValue ? (object)ModelYear.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Transmission", Transmission);                         // Тип трансмісії
        cmd.Parameters.AddWithValue("@ResponsibleInstructorId", ResponsibleInstructorId.HasValue ? (object)ResponsibleInstructorId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Availability", Availability);                         // Статус доступності
        cmd.Parameters.AddWithValue("@OdometerKm", OdometerKm.HasValue ? (object)OdometerKm.Value : DBNull.Value); // Пробіг

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }
    }

    // --- Отримання всіх транспортних засобів ---
    public List<Vehicles> GetAllVehicles() {
      int i = 0;
      List<Vehicles> VehiclesList = new List<Vehicles>();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = @"
        SELECT v.*, i.full_name AS instructor_name
        FROM vehicles v
        LEFT JOIN instructors i ON v.responsible_instructor_id = i.instructor_id";

      MySqlCommand command = new MySqlCommand(query, connection);

      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        Vehicles selectedVehicle = new Vehicles();
        selectedVehicle.Number = ++i;
        selectedVehicle.VehicleId = Convert.ToInt32(reader["vehicle_id"]);
        selectedVehicle.PlateNo = reader["plate_no"].ToString();
        selectedVehicle.MakeModel = reader["make_model"].ToString();
        selectedVehicle.ModelYear = Convert.ToInt32(reader["model_year"]);
        selectedVehicle.Transmission = reader["transmission"].ToString();
        selectedVehicle.ResponsibleInstructorId =Convert.ToInt32(reader["responsible_instructor_id"]);
        selectedVehicle.Availability = reader["availability"].ToString();
        selectedVehicle.OdometerKm = Convert.ToInt32(reader["odometer_km"]);
        selectedVehicle.FullName = reader["instructor_name"].ToString();
        VehiclesList.Add(selectedVehicle);
      }

      reader.Close();
      connection.Close();

      // Якщо таблиця порожня — службове повідомлення
      if (VehiclesList.Count == 0) {
        Vehicles noVehicle = new Vehicles();
        noVehicle.VehicleId = 0;
        noVehicle.Message = NamesMy.NoDataNames.NoDataInVehicles; //: "Дані у таблиці транспортних засобів відсутні"
        VehiclesList.Add(noVehicle);
      }

      return VehiclesList;
    }

    public List<Vehicles> GetVehiclesForComboBox() {
      List<Vehicles> VehicleList = new List<Vehicles>();
      MySqlConnection connection = new MySqlConnection(_ConnString);

      string query = "SELECT vehicle_id, plate_no FROM vehicles ORDER BY plate_no ASC";
      MySqlCommand command = new MySqlCommand(query, connection);

      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      // --- 1) Перший елемент – варіант "Без транспортного засобу"
      Vehicles noVehicleOption = new Vehicles();
      noVehicleOption.VehicleId = 0;
      noVehicleOption.PlateNo = "— Без транспортного засобу —";
      VehicleList.Add(noVehicleOption);

      // --- 2) Додавання записів з БД
      while (reader.Read()) {
        Vehicles vehicle = new Vehicles();
        vehicle.VehicleId = Convert.ToInt32(reader["vehicle_id"]);
        vehicle.PlateNo = reader["plate_no"].ToString();
        VehicleList.Add(vehicle);
      }

      reader.Close();
      connection.Close();

      return VehicleList;
    }


    public Vehicles SelectedVehicleById(int VehicleId) {
      Vehicles selectedVehicle = new Vehicles();
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "SELECT * FROM vehicles WHERE vehicle_id = " + VehicleId.ToString();
      MySqlCommand command = new MySqlCommand(query, connection);
      connection.Open();
      MySqlDataReader reader = command.ExecuteReader();

      while (reader.Read()) {
        selectedVehicle.VehicleId = Convert.ToInt32(reader["vehicle_id"]);
        selectedVehicle.PlateNo = reader["plate_no"].ToString();
        selectedVehicle.MakeModel = reader["make_model"].ToString();
        selectedVehicle.ModelYear = Convert.ToInt32(reader["model_year"]);
        selectedVehicle.Transmission = reader["transmission"].ToString();
        selectedVehicle.ResponsibleInstructorId = Convert.ToInt32(reader["responsible_instructor_id"]);
        selectedVehicle.Availability = reader["availability"].ToString();
        selectedVehicle.OdometerKm = Convert.ToInt32(reader["odometer_km"]);
      }

      reader.Close();
      connection.Close();
      return selectedVehicle;
    }

    public void UpdateVehicle(string PlateNo, string MakeModel, int? ModelYear, string Transmission, int? ResponsibleInstructorId, string Availability, int? OdometerKm, int VehicleId) {
      MySqlConnection connection = new MySqlConnection(_ConnString);
      string query = "UPDATE vehicles SET plate_no = @PlateNo, make_model = @MakeModel, model_year = @ModelYear, " +
                     "transmission = @Transmission, responsible_instructor_id = @ResponsibleInstructorId, " +
                     "availability = @Availability, odometer_km = @OdometerKm WHERE vehicle_id = @VehicleId";
      MySqlCommand cmd = new MySqlCommand(query, connection);

      cmd.Parameters.AddWithValue("@PlateNo", PlateNo);
      cmd.Parameters.AddWithValue("@MakeModel", MakeModel);
      cmd.Parameters.AddWithValue("@ModelYear", ModelYear.HasValue ? (object)ModelYear.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@Transmission", Transmission);
      cmd.Parameters.AddWithValue("@ResponsibleInstructorId", ResponsibleInstructorId.HasValue ? (object)ResponsibleInstructorId.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@Availability", Availability);
      cmd.Parameters.AddWithValue("@OdometerKm", OdometerKm.HasValue ? (object)OdometerKm.Value : DBNull.Value);
      cmd.Parameters.AddWithValue("@VehicleId", VehicleId);

      connection.Open();
      cmd.ExecuteNonQuery();
      connection.Close();
    }

    public bool CheckPlateExists(string PlateNo) {
      bool exists = false;
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "SELECT COUNT(*) FROM vehicles WHERE plate_no = @PlateNo";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@PlateNo", PlateNo);
        connection.Open();
        long count = (long)cmd.ExecuteScalar();
        connection.Close();
        exists = count > 0;
      }
      return exists;
    }

    public bool IsVehicleUsed(int vehicleId) {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = @"
            SELECT COUNT(*) 
            FROM lessons 
            WHERE vehicle_id = @VehicleId;";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@VehicleId", vehicleId);
        connection.Open();
        long count = (long)cmd.ExecuteScalar();
        connection.Close();
        return count > 0; // якщо авто використовується хоча б в одному занятті
      }
    }

    public bool DeleteVehicle(int VehicleId) {
      // 1) Перевірка — чи використовується авто в таблиці занять
      if (IsVehicleUsed(VehicleId)) {
        MessageBox.Show(
            "Неможливо видалити цей транспортний засіб, оскільки він використовується у розкладі занять.",
            "Видалення заборонено",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
        return false;
      }

      // 2) Якщо не використовується — видаляємо
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        string query = "DELETE FROM vehicles WHERE vehicle_id = @VehicleId";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@VehicleId", VehicleId);

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
      }

      MessageBox.Show(
          "Транспортний засіб успішно видалено.",
          "Видалення виконано",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information
      );

      return true;
    }



  }
}

public class Vehicles {
  // --- Поля класу ---
  private int _Number;                         // Порядковий номер у таблиці/звіті (службове поле UI)
  private int _VehicleId;                      // Унікальний ідентифікатор ТЗ (PK)
  private string _PlateNo;                     // Державний номер (унікальний)
  private string _MakeModel;                   // Марка/модель
  private int _ModelYear;                   // Рік випуску (може бути NULL)
  private string _Transmission;                // Тип трансмісії: "manual" / "automatic"
  private int _ResponsibleInstructorId;       // FK → instructors.instructor_id (може бути NULL)
  private string _FullName;
  private string _Availability;                // Статус доступності: "available", "maintenance", "inactive"
  private int _OdometerKm;                    // Пробіг, км (може бути NULL)
  private string _Message;                     // Службове повідомлення ("дані відсутні" тощо)

  // --- Конструктор за замовчуванням ---
  public Vehicles() {
    _Number = 0;
    _VehicleId = 0;
    _FullName = string.Empty;
    _PlateNo = string.Empty;
    _MakeModel = string.Empty;
    _ModelYear = 0;
    _Transmission = string.Empty;
    _ResponsibleInstructorId = 0;
    _Availability = "available"; // Як у БД за замовчуванням
    _OdometerKm = 0;
    _Message = string.Empty;
  }

  // --- Властивості (Properties) ---
  public int Number {
    get { return _Number; }
    set { _Number = value; }
  }

  public int VehicleId {
    get { return _VehicleId; }
    set { _VehicleId = value; }
  }
  public string FullName {
    get { return _FullName; }
    set { _FullName = value; }
  }

  public string PlateNo {
    get { return _PlateNo; }
    set { _PlateNo = value; }
  }

  public string MakeModel {
    get { return _MakeModel; }
    set { _MakeModel = value; }
  }

  public int ModelYear {
    get { return _ModelYear; }
    set { _ModelYear = value; }
  }

  public string Transmission {
    get { return _Transmission; }
    set { _Transmission = value; }
  }

  public int ResponsibleInstructorId {
    get { return _ResponsibleInstructorId; }
    set { _ResponsibleInstructorId = value; }
  }

  public string Availability {
    get { return _Availability; }
    set { _Availability = value; }
  }

  public int OdometerKm {
    get { return _OdometerKm; }
    set { _OdometerKm = value; }
  }

  public string Message {
    get { return _Message; }
    set { _Message = value; }
  }
}
