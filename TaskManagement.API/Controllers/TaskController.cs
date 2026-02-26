using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TaskController(ITaskRepository repo)
    {
        _taskRepository = repo;
    }

    // ✅ Get tasks for logged-in user ONLY
    [HttpGet]
    public async Task<IActionResult> GetMyTasks()
    {
        var userIdClaim = User.FindFirst("UserId");

        if (userIdClaim == null)
            return Unauthorized("Invalid token");

        var userId = int.Parse(userIdClaim.Value);

        var tasks = await _taskRepository.GetAllByUserIdAsync(userId);

        return Ok(tasks);
    }

    // ✅ Create task for logged-in user ONLY
    [HttpPost]
    public async Task<IActionResult> Create(TaskCreateDto dto)
    {
        var userIdClaim = User.FindFirst("UserId");

        if (userIdClaim == null)
            return Unauthorized("Invalid token");

        var userId = int.Parse(userIdClaim.Value);

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            UserId = userId, // ✅ from JWT, not DTO
            CreatedAt = DateTime.UtcNow
        };

        await _taskRepository.AddAsync(task);

        return Ok(new
        {
            message = "Task created successfully"
        });
    }
}