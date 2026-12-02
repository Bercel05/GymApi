using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MemberLessonController : ControllerBase
{
    private readonly GymdbContext _context;

    public MemberLessonController(GymdbContext context)
    {
        _context = context;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAllAssignments()
    {
        try
        {
            var assignments = await _context.Members
                .SelectMany(m => m.Lessons.Select(l => new MemberLessonDto
                {
                    MemberId = m.Id,
                    LessonId = l.Id
                }))
                .ToListAsync();

            return Ok(new
            {
                message = "Hozzárendelések sikeresen lekérdezve.",
                result = assignments
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba a hozzárendelések lekérdezésekor: {ex.Message}",
                result = (object?)null
            });
        }
    }

   
    [HttpPost]
    public async Task<IActionResult> AssignMemberToLesson([FromBody] MemberLessonDto dto)
    {
        try
        {
            if (dto.MemberId == Guid.Empty || dto.LessonId == Guid.Empty)
            {
                return BadRequest(new
                {
                    message = "Érvényes MemberId és LessonId megadása kötelező.",
                    result = (object?)null
                });
            }

            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

            if (member is null)
            {
                return NotFound(new
                {
                    message = "A megadott azonosítóval nem található tag.",
                    result = (object?)null
                });
            }

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

            if (lesson is null)
            {
                return NotFound(new
                {
                    message = "A megadott azonosítóval nem található óra.",
                    result = (object?)null
                });
            }

            if (member.Lessons.Any(l => l.Id == dto.LessonId))
            {
                return Conflict(new
                {
                    message = "Ez a tag már hozzá van rendelve ehhez az órához.",
                    result = (object?)null
                });
            }

            member.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tag sikeresen hozzárendelve az órához.",
                result = dto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba a hozzárendelés mentésekor: {ex.Message}",
                result = (object?)null
            });
        }
    }

   
    [HttpDelete]
    public async Task<IActionResult> RemoveMemberFromLesson([FromBody] MemberLessonDto dto)
    {
        try
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

            if (member is null)
            {
                return NotFound(new
                {
                    message = "A megadott tag–óra hozzárendelés nem található.",
                    result = (object?)null
                });
            }

            var lesson = member.Lessons.FirstOrDefault(l => l.Id == dto.LessonId);
            if (lesson is null)
            {
                return NotFound(new
                {
                    message = "A megadott tag–óra hozzárendelés nem található.",
                    result = (object?)null
                });
            }

            member.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tag sikeresen eltávolítva az óráról.",
                result = dto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = $"Hiba a hozzárendelés törlésekor: {ex.Message}",
                result = (object?)null
            });
        }
    }
}

