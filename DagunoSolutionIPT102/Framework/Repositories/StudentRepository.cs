using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Student>(
                "GetAllStudents",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Student> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Student>(
                "SearchStudents",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Student student)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddStudent",
                new
                {
                    student.StudentId,
                    student.FullName,
                    student.Course,
                    student.YearLevel
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Student student)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateStudent",
                student,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteStudent",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}