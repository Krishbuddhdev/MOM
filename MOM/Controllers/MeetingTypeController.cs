using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM.Models;
using ClosedXML.Excel;
using System.IO;

namespace MOM.Controllers
{
    public class MeetingTypeController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        [HttpGet]
        public IActionResult MeetingTypeList()
        {
            List<MeetingTypeModel> list = GetMeetingTypeList(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult MeetingTypeList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<MeetingTypeModel> list = GetMeetingTypeList(searchText);
            return View(list);
        }

        private List<MeetingTypeModel> GetMeetingTypeList(string searchText)
        {
            List<MeetingTypeModel> meetingTypelist = new List<MeetingTypeModel>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingType_SelectAll";

                    if (searchText != null)
                        command.Parameters.AddWithValue("@SearchText", searchText);
                    else
                        command.Parameters.AddWithValue("@SearchText", DBNull.Value);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        MeetingTypeModel meetingType = new MeetingTypeModel();
                        meetingType.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                        meetingType.MeetingTypeName = reader["MeetingTypeName"].ToString();
                        meetingType.Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString();

                        meetingTypelist.Add(meetingType);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading list: " + ex.Message;
            }

            return meetingTypelist;
        }

        #region Export Meeting Types to Excel
        public IActionResult ExportMeetingTypesToExcel(string searchText)
        {
            var list = GetMeetingTypeList(searchText);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Meeting Types");
                var currentRow = 1;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Meeting Type Name";
                worksheet.Cell(currentRow, 2).Value = "Remarks";

                // Styling headers
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 2);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.BabyBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                // Data
                foreach (var item in list)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.MeetingTypeName;
                    worksheet.Cell(currentRow, 2).Value = item.Remarks;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MeetingTypes_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }
        #endregion

        [HttpGet]
        public IActionResult MeetingTypeAddEdit(int? meetingTypeId)
        {
            if (meetingTypeId != null)
            {
                MeetingTypeModel meetingType = new MeetingTypeModel();
                
                try 
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        //Create command
                        SqlCommand command = connection.CreateCommand();
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "PR_MOM_MeetingType_SelectByPK";
                        command.Parameters.AddWithValue("@MeetingTypeId", meetingTypeId);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                meetingType.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                                meetingType.MeetingTypeName = reader["MeetingTypeName"].ToString();
                                meetingType.Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString();
                            }
                        }
                    }
                    return View("MeetingTypeAddEdit", meetingType);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            return View();
        }

        public IActionResult MeetingTypeDelete(int MeetingTypeId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //Create command
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingType_delete";
                    command.Parameters.AddWithValue("@MeetingTypeID", MeetingTypeId);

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
            return RedirectToAction("MeetingTypeList");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveMeetingType(MeetingTypeModel meetingType)
        {
            try
            {

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //Create command
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MeetingTypeName", meetingType.MeetingTypeName);
                    command.Parameters.AddWithValue("@Remarks", (object)meetingType.Remarks ?? DBNull.Value);

                    if (meetingType.MeetingTypeID > 0)
                    {
                        command.CommandText = "PR_MOM_MeetingType_Update";
                        command.Parameters.AddWithValue("@MeetingTypeID", meetingType.MeetingTypeID);
                    }
                    else
                    {
                        command.CommandText = "PR_MOM_MeetingType_Insert";
                    }

                    connection.Open();
                    int noofrows = command.ExecuteNonQuery();
                    if (noofrows > 0)
                    {
                        TempData["successMessage"] = meetingType.MeetingTypeID > 0 ? "Record updated successfully" : "Record inserted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
            }
            return RedirectToAction("MeetingTypeList");
        }
    }
}
