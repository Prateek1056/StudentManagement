using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.API.DTOs;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var students = _studentService.GetAll();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var student = _studentService.GetById(id);

        if (student == null)
        return NotFound();

        return Ok(student);
    }

    [HttpPost]
    public IActionResult Create(CreateStudentDto dto)
    {
        var student = _studentService.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new {id = student.Id},
            student
        );
    }

    [HttpPost("{id:int}")]
    public IActionResult Update(int id , UpdateStudentDto dto)
    {
        var isUpdated = _studentService.Update(id, dto);

        if(!isUpdated)
        return NotFound();

    return Ok("Student Updated Successfully");
    }
}