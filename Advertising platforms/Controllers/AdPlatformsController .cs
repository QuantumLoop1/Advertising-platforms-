using Microsoft.AspNetCore.Mvc;

namespace Advertising_platforms.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdPlatformsController : ControllerBase
    {
        private readonly IAdPlatformRepository _repository;
        private readonly IAdPlatformService _service;

        public AdPlatformsController(IAdPlatformRepository repository, IAdPlatformService service)
        {
            _repository = repository;
            _service = service;
        }

        [HttpPost("upload")]
        public IActionResult Upload([FromBody] string fileContent)
        {
            if (string.IsNullOrWhiteSpace(fileContent))
            {
                return BadRequest(new { error = "Файл пустой или отсутствует" });
            }

            var lines = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var platforms = _service.ParseAdPlatformFile(lines);
            _repository.ClearAll();
            _repository.SaveAll(platforms);

            return Ok(new { message = "Файл загружен", count = platforms.Count });
        }

        [HttpGet("platforms")]
        public IActionResult GetPlatforms([FromQuery] string location)
        {
            var result = _repository.GetAll()
                .Where(p => p.Locations.Any(loc => location.StartsWith(loc)))
                .ToList();

            return Ok(new { location, platforms = result });
        }
    }


}
