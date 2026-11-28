using StudentManagement.API.DTOs;
using StudentManagement.API.Models;


namespace StudentManagement.API.Interfaces;

public interface IStudentService
{
    List<Student>GetAll();

    Student? GetById(int id);

    Student Create(StudentDto dto);
}