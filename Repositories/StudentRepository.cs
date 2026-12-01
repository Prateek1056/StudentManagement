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

    public bool Update(int id , Student student)
    {
        var existingStudent = _students.FirstOrDefault(s => s.Id == id);

        if (existingStudent == null)
            return false;

        existingStudent.Name = student.Name;
        existingStudent.Email = student.Email;
        existingStudent.Age = student.Age;
        existingStudent.Course = student.Course;
        existingStudent.IsActive = student.IsActive;

        return true;
    }
}