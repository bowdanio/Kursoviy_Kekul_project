using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrivingSchoolApp.Providers {
  internal class GenereteData {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];


    // --- Заповнення бази даних 5 категоріями водіння ---
    public void SeedDrivingCategories() {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        connection.Open();

        string query = "INSERT INTO `groups` (group_name, groups_code, schedule_note) " +
                       "VALUES (@GroupName, @GroupsCode, @ScheduleNote)";

        using (MySqlCommand cmd = new MySqlCommand(query, connection)) {
          // Масиви для кожної категорії
          string[] categories = { "A", "B", "C", "D", "E" };
          string[] names = {
        "Група категорії A (мотоцикли)",
        "Група категорії B (легкові автомобілі)",
        "Група категорії C (вантажні автомобілі)",
        "Група категорії D (автобуси)",
        "Група категорії E (причепи)"
      };
          string[] schedules = {
        "Заняття у вихідні дні, 10:00–14:00",
        "Вечірні заняття, 18:00–20:00",
        "Денна група, 09:00–13:00",
        "Розклад змішаний (по буднях і вихідних)",
        "Індивідуальні заняття за узгодженням"
      };

          // Додавання кожного запису
          for (int i = 0; i < categories.Length; i++) {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@GroupName", names[i]);
            cmd.Parameters.AddWithValue("@GroupsCode", categories[i]);
            cmd.Parameters.AddWithValue("@ScheduleNote", schedules[i]);
            cmd.ExecuteNonQuery();
          }
        }

        connection.Close();
      }
    }

    // --- Заповнення бази даних 5 інструкторами ---
    public void SeedInstructors() {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        connection.Open();

        string query = "INSERT INTO instructors (full_name, phone, email, license_no, categories, hire_date, status_code) " +
                       "VALUES (@FullName, @Phone, @Email, @LicenseNo, @Categories, @HireDate, @StatusCode)";

        using (MySqlCommand cmd = new MySqlCommand(query, connection)) {
          // Дані для 5 інструкторів
          var instructors = new (string FullName, string Phone, string Email, string LicenseNo, string Categories, DateTime HireDate, string StatusCode)[] {
        ("Петренко Андрій Васильович", "+380671234567", "petrenko.a@autoschool.ua", "AB123456", "A,B", new DateTime(2018, 5, 12), "active"),
        ("Коваль Олег Миколайович", "+380631112233", "koval.o@autoschool.ua", "BC234567", "B,C", new DateTime(2020, 3, 8), "active"),
        ("Іваненко Тетяна Сергіївна", "+380991234111", "ivanenko.t@autoschool.ua", "AD345678", "A,D", new DateTime(2019, 9, 2), "on_leave"),
        ("Гнатюк Руслан Ігорович", "+380951234222", "hnatyuk.r@autoschool.ua", "CE456789", "C,E", new DateTime(2017, 11, 20), "active"),
        ("Мельник Оксана Олегівна", "+380931234333", "melnyk.o@autoschool.ua", "BE567890", "B,E", new DateTime(2021, 4, 5), "inactive")
      };

          // Додавання записів
          foreach (var i in instructors) {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@FullName", i.FullName);
            cmd.Parameters.AddWithValue("@Phone", i.Phone);
            cmd.Parameters.AddWithValue("@Email", i.Email);
            cmd.Parameters.AddWithValue("@LicenseNo", i.LicenseNo);
            cmd.Parameters.AddWithValue("@Categories", i.Categories);
            cmd.Parameters.AddWithValue("@HireDate", i.HireDate);
            cmd.Parameters.AddWithValue("@StatusCode", i.StatusCode);
            cmd.ExecuteNonQuery();
          }
        }

        connection.Close();
      }
    }

    // --- Заповнення бази даних 25 студентами (по 5 на групу) ---
    public void SeedStudents() {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        connection.Open();

        string query = "INSERT INTO students (full_name, birth_date, phone, email, doc_no, group_id) " +
                       "VALUES (@FullName, @BirthDate, @Phone, @Email, @DocNo, @GroupId)";

        using (MySqlCommand cmd = new MySqlCommand(query, connection)) {

          // Дані студентів по групах (A–E)
          var students = new (string FullName, DateTime BirthDate, string Phone, string Email, string DocNo, int GroupId)[] {
        // --- Група 1 (категорія A) ---
        ("Гриценко Іван Петрович", new DateTime(1998, 3, 12), "+380671234001", "hrytsenko.i@autoschool.ua", "PA1001", 1),
        ("Мельник Олена Василівна", new DateTime(2000, 5, 8), "+380671234002", "melnyk.o@autoschool.ua", "PA1002", 1),
        ("Сидоренко Андрій Олегович", new DateTime(1999, 11, 20), "+380671234003", "syderenko.a@autoschool.ua", "PA1003", 1),
        ("Кравець Наталія Ігорівна", new DateTime(2001, 2, 15), "+380671234004", "kravets.n@autoschool.ua", "PA1004", 1),
        ("Шевчук Дмитро Сергійович", new DateTime(1997, 8, 3), "+380671234005", "shevchuk.d@autoschool.ua", "PA1005", 1),

        // --- Група 2 (категорія B) ---
        ("Петренко Олександр Миколайович", new DateTime(1999, 6, 17), "+380671234006", "petrenko.o@autoschool.ua", "PB1006", 2),
        ("Іваненко Тетяна Олександрівна", new DateTime(2002, 9, 4), "+380671234007", "ivanenko.t@autoschool.ua", "PB1007", 2),
        ("Ковальчук Сергій Вікторович", new DateTime(1998, 12, 23), "+380671234008", "kovalchuk.s@autoschool.ua", "PB1008", 2),
        ("Мороз Марина Степанівна", new DateTime(2000, 10, 5), "+380671234009", "moroz.m@autoschool.ua", "PB1009", 2),
        ("Ткачук Володимир Анатолійович", new DateTime(1997, 4, 29), "+380671234010", "tkachuk.v@autoschool.ua", "PB1010", 2),

        // --- Група 3 (категорія C) ---
        ("Гнатюк Руслан Ігорович", new DateTime(1995, 7, 11), "+380671234011", "hnatyuk.r@autoschool.ua", "PC1011", 3),
        ("Данилюк Катерина Михайлівна", new DateTime(2001, 3, 18), "+380671234012", "danyliuk.k@autoschool.ua", "PC1012", 3),
        ("Захарченко Артем Леонідович", new DateTime(1996, 5, 22), "+380671234013", "zakharchenko.a@autoschool.ua", "PC1013", 3),
        ("Романюк Оксана Богданівна", new DateTime(1999, 1, 14), "+380671234014", "romanyuk.o@autoschool.ua", "PC1014", 3),
        ("Клименко Юрій Васильович", new DateTime(1998, 11, 7), "+380671234015", "klymenko.y@autoschool.ua", "PC1015", 3),

        // --- Група 4 (категорія D) ---
        ("Литвин Андрій Володимирович", new DateTime(1997, 2, 26), "+380671234016", "lytvyn.a@autoschool.ua", "PD1016", 4),
        ("Павлюк Інна Миколаївна", new DateTime(2000, 6, 9), "+380671234017", "pavliuk.i@autoschool.ua", "PD1017", 4),
        ("Ковтун Дмитро Романович", new DateTime(1995, 9, 30), "+380671234018", "kovtun.d@autoschool.ua", "PD1018", 4),
        ("Руденко Олексій Васильович", new DateTime(1996, 12, 25), "+380671234019", "rudenko.o@autoschool.ua", "PD1019", 4),
        ("Яремчук Софія Степанівна", new DateTime(2002, 8, 2), "+380671234020", "yaremchuk.s@autoschool.ua", "PD1020", 4),

        // --- Група 5 (категорія E) ---
        ("Олійник Богдан Вікторович", new DateTime(1999, 3, 10), "+380671234021", "oliinyk.b@autoschool.ua", "PE1021", 5),
        ("Бондар Ольга Іванівна", new DateTime(2001, 1, 29), "+380671234022", "bondar.o@autoschool.ua", "PE1022", 5),
        ("Мазур Віталій Петрович", new DateTime(1997, 10, 17), "+380671234023", "mazur.v@autoschool.ua", "PE1023", 5),
        ("Савчук Ірина Анатоліївна", new DateTime(2000, 9, 11), "+380671234024", "savchuk.i@autoschool.ua", "PE1024", 5),
        ("Кузьменко Максим Леонідович", new DateTime(1998, 4, 6), "+380671234025", "kuzmenko.m@autoschool.ua", "PE1025", 5)
      };

          // Вставка кожного запису
          foreach (var s in students) {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@FullName", s.FullName);
            cmd.Parameters.AddWithValue("@BirthDate", s.BirthDate);
            cmd.Parameters.AddWithValue("@Phone", s.Phone);
            cmd.Parameters.AddWithValue("@Email", s.Email);
            cmd.Parameters.AddWithValue("@DocNo", s.DocNo);
            cmd.Parameters.AddWithValue("@GroupId", s.GroupId);
            cmd.ExecuteNonQuery();
          }
        }

        connection.Close();
      }
    }

    // --- Заповнення бази даних 10 транспортними засобами ---
    public void SeedVehicles() {
      using (MySqlConnection connection = new MySqlConnection(_ConnString)) {
        connection.Open();

        string query = "INSERT INTO vehicles (plate_no, make_model, model_year, transmission, responsible_instructor_id, availability, odometer_km) " +
                       "VALUES (@PlateNo, @MakeModel, @ModelYear, @Transmission, @ResponsibleInstructorId, @Availability, @OdometerKm)";

        using (MySqlCommand cmd = new MySqlCommand(query, connection)) {
          var vehicles = new (string PlateNo, string MakeModel, int ModelYear, string Transmission, int ResponsibleInstructorId, string Availability, int OdometerKm)[] {
        ("AA1234AA", "Honda CBF500 (мотоцикл)", 2018, "Manual", 1, "available", 28500),
        ("AA5678BB", "Yamaha MT-07 (мотоцикл)", 2020, "Manual", 1, "inactive", 19200),
        ("BC2345AC", "Volkswagen Golf VII", 2019, "Automatic", 2, "available", 34500),
        ("BC7890AD", "Toyota Corolla", 2021, "Automatic", 2, "maintenance", 26800),
        ("CE3456BC", "Renault Master (вантажівка)", 2017, "Manual", 3, "available", 82300),
        ("CE6543BD", "MAN TGL 8.180", 2016, "Manual", 3, "in_use", 91200),
        ("DE1122CD", "Mercedes-Benz Sprinter (автобус)", 2019, "Manual", 4, "available", 60500),
        ("DE3344CE", "Iveco Daily (автобус)", 2020, "Manual", 4, "available", 51900),
        ("EE5566DE", "Ford Ranger з причепом", 2021, "Manual", 5, "available", 37100),
        ("EE7788DF", "Nissan Navara з причепом", 2018, "Automatic", 5, "maintenance", 42900)
      };

          foreach (var v in vehicles) {
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@PlateNo", v.PlateNo);
            cmd.Parameters.AddWithValue("@MakeModel", v.MakeModel);
            cmd.Parameters.AddWithValue("@ModelYear", v.ModelYear);
            cmd.Parameters.AddWithValue("@Transmission", v.Transmission);
            cmd.Parameters.AddWithValue("@ResponsibleInstructorId", v.ResponsibleInstructorId);
            cmd.Parameters.AddWithValue("@Availability", v.Availability);
            cmd.Parameters.AddWithValue("@OdometerKm", v.OdometerKm);
            cmd.ExecuteNonQuery();
          }
        }

        connection.Close();
      }
    }

    // --- Заповнення 30 занять на поточний місяць ---
    public void SeedLessonsForCurrentMonth() {
      using (var connection = new MySqlConnection(_ConnString)) {
        connection.Open();

        // інструктор → перелік доступних ТЗ
        var vehiclesByInstructor = new Dictionary<int, int[]>
        {
            { 1, new[] { 1, 2 } },      // мото
            { 2, new[] { 3 } },         // легкові
            { 3, new[] { 5, 6 } },      // вантажні
            { 4, new[] { 7, 8 } },      // автобуси
            { 5, new[] { 9 } }          // з причепом
        };

        // група → інструктор
        var instructorByGroup = new Dictionary<int, int>
        {
            {1, 1}, {2, 2}, {3, 3}, {4, 4}, {5, 5}
        };

        DateTime today = DateTime.Today;
        DateTime monthStart = new DateTime(today.Year, today.Month, 1);
        DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

        // Повертає n-ту появу потрібного дня тижня або null, якщо виходить за межі місяця
        DateTime? NthWeekday(int n, DayOfWeek dow) {
          if (n <= 0) return null;
          var d = monthStart;
          while (d.DayOfWeek != dow) d = d.AddDays(1);
          d = d.AddDays(7 * (n - 1));
          return d.Month == monthStart.Month ? (DateTime?)d : null;
        }

        DateTime LastWeekday(DayOfWeek dow) {
          var d = monthEnd;
          while (d.DayOfWeek != dow) d = d.AddDays(-1);
          return d;
        }

        // План: 2 теорії, 3 практики, 1 exam_prep на групу
        var plan = new[]
        {
            new { GroupId = 1, TheoryDow = DayOfWeek.Tuesday,  TheoryHour = 18,
                  Practice = new[]{ Tuple.Create(DayOfWeek.Saturday,10,"Автодром"),
                                    Tuple.Create(DayOfWeek.Wednesday,17,"Місто"),
                                    Tuple.Create(DayOfWeek.Saturday,10,"Автодром") },
                  ExamDow = DayOfWeek.Tuesday,  ExamHour = 18 },

            new { GroupId = 2, TheoryDow = DayOfWeek.Monday,   TheoryHour = 18,
                  Practice = new[]{ Tuple.Create(DayOfWeek.Thursday,17,"Місто"),
                                    Tuple.Create(DayOfWeek.Saturday,12,"Автодром"),
                                    Tuple.Create(DayOfWeek.Thursday,17,"Місто") },
                  ExamDow = DayOfWeek.Monday,   ExamHour = 18 },

            new { GroupId = 3, TheoryDow = DayOfWeek.Wednesday,TheoryHour = 18,
                  Practice = new[]{ Tuple.Create(DayOfWeek.Friday,10,"Автодром"),
                                    Tuple.Create(DayOfWeek.Sunday,10,"Місто"),
                                    Tuple.Create(DayOfWeek.Friday,10,"Автодром") },
                  ExamDow = DayOfWeek.Wednesday,ExamHour = 18 },

            new { GroupId = 4, TheoryDow = DayOfWeek.Thursday, TheoryHour = 18,
                  Practice = new[]{ Tuple.Create(DayOfWeek.Saturday,9,"Автодром"),
                                    Tuple.Create(DayOfWeek.Tuesday,17,"Місто"),
                                    Tuple.Create(DayOfWeek.Saturday,9,"Автодром") },
                  ExamDow = DayOfWeek.Thursday, ExamHour = 18 },

            new { GroupId = 5, TheoryDow = DayOfWeek.Friday,   TheoryHour = 18,
                  Practice = new[]{ Tuple.Create(DayOfWeek.Sunday,11,"Автодром"),
                                    Tuple.Create(DayOfWeek.Wednesday,17,"Місто"),
                                    Tuple.Create(DayOfWeek.Sunday,11,"Автодром") },
                  ExamDow = DayOfWeek.Friday,   ExamHour = 18 },
        };

        const int TheoryMin = 120;
        const int PracticeMin = 90;
        const int ExamPrepMin = 120;

        // Перевірка наявного слота інструктора (уникнення унікального ключа)
        bool InstructorSlotExists(int instructorId, DateTime dt, MySqlConnection cn) {
          using (var check = new MySqlCommand(
              "SELECT 1 FROM lessons WHERE instructor_id=@i AND lesson_dt=@d LIMIT 1", cn)) {
            check.Parameters.AddWithValue("@i", instructorId);
            check.Parameters.AddWithValue("@d", dt);
            using (var r = check.ExecuteReader())
              return r.Read();
          }
        }

        // Вставка з уникненням дублів інструктор+час (C# 7.3 сумісно)
        void InsertLessonSafe(int? groupId, int instructorId, int? vehicleId,
                              DateTime dt, int duration, string type, string location, string notes,
                              MySqlConnection cn) {
          // якщо слот зайнятий — спробувати зсунути на +2 години
          if (InstructorSlotExists(instructorId, dt, cn)) {
            var shifted = dt.AddHours(2);
            if (shifted.Month == dt.Month && !InstructorSlotExists(instructorId, shifted, cn)) {
              dt = shifted;
            } else {
              // якщо і після зсуву конфлікт або вихід за місяць — пропустити запис
              return;
            }
          }

          using (var cmd = new MySqlCommand(
              "INSERT INTO lessons (group_id, instructor_id, vehicle_id, lesson_dt, duration_min, lesson_type, location, notes) " +
              "VALUES (@GroupId, @InstructorId, @VehicleId, @LessonDt, @DurationMin, @LessonType, @Location, @Notes)", cn)) {
            if (groupId.HasValue)
              cmd.Parameters.AddWithValue("@GroupId", groupId.Value);
            else
              cmd.Parameters.AddWithValue("@GroupId", DBNull.Value);

            cmd.Parameters.AddWithValue("@InstructorId", instructorId);

            if (vehicleId.HasValue)
              cmd.Parameters.AddWithValue("@VehicleId", vehicleId.Value);
            else
              cmd.Parameters.AddWithValue("@VehicleId", DBNull.Value);

            cmd.Parameters.AddWithValue("@LessonDt", dt);
            cmd.Parameters.AddWithValue("@DurationMin", duration);
            cmd.Parameters.AddWithValue("@LessonType", type);
            cmd.Parameters.AddWithValue("@Location", location);
            cmd.Parameters.AddWithValue("@Notes", notes);
            cmd.ExecuteNonQuery();
          }
        }

        foreach (var g in plan) {
          int instructorId = instructorByGroup[g.GroupId];
          var pool = vehiclesByInstructor[instructorId];
          int vehIdx = 0;

          // --- 2 теорії: 1-ша та 3-тя поява потрібного дня тижня
          var t1 = NthWeekday(1, g.TheoryDow);
          var t3 = NthWeekday(3, g.TheoryDow);

          if (t1.HasValue) InsertLessonSafe(g.GroupId, instructorId, null, t1.Value.AddHours(g.TheoryHour),
              TheoryMin, "theory", "Клас №1", "Теорія: ПДР, дорожні знаки, безпека руху.", connection);

          if (t3.HasValue) InsertLessonSafe(g.GroupId, instructorId, null, t3.Value.AddHours(g.TheoryHour),
              TheoryMin, "theory", "Клас №2", "Теорія: розбір типових помилок, перехрестя, пріоритет.", connection);

          // --- 3 практики: 2-га, 3-тя та 4-та появи потрібного дня тижня
          int[] nths = { 2, 3, 4 };
          for (int i = 0; i < g.Practice.Length; i++) {
            var dow = g.Practice[i].Item1;
            var hour = g.Practice[i].Item2;
            var loc = g.Practice[i].Item3;

            var baseDate = NthWeekday(nths[i], dow);
            if (!baseDate.HasValue) continue;

            var dt = baseDate.Value.AddHours(hour);
            int vehicleId = pool[vehIdx % pool.Length];
            vehIdx++;

            InsertLessonSafe(g.GroupId, instructorId, vehicleId, dt, PracticeMin, "practice", loc,
                "Практика: маневрування, старт/зупинка, робота з перехрестями.", connection);
          }

          // --- exam_prep: останній відповідний день тижня
          var exam = LastWeekday(g.ExamDow).AddHours(g.ExamHour);
          int examVehicleId = pool[vehIdx % pool.Length];

          InsertLessonSafe(g.GroupId, instructorId, examVehicleId, exam, ExamPrepMin, "exam_prep", "Автодром",
              "Підготовка до іспиту: елементи автодрому, перевірка маршрутів.", connection);
        }

        connection.Close();
      }
    }


  }
}
