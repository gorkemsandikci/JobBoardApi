using Microsoft.AspNetCore.Mvc;
using Infrastructure.Data;
using Domain.Entities;
using Application;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/jobs
        [HttpGet]
        public IActionResult GetAll()
        {
            var jobs = _context.Jobs.ToList();
            return Ok(jobs);
        }

        // POST: api/jobs
        [HttpPost]
        public IActionResult Create(CreateJobDto dto)
        {
            var job = new Job
            {
                Title = dto.Title,
                Description = dto.Description,
                Location = dto.Location,
                Type = dto.Type,
                CompanyId = dto.CompanyId,
            };

            _context.Jobs.Add(job);
            _context.SaveChanges();
            return Ok(job);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var job = _context.Jobs.FirstOrDefault(x => x.Id == id);

            if (job == null)
                return NotFound();

            return Ok(job);
        }
    }
}