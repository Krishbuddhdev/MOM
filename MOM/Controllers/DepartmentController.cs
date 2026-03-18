using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM.Models;

namespace MOM.Controllers
{
    public class DepartmentController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        public IActionResult DepartmentList()
        {
            List<DepartmentModel> departmentlist = new List<DepartmentModel>();
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                //Create command
                SqlCommand command = connection.CreateCommand();
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.CommandText = "PR_MOM_Department_SelectAll";

                //Open connection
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

            return View(departmentlist);
        }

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