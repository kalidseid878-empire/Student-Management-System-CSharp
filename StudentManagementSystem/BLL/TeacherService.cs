using System.Data;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.BLL
{
    public class TeacherService
    {
        private TeacherDAL dal = new TeacherDAL();

        public void Add(Teacher t) => dal.AddTeacher(t);
        public DataTable GetAll() => dal.GetTeachers();
        public void Update(Teacher t) => dal.UpdateTeacher(t);
        public void Delete(int id) => dal.DeleteTeacher(id);
    }
}
