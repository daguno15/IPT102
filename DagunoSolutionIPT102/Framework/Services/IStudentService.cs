using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetStudents();
        IEnumerable<Student> SearchStudents(string keyword);
        void CreateStudent(Student student);
        void EditStudent(Student student);
        void RemoveStudent(int id);
    }
}
