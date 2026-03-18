using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM.Models;

namespace MOM.Controllers
{
    public class MeetingTypeController : Controller
    {
        private const string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        public IActionResult MeetingTypeList()
        {
            List<MeetingTypeModel> meetingTypelist = new List<MeetingTypeModel>();
            
            try 
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    //Create command
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingType_SelectAll";

                    //Open connection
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

            return View(meetingTypelist);
        }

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
