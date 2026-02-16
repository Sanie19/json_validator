using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JsonValidatorMvc1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JsonValidationController : ControllerBase
    {
        [HttpPost("validate_json")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ValidateJson(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file found");

            try
            {
                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream);
                var content = await reader.ReadToEndAsync();

                JsonDocument.Parse(content);

                return Ok("Yes");
            }
            catch
            {
                return Ok("No");
            }

        }
    }
    }

