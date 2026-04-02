using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM.Models;
using ClosedXML.Excel;
using System.IO;

namespace MOM.Controllers
{
    public class DepartmentController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        [HttpGet]
        public IActionResult DepartmentList()
        {
            List<DepartmentModel> list = GetDepartments(null);
            return View(list);
        }

        [HttpPost]
        public IActionResult DepartmentList(IFormCollection formData)
        {
            string searchText = formData["SearchText"].ToString();

            if (string.IsNullOrWhiteSpace(searchText))
                searchText = null;

            ViewBag.SearchText = searchText;

            List<DepartmentModel> list = GetDepartments(searchText);
            return View(list);
        }

        private List<DepartmentModel> GetDepartments(string searchText)
        {
            List<DepartmentModel> departmentlist = new List<DepartmentModel>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = connection.CreateCommand();
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.CommandText = "PR_MOM_Department_SelectAll";

                if (searchText != null)
                    command.Parameters.AddWithValue("@SearchText", searchText);
                else
                    command.Parameters.AddWithValue("@SearchText", DBNull.Value);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    DepartmentModel department = new DepartmentModel();

                    department.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    department.DepartmentName = reader["DepartmentName"].ToString();
                    department.DepartmentCode = reader["DepartmentCode"]?.ToString();
                    department.Description = reader["Description"]?.ToString();
                    department.Created = Convert.ToDateTime(reader["Created"]);
                    department.Modified = Convert.ToDateTime(reader["Modified"]);

                    departmentlist.Add(department);
                }
            }

            return departmentlist;
        }

        #region Export Departments to Excel
        public IActionResult ExportDepartmentsToExcel(string searchText)
        {
            var list = GetDepartments(searchText);
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Departments");
                var currentRow = 1;

                // Headers
                worksheet.Cell(currentRow, 1).Value = "Department Name";
                worksheet.Cell(currentRow, 2).Value = "Department Code";
                worksheet.Cell(currentRow, 3).Value = "Description";
                worksheet.Cell(currentRow, 4).Value = "Created Date";
                worksheet.Cell(currentRow, 5).Value = "Modified Date";

                // Styling headers
                var headerRange = worksheet.Range(currentRow, 1, currentRow, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.BabyBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                // Data
                foreach (var item in list)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.DepartmentName;
                    worksheet.Cell(currentRow, 2).Value = item.DepartmentCode;
                    worksheet.Cell(currentRow, 3).Value = item.Description;
                    worksheet.Cell(currentRow, 4).Value = item.Created?.ToString("g");
                    worksheet.Cell(currentRow, 5).Value = item.Modified?.ToString("g");
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Departments_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
                }
            }
        }
        #endregion

        [HttpGet]
        public IActionResult DepartmentAddEdit(int? DepartmentId)
        {
            if (DepartmentId != null)
            {
                DepartmentModel department = new DepartmentModel();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //Create command
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Department_SelectByPK";
                    command.Parameters.AddWithValue("@DepartmentId", DepartmentId);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            department.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            department.DepartmentName = reader["DepartmentName"].ToString();
                            department.DepartmentCode = reader["DepartmentCode"]?.ToString();
                            department.Description = reader["Description"]?.ToString();
                        }
                    }
                }
                return View("DepartmentAddEdit", department);
            }
            return View("DepartmentAddEdit", new DepartmentModel());
        }

        public IActionResult DepartmentDelete(int DepartmentId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //Create command
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Department_Delete";
                    command.Parameters.AddWithValue("@DepartmentId", DepartmentId);

                    connection.Open();

                    int noofrows = command.ExecuteNonQuery();
                    if (noofrows > 0)
                    {
                        TempData["deleteMessage"] = "Record Deleted";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("DepartmentList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult saveDepartment(DepartmentModel department)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                        .SelectMany(v => v.Errors)
                                        .Select(e => e.ErrorMessage));
                TempData["ErrorMessage"] = "Validation failed: " + errors;
                return View("DepartmentAddEdit", department);
            }

            try
            {

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //Create command
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
                    command.Parameters.AddWithValue("@DepartmentCode", string.IsNullOrEmpty(department.DepartmentCode) ? DBNull.Value : department.DepartmentCode);
                    command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(department.Description) ? DBNull.Value : department.Description);

                    if (department.DepartmentID > 0)
                    {
                        command.CommandText = "PR_MOM_Department_Update";
                        command.Parameters.AddWithValue("@DepartmentID", department.DepartmentID);
                    }
                    else
                    {
                        command.CommandText = "PR_MOM_Department_Insert";
                    }

                    connection.Open();

                    int noofrows = command.ExecuteNonQuery();
                    if (noofrows > 0)
                    {
                        TempData["successMessage"] = department.DepartmentID > 0 ? "Record updated" : "Record inserted";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("DepartmentList");
        }
    }
}