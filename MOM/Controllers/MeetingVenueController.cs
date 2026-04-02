using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM.Models;
using System.Data;
using ClosedXML.Excel;
using System.IO;

namespace MOM.Controllers
{
    public class MeetingVenueController : Controller
    {
        private string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        [HttpGet]
        public IActionResult MeetingVenueList()
        {
            List<MeetingVenueModel> list = GetMeetingVenueList(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingVenueList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingVenueModel> list = GetMeetingVenueList(searchText);
            return View(list);
        }

        private List<MeetingVenueModel> GetMeetingVenueList(string searchText)
        {
            List<MeetingVenueModel> venuelist = new List<MeetingVenueModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingVenue_SelectAll";

                    if (searchText != null)
                        command.Parameters.AddWithValue("@SearchText", searchText);
                    else
                        command.Parameters.AddWithValue("@SearchText", DBNull.Value);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        MeetingVenueModel venue = new MeetingVenueModel();

                        venue.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                        venue.MeetingVenueName = reader["MeetingVenueName"].ToString();
                        venue.Created = Convert.ToDateTime(reader["Created"]);
                        venue.Modified = Convert.ToDateTime(reader["Modified"]);

                        venuelist.Add(venue);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading list: " + ex.Message;
            }

            return venuelist;
        }

        #region Export Meeting Venues to Excel
        public IActionResult ExportMeetingVenuesToExcel(string searchText)
        {
            var list = GetMeetingVenueList(searchText);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Meeting Venues");
                var currentRow = 1;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Meeting Venue Name";
                worksheet.Cell(currentRow, 2).Value = "Created Date";
                worksheet.Cell(currentRow, 3).Value = "Modified Date";

                // Styling headers
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 3);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.BabyBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                // Data
                foreach (var item in list)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.MeetingVenueName;
                    worksheet.Cell(currentRow, 2).Value = item.Created.ToString("g");
                    worksheet.Cell(currentRow, 3).Value = item.Modified.ToString("g");
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MeetingVenues_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }
        #endregion

        [HttpGet]
        public IActionResult MeetingVenueAddEdit(int? VenueId)
        {
            MeetingVenueModel venue = new MeetingVenueModel();
            if (VenueId != null)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlCommand command = connection.CreateCommand();
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "PR_MOM_MeetingVenue_SelectByPK";
                        command.Parameters.AddWithValue("@MeetingVenueID", VenueId);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                venue.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                                venue.MeetingVenueName = reader["MeetingVenueName"].ToString();
                            }
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Venue not found.";
                            return RedirectToAction("MeetingVenueList");
                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error loading venue: " + ex.Message;
                    return RedirectToAction("MeetingVenueList");
                }
            }
            return View(venue);
        }

        public IActionResult DeleteVenue(int VenueId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingVenue_Delete";
                    command.Parameters.AddWithValue("@MeetingVenueID", VenueId);

                    connection.Open();

                    int noofrows = command.ExecuteNonQuery();
                    if (noofrows > 0)
                    {
                        TempData["deleteMessage"] = "Record Deleted Successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("MeetingVenueList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveVenue(MeetingVenueModel venue)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MeetingVenueName", venue.MeetingVenueName);

                    if (venue.MeetingVenueID > 0)
                    {
                        command.CommandText = "PR_MOM_MeetingVenue_Update";
                        command.Parameters.AddWithValue("@MeetingVenueID", venue.MeetingVenueID);
                    }
                    else
                    {
                        command.CommandText = "PR_MOM_MeetingVenue_Insert";
                    }

                    connection.Open();

                    int noofrows = command.ExecuteNonQuery();
                    if (noofrows > 0)
                    {
                        TempData["successMessage"] = venue.MeetingVenueID > 0 ? "Record updated successfully" : "Record inserted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
            }
            return RedirectToAction("MeetingVenueList");
        }
    }
}
