using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM.Models;
using ClosedXML.Excel;
using System.IO;

namespace MOM.Controllers
{
    public class StaffController : Controller
    {
        #region Connection String

        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        #endregion


        #region Staff List

        [HttpGet]
        public IActionResult StaffList()
        {
            List<StaffModel> list = GetStaffList(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult StaffList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<StaffModel> list = GetStaffList(searchText);
            return View(list);
        }

        private List<StaffModel> GetStaffList(string searchText)
        {
            List<StaffModel> stafflist = new List<StaffModel>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Staff_SelectAll";

                    if (searchText != null)
                        command.Parameters.AddWithValue("@SearchText", searchText);
                    else
                        command.Parameters.AddWithValue("@SearchText", DBNull.Value);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        StaffModel staff = new StaffModel
                        {
                            StaffID = Convert.ToInt32(reader["StaffID"]),
                            StaffName = reader["StaffName"].ToString(),
                            MobileNo = reader["MobileNo"].ToString(),
                            EmailAddress = reader["EmailAddress"].ToString(),
                            DepartmentName = reader["DepartmentName"].ToString(),
                            Created = Convert.ToDateTime(reader["Created"])
                        };

                        stafflist.Add(staff);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading staff list: " + ex.Message;
            }

            return stafflist;
        }

        #endregion


        #region Export Staff to Excel
        public IActionResult ExportStaffToExcel(string searchText)
        {
            var list = GetStaffList(searchText);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Staff");
                var currentRow = 1;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Staff Name";
                worksheet.Cell(currentRow, 2).Value = "Mobile No";
                worksheet.Cell(currentRow, 3).Value = "Email Address";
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
                    worksheet.Cell(currentRow, 1).Value = item.StaffName;
                    worksheet.Cell(currentRow, 2).Value = item.MobileNo;
                    worksheet.Cell(currentRow, 3).Value = item.EmailAddress;
                    worksheet.Cell(currentRow, 4).Value = item.DepartmentName;
                    worksheet.Cell(currentRow, 5).Value = item.Created.ToString("g");
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Staff_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }
        #endregion

        #region Staff Add / Edit

        public IActionResult StaffAddEdit(int? StaffID)
        {
            ViewBag.DepartmentList = FillDepartmentDropDown();

            if (StaffID != null)
            {
                StaffModel staff = new StaffModel();

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlCommand command = connection.CreateCommand();
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "PR_MOM_Staff_SelectByPK";
                        command.Parameters.AddWithValue("@StaffID", StaffID);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.Read())
                        {
                            staff.StaffID = Convert.ToInt32(reader["StaffID"]);
                            staff.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            staff.StaffName = reader["StaffName"].ToString();
                            staff.MobileNo = reader["MobileNo"].ToString();
                            staff.EmailAddress = reader["EmailAddress"].ToString();
                            staff.Remarks = reader["Remarks"]?.ToString();
                            // Note: PR_MOM_Staff_SelectByPK does not return Password
                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                    return RedirectToAction("StaffList");
                }

                return View("StaffAddEdit", staff);
            }

            return View(new StaffModel());
        }

        #endregion


        #region Staff Delete

        public IActionResult StaffDelete(int staffID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Staff_Delete";
                    command.Parameters.AddWithValue("@StaffID", staffID);

                    connection.Open();
                    int noofrows = command.ExecuteNonQuery();

                    if (noofrows > 0)
                        TempData["deleteMessage"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("StaffList");
        }

        #endregion


        #region Dropdown

        public List<SelectListItem> FillDepartmentDropDown()
        {
            List<SelectListItem> DeptList = new List<SelectListItem>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Department_SelectAll";

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        DeptList.Add(new SelectListItem
                        {
                            Text = reader["DepartmentName"]?.ToString() ?? "",
                            Value = reader["DepartmentID"]?.ToString() ?? ""
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading departments: " + ex.Message;
            }

            return DeptList;
        }

        #endregion


        #region Staff Save

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StaffSave(StaffModel staff)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. Check for Duplicate Mobile
                    SqlCommand cmd = new SqlCommand("PR_MOM_Staff_CheckMobile", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MobileNo", staff.MobileNo);

                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        if (sdr.Read())
                        {
                            int existingID = Convert.ToInt32(sdr["StaffID"]);
                            if (staff.StaffID == 0 || existingID != staff.StaffID)
                            {
                                TempData["ErrorMessage"] = "Mobile number is already registered.";
                                ViewBag.DepartmentList = FillDepartmentDropDown();
                                return View("StaffAddEdit", staff);
                            }
                        }
                    }

                    // 2. Insert or Update
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    
                    command.Parameters.AddWithValue("@DepartmentID", staff.DepartmentID);
                    command.Parameters.AddWithValue("@StaffName", staff.StaffName);
                    command.Parameters.AddWithValue("@MobileNo", staff.MobileNo);
                    command.Parameters.AddWithValue("@EmailAddress", staff.EmailAddress);
                    command.Parameters.AddWithValue("@Remarks", staff.Remarks ?? (object)DBNull.Value);

                    if (staff.StaffID > 0)
                    {
                        command.CommandText = "PR_MOM_Staff_Update";
                        command.Parameters.AddWithValue("@StaffID", staff.StaffID);
                    }
                    else
                    {
                        command.CommandText = "PR_MOM_Staff_Insert";
                    }

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        TempData["successMessage"] = staff.StaffID > 0 ? "Staff updated successfully!" : "Staff added successfully!";
                        return RedirectToAction("StaffList");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "System Error: " + ex.Message;
            }

            ViewBag.DepartmentList = FillDepartmentDropDown();
            return View("StaffAddEdit", staff);
        }

        #endregion
    }
}
