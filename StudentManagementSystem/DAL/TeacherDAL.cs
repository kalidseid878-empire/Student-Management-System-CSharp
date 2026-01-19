using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.DAL
{
    public class TeacherDAL
    {
        // Add Teacher
        public void AddTeacher(Teacher t)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string query = "INSERT INTO dbo.Teacher (FullName, Gender, Department, Phone) " +
                                   "VALUES (@n, @g, @d, @p)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = t.FullName;
                        cmd.Parameters.Add("@g", SqlDbType.NVarChar, 10).Value = t.Gender;
                        cmd.Parameters.Add("@d", SqlDbType.NVarChar, 50).Value = t.Department;
                        cmd.Parameters.Add("@p", SqlDbType.NVarChar, 20).Value = t.Phone;

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Teacher added successfully!");
                        else
                            MessageBox.Show("Failed to add teacher.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding teacher: " + ex.Message);
            }
        }

        // Get Teachers
        public DataTable GetTeachers()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Teacher", con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching teachers: " + ex.Message);
            }

            return dt;
        }

        // Update Teacher
        public void UpdateTeacher(Teacher t)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string query = "UPDATE dbo.Teacher SET FullName=@n, Gender=@g, Department=@d, Phone=@p " +
                                   "WHERE TeacherId=@id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = t.TeacherId;
                        cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = t.FullName;
                        cmd.Parameters.Add("@g", SqlDbType.NVarChar, 10).Value = t.Gender;
                        cmd.Parameters.Add("@d", SqlDbType.NVarChar, 50).Value = t.Department;
                        cmd.Parameters.Add("@p", SqlDbType.NVarChar, 20).Value = t.Phone;

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Teacher updated successfully!");
                        else
                            MessageBox.Show("Update failed. Check TeacherId.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating teacher: " + ex.Message);
            }
        }

        // Delete Teacher
        public void DeleteTeacher(int id)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string query = "DELETE FROM dbo.Teacher WHERE TeacherId=@id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Teacher deleted successfully!");
                        else
                            MessageBox.Show("Delete failed. Check TeacherId.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting teacher: " + ex.Message);
            }
        }
    }
}
