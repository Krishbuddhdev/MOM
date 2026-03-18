using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM.Models;

namespace MOM.Controllers
{
    public class StaffController : Controller
    {
        #region Connection String

        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        #endregion


        #region Staff List

        public IActionResult StaffList()
        {
            List<StaffModel> stafflist = new List<StaffModel>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Staff_SelectAll";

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
                            // Note: PR_MOM_Staff_SelectAll does not return Remarks or DepartmentID
                        };

                        stafflist.Add(staff);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading staff list: " + ex.Message;
            }

            return View(stafflist);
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
