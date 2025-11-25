using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrivingSchoolApp.AppCode {
  internal class ReportBLL {
    private string _ConnString = System.Configuration.ConfigurationSettings.AppSettings["CONNECTSQL"];


    /// <summary>
    /// Зведена панель по обраній групі за довільний період [from; to].
    /// </summary>
    public GroupPeriodPanelDto 
      GetGroupPanelForPeriod(int groupId, DateTime from, DateTime toInclusive) {
      GroupPeriodPanelDto dto = null;
      using (var cn = new MySqlConnection(_ConnString)) {
        // Той самий запит, що і для місяця, але з CTE period_lessons і фільтром [from; to]
        string sql = @"
            WITH period_lessons AS (
              SELECT l.*
              FROM lessons l
              WHERE l.group_id = @p_group_id
                AND l.lesson_dt >= @p_from
                AND l.lesson_dt <= @p_to   -- кінець періоду включно
            )
            SELECT
                g.group_id,
                g.group_name,
                COUNT(pl.lesson_id)                                  AS total_lessons,
                COALESCE(SUM(pl.duration_min), 0)                    AS total_minutes,
                SUM(pl.lesson_type = 'theory')                       AS cnt_theory,
                SUM(pl.lesson_type = 'practice')                     AS cnt_practice,
                SUM(pl.lesson_type = 'exam_prep')                    AS cnt_exam_prep,
                COUNT(DISTINCT pl.instructor_id)                     AS distinct_instructors,
                COUNT(DISTINCT pl.vehicle_id)                        AS distinct_vehicles,
                MIN(pl.lesson_dt)                                    AS first_lesson_dt,
                MAX(pl.lesson_dt)                                    AS last_lesson_dt,
                (SELECT COUNT(*) FROM `students` s WHERE s.group_id = g.group_id) AS students_in_group
            FROM `groups` g
            LEFT JOIN period_lessons pl ON pl.group_id = g.group_id
            WHERE g.group_id = @p_group_id
            GROUP BY g.group_id, g.group_name;";

        using (var cmd = new MySqlCommand(sql, cn)) {
          cmd.Parameters.AddWithValue("@p_group_id", groupId);
          cmd.Parameters.AddWithValue("@p_from", from);
          cmd.Parameters.AddWithValue("@p_to", toInclusive);

          cn.Open();
          using (var rd = cmd.ExecuteReader(CommandBehavior.SingleRow)) {
            if (rd.Read()) {
              dto = new GroupPeriodPanelDto();

              dto.group_id = rd["group_id"] != DBNull.Value ? Convert.ToInt32(rd["group_id"]) : 0;
              dto.group_name = rd["group_name"] != DBNull.Value ? rd["group_name"].ToString() : "";

              dto.total_lessons = rd["total_lessons"] != DBNull.Value ? Convert.ToInt32(rd["total_lessons"]) : 0;
              dto.total_minutes = rd["total_minutes"] != DBNull.Value ? Convert.ToInt32(rd["total_minutes"]) : 0;

              dto.cnt_theory = rd["cnt_theory"] != DBNull.Value ? Convert.ToInt32(rd["cnt_theory"]) : 0;
              dto.cnt_practice = rd["cnt_practice"] != DBNull.Value ? Convert.ToInt32(rd["cnt_practice"]) : 0;
              dto.cnt_exam_prep = rd["cnt_exam_prep"] != DBNull.Value ? Convert.ToInt32(rd["cnt_exam_prep"]) : 0;

              dto.distinct_instructors = rd["distinct_instructors"] != DBNull.Value ? Convert.ToInt32(rd["distinct_instructors"]) : 0;
              dto.distinct_vehicles = rd["distinct_vehicles"] != DBNull.Value ? Convert.ToInt32(rd["distinct_vehicles"]) : 0;

              if (!rd.IsDBNull(rd.GetOrdinal("first_lesson_dt")))
                dto.first_lesson_dt = Convert.ToDateTime(rd["first_lesson_dt"]);
              if (!rd.IsDBNull(rd.GetOrdinal("last_lesson_dt")))
                dto.last_lesson_dt = Convert.ToDateTime(rd["last_lesson_dt"]);

              dto.students_in_group = rd["students_in_group"] != DBNull.Value ? Convert.ToInt32(rd["students_in_group"]) : 0;
            }
          }
        }
      }

      return dto;
    }

    /// <summary>
    /// Завантаженість інструкторів і коефіцієнт використання часу за інтервал [from; to).
    /// Примітка: у формі ми передаємо to = end.AddSeconds(1), щоб включити кінцевий день.
    /// </summary>
    public List<InstructorUtilizationDto> 
      GetInstructorsUtilization(DateTime from, DateTime toExclusive) {
      var list = new List<InstructorUtilizationDto>();

      using (var cn = new MySqlConnection(_ConnString)) {
        string sql = @"
SELECT
    i.instructor_id,
    i.full_name,
    COUNT(l.lesson_id)                         AS lessons_cnt,
    COALESCE(SUM(l.duration_min), 0)           AS total_minutes,
    COUNT(DISTINCT DATE(l.lesson_dt))          AS teaching_days,
    ROUND(
      COALESCE(SUM(l.duration_min), 0) /
      NULLIF(COUNT(DISTINCT DATE(l.lesson_dt)) * 480, 0), 3
    )                                          AS utilization_per_teaching_day
FROM instructors i
LEFT JOIN lessons l
  ON l.instructor_id = i.instructor_id
 AND l.lesson_dt >= @p_from
 AND l.lesson_dt <  @p_to
GROUP BY i.instructor_id, i.full_name
ORDER BY total_minutes DESC, lessons_cnt DESC;";

        using (var cmd = new MySqlCommand(sql, cn)) {
          cmd.Parameters.AddWithValue("@p_from", from);
          cmd.Parameters.AddWithValue("@p_to", toExclusive);

          cn.Open();
          using (var rd = cmd.ExecuteReader()) {
            while (rd.Read()) {
              var dto = new InstructorUtilizationDto {
                instructor_id = rd["instructor_id"] != DBNull.Value ? Convert.ToInt32(rd["instructor_id"]) : 0,
                full_name = rd["full_name"] != DBNull.Value ? rd["full_name"].ToString() : "",
                lessons_cnt = rd["lessons_cnt"] != DBNull.Value ? Convert.ToInt32(rd["lessons_cnt"]) : 0,
                total_minutes = rd["total_minutes"] != DBNull.Value ? Convert.ToInt32(rd["total_minutes"]) : 0,
                teaching_days = rd["teaching_days"] != DBNull.Value ? Convert.ToInt32(rd["teaching_days"]) : 0,
                utilization_per_teaching_day =
                  rd["utilization_per_teaching_day"] != DBNull.Value ? Convert.ToDouble(rd["utilization_per_teaching_day"]) : 0.0
              };
              list.Add(dto);
            }
          }
        }
      }

      return list;
    }

    /// <summary>
    /// Аналітика використання автопарку за період [from; to), або без фільтра, якщо параметри null.
    /// </summary>
    public List<VehicleUsageDto> GetVehiclesUsage(DateTime? from, DateTime? toExclusive) {
      var list = new List<VehicleUsageDto>();

      using (var cn = new MySqlConnection(_ConnString)) {
        string sql = @"
SELECT
    v.vehicle_id,
    v.plate_no,
    v.make_model,
    v.model_year,
    v.transmission,
    v.availability,
    i.full_name AS responsible_instructor,
    COUNT(l.lesson_id)                                        AS lessons_cnt,
    COALESCE(SUM(l.duration_min), 0)                          AS total_minutes,
    MAX(l.lesson_dt)                                          AS last_used_dt
FROM vehicles v
LEFT JOIN instructors i
  ON i.instructor_id = v.responsible_instructor_id
LEFT JOIN lessons l
  ON l.vehicle_id = v.vehicle_id
 AND (@p_from IS NULL OR l.lesson_dt >= @p_from)
 AND (@p_to   IS NULL OR l.lesson_dt <  @p_to)
GROUP BY
    v.vehicle_id, v.plate_no, v.make_model, v.model_year,
    v.transmission, v.availability, i.full_name
ORDER BY total_minutes DESC, lessons_cnt DESC, last_used_dt DESC;";

        using (var cmd = new MySqlCommand(sql, cn)) {
          var pFrom = cmd.Parameters.Add("@p_from", MySqlDbType.DateTime);
          pFrom.Value = from.HasValue ? (object)from.Value : DBNull.Value;

          var pTo = cmd.Parameters.Add("@p_to", MySqlDbType.DateTime);
          pTo.Value = toExclusive.HasValue ? (object)toExclusive.Value : DBNull.Value;

          cn.Open(); using (var rd = cmd.ExecuteReader()) {
            while (rd.Read()) {
              var dto = new VehicleUsageDto {
                vehicle_id = rd["vehicle_id"] != DBNull.Value ? Convert.ToInt32(rd["vehicle_id"]) : 0,
                plate_no = rd["plate_no"] != DBNull.Value ? rd["plate_no"].ToString() : "",
                make_model = rd["make_model"] != DBNull.Value ? rd["make_model"].ToString() : "",
                model_year = rd["model_year"] != DBNull.Value ? (int?)Convert.ToInt32(rd["model_year"]) : null,
                transmission = rd["transmission"] != DBNull.Value ? rd["transmission"].ToString() : "",
                availability = rd["availability"] != DBNull.Value ? rd["availability"].ToString() : "",
                responsible_instructor = rd["responsible_instructor"] != DBNull.Value ? rd["responsible_instructor"].ToString() : null,
                lessons_cnt = rd["lessons_cnt"] != DBNull.Value ? Convert.ToInt32(rd["lessons_cnt"]) : 0,
                total_minutes = rd["total_minutes"] != DBNull.Value ? Convert.ToInt32(rd["total_minutes"]) : 0,
                last_used_dt = rd["last_used_dt"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(rd["last_used_dt"]) : null
              };
              list.Add(dto);
            }
          }
        }
      }

      return list;
    }


    /// <summary>
    /// Розклад занять для обраної групи за інтервал [from; to).
    /// Обов'язково: MySQL 8.x не потрібен (CTE не використовується).
    /// </summary>
    public List<GroupScheduleRow> GetGroupSchedule(int groupId, DateTime from, DateTime toExclusive) {
      var list = new List<GroupScheduleRow>();

      using (var cn = new MySqlConnection(_ConnString)) {
        string sql = @"
SELECT
  l.lesson_id,
  l.lesson_dt,
  l.duration_min,
  l.lesson_type,
  i.full_name                  AS instructor_name,
  v.plate_no                   AS vehicle_plate,
  v.make_model                 AS make_model,
  v.transmission               AS transmission,
  l.location,
  l.notes
FROM lessons l
JOIN instructors i ON i.instructor_id = l.instructor_id
LEFT JOIN vehicles v ON v.vehicle_id = l.vehicle_id
JOIN `groups` g ON g.group_id = l.group_id
WHERE l.group_id = @p_group_id
  AND l.lesson_dt >= @p_from
  AND l.lesson_dt <  @p_to
ORDER BY l.lesson_dt ASC, l.lesson_id ASC;";

        using (var cmd = new MySqlCommand(sql, cn)) {
          cmd.Parameters.AddWithValue("@p_group_id", groupId);
          cmd.Parameters.AddWithValue("@p_from", from);
          cmd.Parameters.AddWithValue("@p_to", toExclusive);

          cn.Open();
          using (var rd = cmd.ExecuteReader()) {
            while (rd.Read()) {
              var row = new GroupScheduleRow {
                LessonId = rd["lesson_id"] != DBNull.Value ? Convert.ToInt32(rd["lesson_id"]) : 0,
                LessonDt = rd["lesson_dt"] != DBNull.Value ? Convert.ToDateTime(rd["lesson_dt"]) : DateTime.MinValue,
                DurationMin = rd["duration_min"] != DBNull.Value ? Convert.ToInt32(rd["duration_min"]) : 0,
                LessonType = rd["lesson_type"] != DBNull.Value ? rd["lesson_type"].ToString() : "",
                InstructorName = rd["instructor_name"] != DBNull.Value ? rd["instructor_name"].ToString() : "",
                VehiclePlate = rd["vehicle_plate"] != DBNull.Value ? rd["vehicle_plate"].ToString() : "-", // може бути NULL
                MakeModel = rd["make_model"] != DBNull.Value ? rd["make_model"].ToString() : "-",
                Transmission = rd["transmission"] != DBNull.Value ? rd["transmission"].ToString() : "-",
                Location = rd["location"] != DBNull.Value ? rd["location"].ToString() : "",
                Notes = rd["notes"] != DBNull.Value ? rd["notes"].ToString() : ""
              };
              list.Add(row);
            }
          }
        }
      }

      return list;
    }

  }
}



public class GroupPeriodPanelDto {
  public int group_id { get; set; }
  public string group_name { get; set; }

  public int total_lessons { get; set; }
  public int total_minutes { get; set; }

  public int cnt_theory { get; set; }
  public int cnt_practice { get; set; }
  public int cnt_exam_prep { get; set; }

  public int distinct_instructors { get; set; }
  public int distinct_vehicles { get; set; }

  public DateTime? first_lesson_dt { get; set; }
  public DateTime? last_lesson_dt { get; set; }

  public int students_in_group { get; set; }
}

public class InstructorUtilizationDto {
  public int instructor_id { get; set; }
  public string full_name { get; set; }
  public int lessons_cnt { get; set; }
  public int total_minutes { get; set; }
  public int teaching_days { get; set; }
  public double utilization_per_teaching_day { get; set; }
}

public class VehicleUsageDto {
  public int vehicle_id { get; set; }
  public string plate_no { get; set; }
  public string make_model { get; set; }
  public int? model_year { get; set; }
  public string transmission { get; set; }
  public string availability { get; set; }
  public string responsible_instructor { get; set; }
  public int lessons_cnt { get; set; }
  public int total_minutes { get; set; }
  public DateTime? last_used_dt { get; set; }
}

public class GroupScheduleRow {
  public int LessonId { get; set; }
  public DateTime LessonDt { get; set; }
  public int DurationMin { get; set; }
  public string LessonType { get; set; }
  public string InstructorName { get; set; }
  public string VehiclePlate { get; set; }
  public string MakeModel { get; set; }
  public string Transmission { get; set; }
  public string Location { get; set; }
  public string Notes { get; set; }
}