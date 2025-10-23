using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ToDoApp.Models;

namespace ToDoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskTBLsController : ControllerBase
    {
        private readonly string _connectionString;
        //Old constructor using DI 
        //public TaskTBLsController(IConfiguration configuration)
        //{
        //    _connectionString = configuration.GetConnectionString("TaskToDoDatabase") ?? throw new InvalidOperationException("ConnectionString 'TaskToDoDatabase' Not Found.");
        //}
        public TaskTBLsController()
        {
            try
            {
                //get connection string from appsettings.json manually:
                var builder = new ConfigurationBuilder()
                    .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json");
                var configuration = builder.Build();
                _connectionString = configuration.GetConnectionString("TaskToDoDatabase")
                                    ?? throw new InvalidOperationException("Connection string 'TaskToDoDatabase' not found.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to get connection string.", ex);
            }
        }

        [HttpPost("GetTaskByID")]
        public async Task<ActionResult<ViewToDoTasks>> GetTaskByID(int TaskID)
        {
            try
            {
                var tasks = new List<ViewToDoTasks>();
                await using var connection = new SqlConnection(_connectionString);
                await using var command = new SqlCommand("GetTaskByID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TaskID", TaskID);
                await connection.OpenAsync();
                await using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    tasks.Add(new ViewToDoTasks
                    {
                        TaskID = reader.GetInt32(reader.GetOrdinal("TaskID")),
                        TaskName = reader.GetString(reader.GetOrdinal("TaskName")),
                        TaskDueDate = reader.GetDateTime(reader.GetOrdinal("TaskDueDate")),
                    });
                }
                else
                {
                    return NotFound($"Task with ID {TaskID} not found.");
                }
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("CreateTask")]
        public async Task<IActionResult> CreateList(int ListID, string TaskName, DateTime TaskDueDate)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("InsertTask", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ListID", ListID);
                cmd.Parameters.AddWithValue("@TaskName", TaskName ?? string.Empty);
                cmd.Parameters.AddWithValue("@TaskDueDate", TaskDueDate);
                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                connection.Close();
                return Ok(new { message = "Task added successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //[HttpPost("CreateTask")]
        //public async Task<IActionResult> CreateList([FromBody] TaskTBL tasks)
        //{
        //    using (var connection = new SqlConnection(_connectionString))
        //    {
        //        await connection.OpenAsync();
        //        using (var cmd = new SqlCommand("InsertTask", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@TaskName", tasks.TaskName ?? string.Empty);
        //            cmd.Parameters.AddWithValue("@TaskDueDate", tasks.TaskDueDate);
        //            await cmd.ExecuteNonQueryAsync();
        //        }
        //    }
        //    return Ok(new { message = $"Tasks with TaskID: {tasks.TaskID} inserted successfully." });
        //}

        //[HttpPost("UpdateTaskName")]
        //public async Task<IActionResult> UpdateTaskName(int TaskID, string NewTaskName)
        //{
        //    using var connection = new SqlConnection(_connectionString);
        //    using var cmd = new SqlCommand("UpdateTaskName", connection);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@TaskID", TaskID);
        //    cmd.Parameters.AddWithValue("@TaskName", NewTaskName ?? string.Empty);
        //    await connection.OpenAsync();
        //    await cmd.ExecuteNonQueryAsync();
        //    connection.Close();
        //    return Ok(new { message = "Task Name changed successfully." });
        //}

        [HttpPost("DeleteTask")]
        public async Task<IActionResult> DeleteTask(int TaskID)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand("DeleteTask", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TaskID", TaskID);
                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected == 0)
                    {
                        return NotFound($"Task with ID {TaskID} not found.");
                    }
                    connection.Close();
                }
                return Ok(new { message = $"Task with ID {TaskID} deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // By ListID
        //[HttpPost("GetTaskData/ByListID")]
        //public async Task<IActionResult> GetTaskData(int ListID)
        //{
        //    var tasks = new List<TaskTBL>();
        //    await using (var connection = new SqlConnection(_connectionString))
        //    await using (var command = new SqlCommand("GetTaskData", connection))
        //    {
        //        command.CommandType = CommandType.StoredProcedure;
        //        command.Parameters.AddWithValue("@ListID", ListID);
        //        await connection.OpenAsync();
        //        await using var reader = await command.ExecuteReaderAsync();
        //        while (await reader.ReadAsync())
        //        {
        //            var t = new TaskTBL
        //            {
        //                TaskID = reader.GetInt32(reader.GetOrdinal("TaskID")),
        //                TaskName = reader.GetString(reader.GetOrdinal("TaskName")),
        //                TaskDueDate = reader.GetDateTime(reader.GetOrdinal("TaskDueDate")),
        //            };
        //            tasks.Add(t);
        //        }
        //        var taskData = new List<object>();
        //        foreach (var task in tasks)
        //        {
        //            taskData.Add(new { task.TaskID, task.TaskName });
        //        }
        //        return Ok(taskData);
        //    }
        //}
    }
}
