using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LessonController : ControllerBase
{
    private readonly GymdbContext _context;

    public LessonController(GymdbContext context)
    {
        _context = context;
    }

   
    [HttpGet]
    public async Task<IActionResult> GetLessons()
    {
        try
        {
            var lessons = await _context.Lessons
                .Select(l => new LessonDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Trainer = l.Trainer,
                    DurationMinutes = l.DurationMinutes,
                    Level = l.Level,
                    RegTime = l.RegTime
                })
                .ToListAsync();

            return Ok(new
            {
                message = "Órák sikeresen lekérdezve.",
                result = lessons
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba az órák lekérdezésekor: {ex.Message}",
                result = (object?)null
            });
        }
    }


    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetLessonById(Guid id)
    {
        try
        {
            var lesson = await _context.Lessons
                .Where(l => l.Id == id)
                .Select(l => new LessonDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Trainer = l.Trainer,
                    DurationMinutes = l.DurationMinutes,
                    Level = l.Level,
                    RegTime = l.RegTime
                })
                .FirstOrDefaultAsync();

            if (lesson is null)
            {
                return NotFound(new
                {
                    message = "A megadott azonosítóval nem található óra.",
                    result = (object?)null
                });
            }

            return Ok(new
            {
                message = "Óra sikeresen lekérdezve.",
                result = lesson
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba az óra lekérdezésekor: {ex.Message}",
                result = (object?)null
            });
        }
    }

 
    [HttpPost]
    public async Task<IActionResult> CreateLesson([FromBody] CreateLessonDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Trainer))
            {
                return BadRequest(new
                {
                    message = "Az óra neve és az edző megadása kötelező.",
                    result = (object?)null
                });
            }

            var newId = Guid.NewGuid();
            var lesson = new Lesson
            {
                Id = newId,
                Name = dto.Name.Trim(),
                Trainer = dto.Trainer.Trim(),
                DurationMinutes = dto.DurationMinutes,
                Level = dto.Level,
                RegTime = DateTime.Now
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            var createdDto = new LessonDto
            {
                Id = lesson.Id,
                Name = lesson.Name,
                Trainer = lesson.Trainer,
                DurationMinutes = lesson.DurationMinutes,
                Level = lesson.Level,
                RegTime = lesson.RegTime
            };

            return CreatedAtAction(nameof(GetLessonById), new { id = newId }, new
            {
                message = "Óra sikeresen létrehozva.",
                result = createdDto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba az óra létrehozásakor: {ex.Message}",
                result = (object?)null
            });
        }
    }

   
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteLesson(Guid id)
    {
        try
        {
            var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

            if (lesson is null)
            {
                return NotFound(new
                {
                    message = "A törlendő óra nem található.",
                    result = (object?)null
                });
            }

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Óra sikeresen törölve.",
                result = new { id }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba az óra törlésekor: {ex.Message}",
                result = (object?)null
            });
        }
    }
}

