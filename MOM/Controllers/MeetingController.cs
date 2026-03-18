using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM.Models;
using System.Data;

namespace MOM.Controllers
{
    public class MeetingController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        public IActionResult MeetingList()
        {
            List<MeetingsModel> meetingList = new List<MeetingsModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_Meetings_SelectAll";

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

            return View(meetingList);
        }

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
