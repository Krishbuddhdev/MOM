using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM.Models;
using System.Data;

namespace MOM.Controllers
{
    public class MeetingMemberController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        #region List
        public IActionResult MeetingMembersList()
        {
            List<MeetingMemberModel> list = new List<MeetingMemberModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingMember_SelectAll";
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new MeetingMemberModel
                        {
                            MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]),
                            // Note: PR_MOM_MeetingMember_SelectAll in SQL doesn't return MeetingID/StaffID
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
            return View(list);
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
