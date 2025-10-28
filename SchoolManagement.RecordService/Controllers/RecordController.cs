using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.RecordService.Data;
using SchoolManagement.RecordService.Models;
namespace SchoolManagement.RecordService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protect all endpoints
    public class RecordController : ControllerBase
    {
        private readonly RecordDbContext _context;

        public RecordController(RecordDbContext context)
        {
            _context = context;
        }


        // ✅ 1️⃣ GET - Everyone can view (Teacher + Student)
        [HttpGet]
        [Authorize(Roles = "Teacher,Student")]
        public IActionResult GetAllRecords()
        {
            var records = _context.Records.ToList();
            return Ok(records);
        }

        // ✅ 2️⃣ GET by ID - Everyone can view
        [HttpGet("{id}")]
        [Authorize(Roles = "Teacher,Student")]
        public IActionResult GetRecord(int id)
        {
            var record = _context.Records.Find(id);
            if (record == null)
                return NotFound();

            return Ok(record);
        }

        // ✅ 3️⃣ POST - Only Teacher can create
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public IActionResult AddRecord(Record record)
        {
            record.CreatedAt = DateTime.UtcNow;
            record.CreatedBy = User.Identity?.Name ?? "Unknown";

            _context.Records.Add(record);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetRecord), new { id = record.Id }, record);
        }

        // ✅ 4️⃣ PUT - Only Teacher can update
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public IActionResult UpdateRecord(int id, Record record)
        {
            var existing = _context.Records.Find(id);
            if (existing == null) return NotFound();

            existing.StudentName = record.StudentName;
            existing.Subject = record.Subject;
            existing.Score = record.Score;

            _context.SaveChanges();
            return Ok(existing);
        }

        // ✅ 5️⃣ DELETE - Only Teacher can delete
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public IActionResult DeleteRecord(int id)
        {
            var record = _context.Records.Find(id);
            if (record == null) return NotFound();

            _context.Records.Remove(record);
            _context.SaveChanges();
            return NoContent();
        }
    }
}