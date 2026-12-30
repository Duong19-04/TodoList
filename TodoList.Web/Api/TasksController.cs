using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.DTOs;

namespace TodoList.Web.Api
{
    [Authorize]
    public class TasksController(ITaskService taskService) : BaseApiController
    {
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdue()
        {
            var result = await taskService.GetOverdueAsync(GetUserId());
            return Ok(result);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await taskService.DeleteAsync(GetUserId(), id);
            return NoContent();
        }
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateTaskStatusRequest request)
        {
            var result = await taskService.UpdateStatusAsync(GetUserId(), id, request);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] TaskQuery query)
        {
            var result = await taskService.GetListAsync(GetUserId(), query);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest request)
        {
            var result = await taskService.CreateAsync(GetUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await taskService.GetByIdAsync(GetUserId(), id);
            return Ok(result);
        }
    }
}