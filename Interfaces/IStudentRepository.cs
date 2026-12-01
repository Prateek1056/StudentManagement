using StudentManagement.API.Models;
namespace StudentManagement.API.Interfaces;

public interface IStudentRepository
{
    List<Student> GetAll();

    Student?GetById(int Id);

    Student Add (Student student);

    bool Update (int id , Student student);
}