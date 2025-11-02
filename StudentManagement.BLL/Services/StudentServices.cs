using StudentManagement.DAL.Repository;
using StudentManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.BLL.Services
{
    public class StudentServices
    {
        private readonly StudentRepository _studentRepository;

        

        public StudentServices(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _studentRepository.GetAll();
        }

        public void AddStudent(Student student)
        {
            _studentRepository.Add(student);
        }
    }
}
