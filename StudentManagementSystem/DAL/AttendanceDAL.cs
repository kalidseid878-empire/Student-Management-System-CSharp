using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.DAL
{
    public class AttendanceDAL
    {
        // Mark attendance (Add)
        public void MarkAttendance(Attendance a)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.Attendance (StudentId, AttendanceDate, Status) VALUES (@s,@d,@st)", con);

                    cmd.Parameters.AddWithValue("@s", a.StudentId);
                    cmd.Parameters.AddWithValue("@d", a.AttendanceDate);
                    cmd.Parameters.AddWithValue("@st", a.Status);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Attendance recorded successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error marking attendance: " + ex.Message);
            }
        }

        // Get all attendance records with student names
        public DataTable GetAttendance()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    string query = @"SELECT A.AttendanceId, S.FullName, A.AttendanceDate, A.Status
                                     FROM dbo.Attendance A
                                     JOIN dbo.Students S ON A.StudentId = S.StudentId";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching attendance: " + ex.Message);
            }
            return dt;
        }

        // Optional: Update attendance
        public void UpdateAttendance(Attendance a)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.Attendance SET StudentId=@s, AttendanceDate=@d, Status=@st WHERE AttendanceId=@id", con);

                    cmd.Parameters.AddWithValue("@id", a.AttendanceId);
                    cmd.Parameters.AddWithValue("@s", a.StudentId);
                    cmd.Parameters.AddWithValue("@d", a.AttendanceDate);
                    cmd.Parameters.AddWithValue("@st", a.Status);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Attendance updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating attendance: " + ex.Message);
            }
        }

        // Optional: Delete attendance
        public void DeleteAttendance(int id)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM dbo.Attendance WHERE AttendanceId=@id", con);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Attendance deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting attendance: " + ex.Message);
            }
        }
    }
}
