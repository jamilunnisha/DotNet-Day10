using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    [HttpGet]
    [HttpGet("details")]
public object GetStudentDetails()
{
    return new
    {
        Id = 1,
        Name = "Nisha",
        Course = ".NET"
    };
}
[HttpPost]
public string AddStudent(string name)
{
    return "Student " + name + " added successfully";
}
        public string GetStudent()
    {
        return "Student API Working";
    }
}