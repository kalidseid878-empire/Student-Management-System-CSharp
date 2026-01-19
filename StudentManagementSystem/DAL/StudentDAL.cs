using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.DAL
{
    public class StudentDAL
    {
        // Add student
        public void AddStudent(Student s)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.Students (FullName, Gender, Age, Department) VALUES (@n,@g,@a,@d)", con);

                    cmd.Parameters.AddWithValue("@n", s.FullName);
                    cmd.Parameters.AddWithValue("@g", s.Gender);
                    cmd.Parameters.AddWithValue("@a", s.Age);
                    cmd.Parameters.AddWithValue("@d", s.Department);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding student: " + ex.Message);
            }
        }

        // Get all students
        public DataTable GetStudents()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM dbo.Students", con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching students: " + ex.Message);
            }

            return dt;
        }

        // Update student
        public void UpdateStudent(Student s)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.Students SET FullName=@n, Gender=@g, Age=@a, Department=@d WHERE StudentId=@id", con);

                    cmd.Parameters.AddWithValue("@id", s.StudentId);
                    cmd.Parameters.AddWithValue("@n", s.FullName);
                    cmd.Parameters.AddWithValue("@g", s.Gender);
                    cmd.Parameters.AddWithValue("@a", s.Age);
                    cmd.Parameters.AddWithValue("@d", s.Department);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message);
            }
        }

        // Delete student
        public void DeleteStudent(int id)
        {
            try
            {
                using (SqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM dbo.Students WHERE StudentId=@id", con);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student: " + ex.Message);
            }
        }
    }
}
