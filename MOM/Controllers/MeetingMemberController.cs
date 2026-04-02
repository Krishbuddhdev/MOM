using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM.Models;
using System.Data;
using ClosedXML.Excel;
using System.IO;

namespace MOM.Controllers
{
    public class MeetingMemberController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        #region List
        [HttpGet]
        public IActionResult MeetingMembersList()
        {
            List<MeetingMemberModel> list = GetMeetingMembersList(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingMembersList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingMemberModel> list = GetMeetingMembersList(searchText);
            return View(list);
        }

        private List<MeetingMemberModel> GetMeetingMembersList(string searchText)
        {
            List<MeetingMemberModel> list = new List<MeetingMemberModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingMember_SelectAll";

                    if (searchText != null)
                        command.Parameters.AddWithValue("@SearchText", searchText);
                    else
                        command.Parameters.AddWithValue("@SearchText", DBNull.Value);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new MeetingMemberModel
                        {
                            MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]),
                            IsPresent = Convert.ToBoolean(reader["IsPresent"]),
                            Remarks = reader["Remarks"]?.ToString(),
                            StaffName = reader["StaffName"]?.ToString(),
                            MeetingDate = Convert.ToDateTime(reader["MeetingDate"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading members: " + ex.Message;
            }
            return list;
        }
        #endregion

        #region Add/Edit
        [HttpGet]
        public IActionResult MeetingMembersAddEdit(int? MeetingMemberID)
        {
            LoadDropdowns();
            if (MeetingMemberID != null)
            {
                MeetingMemberModel model = new MeetingMemberModel();
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlCommand command = connection.CreateCommand();
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "PR_MOM_MeetingMember_SelectByPK";
                        command.Parameters.AddWithValue("@MeetingMemberID", MeetingMemberID);
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            model.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                            model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                            model.StaffID = Convert.ToInt32(reader["StaffID"]);
                            model.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                            model.Remarks = reader["Remarks"]?.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error loading member for edit: " + ex.Message;
                }
                return View(model);
            }
            return View(new MeetingMemberModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MeetingMembersSave(MeetingMemberModel model)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                    command.Parameters.AddWithValue("@StaffID", model.StaffID);
                    command.Parameters.AddWithValue("@IsPresent", model.IsPresent);
                    command.Parameters.AddWithValue("@Remarks", (object)model.Remarks ?? DBNull.Value);

                    if (model.MeetingMemberID > 0)
                    {
                        command.CommandText = "PR_MOM_MeetingMember_Update";
                        command.Parameters.AddWithValue("@MeetingMemberID", model.MeetingMemberID);
                    }
                    else
                    {
                        command.CommandText = "PR_MOM_MeetingMember_Insert";
                    }

                    connection.Open();
                    int rows = command.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        TempData["SuccessMessage"] = model.MeetingMemberID > 0 ? "Member updated successfully!" : "Member added successfully!";
                        return RedirectToAction("MeetingMembersList");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving member: " + ex.Message;
            }
            LoadDropdowns();
            return View("MeetingMembersAddEdit", model);
        }
        #endregion

        #region Delete
        public IActionResult MeetingMembersDelete(int MeetingMemberID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingMember_Delete";
                    command.Parameters.AddWithValue("@MeetingMemberID", MeetingMemberID);
                    connection.Open();
                    int rows = command.ExecuteNonQuery();
                    if (rows > 0)
                        TempData["deleteMessage"] = "meeting member deleted";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting member: " + ex.Message;
            }
            return RedirectToAction("MeetingMembersList");
        }
        #endregion

        #region Export to Excel
        public IActionResult ExportMeetingMembersToExcel(string searchText)
        {
            var list = GetMeetingMembersList(searchText);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Meeting Members");
                var currentRow = 1;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Staff Member";
                worksheet.Cell(currentRow, 2).Value = "Meeting Date";
                worksheet.Cell(currentRow, 3).Value = "Status";
                worksheet.Cell(currentRow, 4).Value = "Remarks";

                // Styling headers
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 4);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.BabyBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                // Data
                foreach (var item in list)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.StaffName;
                    worksheet.Cell(currentRow, 2).Value = item.MeetingDate?.ToString("g");
                    worksheet.Cell(currentRow, 3).Value = item.IsPresent ? "Present" : "Absent";
                    worksheet.Cell(currentRow, 4).Value = item.Remarks;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MeetingMembers_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }
        #endregion

        #region Helpers
        private void LoadDropdowns()
        {
            ViewBag.StaffList = GetStaffList();
            ViewBag.MeetingList = GetMeetingList();
        }

        private List<SelectListItem> GetStaffList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectAll", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new SelectListItem { Text = reader["StaffName"].ToString(), Value = reader["StaffID"].ToString() });
                }
            }
            return list;
        }

        private List<SelectListItem> GetMeetingList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectAll", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // PR_MOM_Meetings_SelectAll returns: MeetingID, MeetingDate, MeetingTypeName, MeetingVenueName, DepartmentName, Created
                    var date = Convert.ToDateTime(reader["MeetingDate"]).ToString("g");
                    var type = reader["MeetingTypeName"].ToString();
                    list.Add(new SelectListItem { 
                        Text = $"{date} - {type}", 
                        Value = reader["MeetingID"].ToString() 
                    });
                }
            }
            return list;
        }
        #endregion
    }
}
