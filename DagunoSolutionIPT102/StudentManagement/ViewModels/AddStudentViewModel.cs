using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using StudentManagement.Commands;

namespace StudentManagement.ViewModels
{
    public class AddStudentViewModel : BaseViewModel
    {
        private readonly IStudentService _service;
        private readonly MainViewModel _main;

        public string StudentId { get; set; }
        public string FullName { get; set; }
        public string Course { get; set; }
        public int YearLevel { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddStudentViewModel(IStudentService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var student = new Student
            {
                StudentId = StudentId,
                FullName = FullName,
                Course = Course,
                YearLevel = YearLevel
            };

            _service.CreateStudent(student);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}