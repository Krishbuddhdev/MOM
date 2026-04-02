using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM.Models;
using System.Data;
using ClosedXML.Excel;
using System.IO;

namespace MOM.Controllers
{
    public class MeetingController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        [HttpGet]
        public IActionResult MeetingList()
        {
            List<MeetingsModel> list = GetMeetingList(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingsModel> list = GetMeetingList(searchText);
            return View(list);
        }

        private List<MeetingsModel> GetMeetingList(string searchText)
        {
            List<MeetingsModel> meetingList = new List<MeetingsModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Meetings_SelectAll";

                    if (searchText != null)
                        command.Parameters.AddWithValue("@SearchText", searchText);
                    else
                        command.Parameters.AddWithValue("@SearchText", DBNull.Value);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        MeetingsModel meeting = new MeetingsModel();
                        meeting.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                        meeting.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                        
                        // From Join in SP
                        meeting.MeetingTypeName = reader["MeetingTypeName"].ToString();
                        meeting.MeetingVenueName = reader["MeetingVenueName"].ToString();
                        meeting.DepartmentName = reader["DepartmentName"].ToString();
                        
                        meeting.Created = Convert.ToDateTime(reader["Created"]);
                        
                        meetingList.Add(meeting);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading meetings: " + ex.Message;
            }

            return meetingList;
        }

        #region Export Meetings to Excel
        public IActionResult ExportMeetingsToExcel(string searchText)
        {
            var list = GetMeetingList(searchText);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Meetings");
                var currentRow = 1;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Meeting Date";
                worksheet.Cell(currentRow, 2).Value = "Meeting Type";
                worksheet.Cell(currentRow, 3).Value = "Venue";
                worksheet.Cell(currentRow, 4).Value = "Department";
                worksheet.Cell(currentRow, 5).Value = "Created Date";

                // Styling headers
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.BabyBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                // Data
                foreach (var item in list)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.MeetingDate.ToString("g");
                    worksheet.Cell(currentRow, 2).Value = item.MeetingTypeName;
                    worksheet.Cell(currentRow, 3).Value = item.MeetingVenueName;
                    worksheet.Cell(currentRow, 4).Value = item.DepartmentName;
                    worksheet.Cell(currentRow, 5).Value = item.Created.ToString("g");
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Meetings_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }
        #endregion

        [HttpGet]
        public IActionResult MeetingAddEdit(int? MeetingID)
        {
            LoadDropdowns();

            if (MeetingID != null)
            {
                MeetingsModel meeting = new MeetingsModel();
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlCommand command = connection.CreateCommand();
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "PR_MOM_Meetings_SelectByPK";
                        command.Parameters.AddWithValue("@MeetingID", MeetingID);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            meeting.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                            meeting.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                            meeting.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                            meeting.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                            meeting.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            meeting.MeetingDescription = reader["MeetingDescription"].ToString();
                            meeting.DocumentPath = reader["DocumentPath"]?.ToString();
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Meeting not found.";
                            return RedirectToAction("MeetingList");
                        }
                    }
                    return View(meeting);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error loading meeting for edit: " + ex.Message;
                    return RedirectToAction("MeetingList");
                }
            }

            return View(new MeetingsModel { MeetingDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MeetingSave(MeetingsModel meeting)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@MeetingDate", meeting.MeetingDate);
                    command.Parameters.AddWithValue("@MeetingVenueID", meeting.MeetingVenueID);
                    command.Parameters.AddWithValue("@MeetingTypeID", meeting.MeetingTypeID);
                    command.Parameters.AddWithValue("@DepartmentID", meeting.DepartmentID);
                    command.Parameters.AddWithValue("@MeetingDescription", (object)meeting.MeetingDescription ?? DBNull.Value);
                    command.Parameters.AddWithValue("@DocumentPath", (object)meeting.DocumentPath ?? DBNull.Value);

                    if (meeting.MeetingID > 0)
                    {
                        command.CommandText = "PR_MOM_Meetings_Update";
                        command.Parameters.AddWithValue("@MeetingID", meeting.MeetingID);
                    }
                    else
                    {
                        command.CommandText = "PR_MOM_Meetings_Insert";
                    }

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        TempData["SuccessMessage"] = meeting.MeetingID > 0 ? "Meeting updated successfully!" : "Meeting scheduled successfully!";
                        return RedirectToAction("MeetingList");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving meeting: " + ex.Message;
            }

            LoadDropdowns();
            return View("MeetingAddEdit", meeting);
        }

        public IActionResult MeetingDelete(int MeetingID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Meetings_Delete";
                    command.Parameters.AddWithValue("@MeetingID", MeetingID);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        TempData["deleteMessage"] = "Meeting deleted successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting meeting: " + ex.Message;
            }
            return RedirectToAction("MeetingList");
        }

        private void LoadDropdowns()
        {
            ViewBag.MeetingTypeList = GetMeetingTypeList();
            ViewBag.DepartmentList = GetDepartmentList();
            ViewBag.VenueList = GetVenueList();
        }

        private List<SelectListItem> GetMeetingTypeList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_MOM_MeetingType_SelectAll";
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Text = reader["MeetingTypeName"].ToString(),
                        Value = reader["MeetingTypeID"].ToString()
                    });
                }
            }
            return list;
        }

        private List<SelectListItem> GetDepartmentList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_MOM_Department_SelectAll";
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Text = reader["DepartmentName"].ToString(),
                        Value = reader["DepartmentID"].ToString()
                    });
                }
            }
            return list;
        }

        private List<SelectListItem> GetVenueList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_MOM_MeetingVenue_SelectAll";
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Text = reader["MeetingVenueName"].ToString(),
                        Value = reader["MeetingVenueID"].ToString()
                    });
                }
            }
            return list;
        }
    }
}
