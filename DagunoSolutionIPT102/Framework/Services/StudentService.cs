using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System.Collections.Generic;

namespace Framework.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Student> GetStudents()
            => _repository.GetAll();

        public IEnumerable<Student> SearchStudents(string keyword)
            => _repository.Search(keyword);

        public void CreateStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.StudentId))
                throw new System.Exception("Student ID is required");

            _repository.Add(student);
        }

        public void EditStudent(Student student)
            => _repository.Update(student);

        public void RemoveStudent(int id)
            => _repository.Delete(id);
    }
}