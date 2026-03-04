using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using StudentManagement.Commands;
using System.Collections.ObjectModel;

namespace StudentManagement.ViewModels
{
    public class HomeStudentViewModel : BaseViewModel
    {
        private readonly IStudentService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Student> Students { get; set; }
        public Student SelectedStudent { get; set; }
        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        public HomeStudentViewModel(IStudentService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Students = new ObservableCollection<Student>(_service.GetStudents());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddCommand = new RelayCommand(_ => _main.OpenAddCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchStudents(SearchText);

            Students.Clear();
            foreach (var student in result)
                Students.Add(student);
        }

        private void Delete()
        {
            if (SelectedStudent == null) return;

            _service.RemoveStudent(SelectedStudent.Id);
            Students.Remove(SelectedStudent);
        }

        private void Update()
        {
            if (SelectedStudent == null) return;

            _service.EditStudent(SelectedStudent);
        }
    }
}