using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM.Models;
using System.Data;

namespace MOM.Controllers
{
    public class MeetingVenueController : Controller
    {
        private string connectionString = "Data Source=LAPTOP-6H78R4HF\\SQLEXPRESS;Initial Catalog=MOM;Integrated Security=True;TrustServerCertificate=True";

        public IActionResult MeetingVenueList()
        {
            List<MeetingVenueModel> venuelist = new List<MeetingVenueModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MOM_MeetingVenue_SelectAll";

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

            return View(venuelist);
        }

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
