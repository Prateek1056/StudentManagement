using StudentManagement.API.Models;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new();

    public List<Student> GetAll()
    {
        return _students;
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(x => x.Id  == id);
    }

    public Student Add (Student student)
    {
        _students.Add(student);
        return student;
    }
}