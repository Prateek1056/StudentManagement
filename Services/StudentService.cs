using StudentManagement.API.DTOs;
using StudentManagement.API.Models;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public List<Student> GetAll()
    {
        return _studentRepository.GetAll();
    }

    public Student? GetById(int id)
    {
        return _studentRepository.GetById(id);
    }

    public Student Create(StudentDto dto)
    {
        var student = new Student
        {
            Id = _studentRepository.GetAll().Count+1,
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            Course = dto.Course,
            IsActive = true
        };


        return _studentRepository.Add(student);
    }
}
