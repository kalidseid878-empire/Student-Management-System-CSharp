using System.Data;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.BLL
{
    public class StudentService
    {
        private StudentDAL dal = new StudentDAL();

        public void Add(Student s) => dal.AddStudent(s);

        public DataTable GetAll() => dal.GetStudents();

        public void Update(Student s) => dal.UpdateStudent(s);

        public void Delete(int id) => dal.DeleteStudent(id);
    }
}
