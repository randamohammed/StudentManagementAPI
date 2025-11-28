using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudantAcessesLary;

namespace StudantApi.Controllers
{
    [Route("api/StudantApi")]
    [ApiController]
    public class StudantApi : ControllerBase
    {
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("All", Name = "GetAllStudents")]

        public ActionResult<StudentDTO> GetAllStudant()
        {
            List<StudentDTO> students = StudantBessinesslary.Student.GetAllStudents();

            if (students == null)
            {
                return BadRequest("No Students Found!");
            }
            return Ok(students);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("Passed", Name = "GetPassedStudents")]

        public ActionResult<StudentDTO> GetPassedStudents()
        {
            List<StudentDTO> students = StudantBessinesslary.Student.GetPassedStudents();

            if (students == null)
            {
                return NotFound("No Students Found!");
            }
            return Ok(students);
        }

        [HttpPost(Name = "AddStudent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<StudentDTO> AddStudent(StudentDTO newStudentDTO)
        {
            if (newStudentDTO == null || string.IsNullOrEmpty(newStudentDTO.Name) || newStudentDTO.Age < 0 || newStudentDTO.Grade < 0)
            {
                return BadRequest("Invalid student data.");
            }

            StudantBessinesslary.Student student = new StudantBessinesslary.Student(new StudentDTO(newStudentDTO.Id, newStudentDTO.Name, newStudentDTO.Age, newStudentDTO.Grade));
            student.Save();

            newStudentDTO.Id = student.ID;
            return CreatedAtRoute("GetStudantById", new { id = newStudentDTO.Id }, newStudentDTO);

        }

        [HttpPut("{id}", Name = "UpdateStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]


        public ActionResult<StudentDTO> UpdateStudent(int id, StudentDTO newStudentDTO)
        {

            if (newStudentDTO == null || string.IsNullOrEmpty(newStudentDTO.Name) || newStudentDTO.Age < 0 || newStudentDTO.Grade < 0 || id <= 0)
            {
                return BadRequest("Invalid student data.");
            }

            StudantBessinesslary.Student student = StudantBessinesslary.Student.Find(id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            student.Name = newStudentDTO.Name;
            student.Age = newStudentDTO.Age;
            student.Grade = newStudentDTO.Grade;

            if (student.Save())
                return Ok(student.SDTO);
            else
                return StatusCode(500, new { Message = "Error Server Interal" });
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("AverageGrade", Name = "GetAverageGrade")]

        public double GetAverageGrade()
        {
            double AverageGrade = StudantBessinesslary.Student.GetAverageGrade();

            return AverageGrade;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}", Name = "GetStudantById")]

        public ActionResult<StudentDTO> GetStudantById(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            StudantBessinesslary.Student student = StudantBessinesslary.Student.Find(id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            StudentDTO SDTO = student.SDTO;

            return Ok(SDTO);
        }

        [HttpDelete("{id}", Name = "DeleteStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudent(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (StudantBessinesslary.Student.DeleteStudent(id))

                return Ok($"Student with ID {id} has been deleted.");
            else
                return NotFound($"Student with ID {id} not found. no rows deleted!");
        }

        [HttpPost("UploadImage")]
        public async Task <IActionResult> UploadImage(IFormFile imagefile)
        {
            if(imagefile == null || imagefile.Length ==0)
                return BadRequest("No file uploaded.");

            var uploadDirectory = @"D:\MyUploads";
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imagefile.FileName);
            var filePath = Path.Combine(uploadDirectory, fileName);

            if(!Directory.Exists(uploadDirectory))
            {
                Directory.CreateDirectory(uploadDirectory);
            }

            using (var stream = new FileStream(filePath,FileMode.Create))

            {
                await imagefile.CopyToAsync(stream);
            }

            return Ok(new {filePath});
        }

        [HttpGet("GetImage/{fileName}")]
        public IActionResult GetImage(string fileName)
        {
            var uploadDirectory = @"D:\MyUploads";
            var filePath = Path.Combine(uploadDirectory, fileName);

            if(!System.IO.File.Exists(filePath))
                return NotFound("Image not found.");

            var image =   System.IO.File.OpenRead(filePath);
            var mimeType = GetMimeType(filePath);

            // Return the file with the correct MIME type
            return File(image, mimeType);
        }
        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream",
            };
        }
    }
}
