using System.Data;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.BLL
{
    public class AttendanceService
    {
        AttendanceDAL dal = new AttendanceDAL();

        public void Mark(Attendance a) => dal.MarkAttendance(a);
        public DataTable GetAll() => dal.GetAttendance();
    }
}
