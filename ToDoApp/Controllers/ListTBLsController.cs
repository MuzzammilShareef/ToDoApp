using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using ToDoApp.Data;
using ToDoApp.Interface;
using ToDoApp.Models;
using ToDoApp.Models.Entities;
using ToDoApp.Services;

namespace ToDoApp.Controllers
{
    [ApiController]
    //[Authorize]
    public class ListTBLsController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly TaskToDoContext _dbContext;
        private readonly IListTBLsService _ListTBLService;


        // Old constructor using DI 
        // public ListTBLsController(IConfiguration configuration)
        // {
        //     _connectionString = configuration.GetConnectionString("TaskToDoDatabase") 
        //                         ?? throw new InvalidOperationException("Connection string 'TaskToDoDatabase' not found.");
        // }

        public ListTBLsController(TaskToDoContext dbContext, IListTBLsService listTBLService)
        {
            try
            {
                _dbContext = dbContext;
                _ListTBLService = listTBLService;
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
                // Handle or rethrow based on your requirements
                throw new InvalidOperationException("Failed to get connection string.", ex);
            }
        }
        //public ListTBLsController(TaskToDoContext dbContext, IListTBLsService listTBLService)
        //{
        //    try
        //    {
        //        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        //        _ListTBLService = listTBLService ?? throw new ArgumentNullException(nameof(listTBLService));

        //        // Getting connection string manually is unnecessary here if you have _dbContext properly configured,
        //        // but if you need it, keep it; else consider removing for clarity.
        //        var builder = new ConfigurationBuilder()
        //            .SetBasePath(System.IO.Directory.GetCurrentDirectory())
        //            .AddJsonFile("appsettings.json");
        //        var configuration = builder.Build();
        //        _connectionString = configuration.GetConnectionString("TaskToDoDatabase")
        //                            ?? throw new InvalidOperationException("Connection string 'TaskToDoDatabase' not found.");
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle or rethrow based on your requirements
        //        throw new InvalidOperationException("Failed to get connection string or inject dependencies.", ex);
        //    }
        //}
                                                                    /*Using Only DB Procedures*/

        //[HttpGet]
        //[Route("api/GetAllList")]
        //public async Task<ActionResult<ViewToDoList>> GetAllList()
        //{
        //    try
        //    {
        //        await using var con = new SqlConnection(_connectionString);
        //        await using var cmd = new SqlCommand("GetAllList", con);
        //        var lists = new List<object>();
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        await con.OpenAsync();
        //        await using var reader = await cmd.ExecuteReaderAsync();

        //        while (await reader.ReadAsync())
        //        {
        //            lists.Add(new
        //            {
        //                ListID = reader.GetInt32(reader.GetOrdinal("ListID")),
        //                ListName = reader.GetString(reader.GetOrdinal("ListName"))
        //            });
        //        }
        //        con.Close();

        //        if (lists.Count == 0)
        //        {
        //            return NotFound("No List Present");
        //        }
        //        return Ok(lists);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        //[HttpGet]
        //[Route("api/GetListByID")]

        //public async Task<ActionResult<ViewToDoList>> GetListByID(int ListID)
        //{
        //    try
        //    {
        //        if (ListID <= 0)
        //        {
        //            return BadRequest("Invalid ListID.");
        //        }
        //        ViewToDoList? todolist = null;
        //        var tasks = new List<ViewToDoTasks>();
        //        using var conn = new SqlConnection(_connectionString);
        //        await conn.OpenAsync();
        //        using (var cmdList = new SqlCommand("GetListByID", conn))
        //        {
        //            cmdList.CommandType = CommandType.StoredProcedure;
        //            cmdList.Parameters.AddWithValue("@ListID", ListID);
        //            using var readerList = await cmdList.ExecuteReaderAsync();
        //            if (await readerList.ReadAsync())
        //            {
        //                todolist = new ViewToDoList
        //                {
        //                    ListID = readerList.GetInt32(readerList.GetOrdinal("ListID")),
        //                    ListName = readerList.GetString(readerList.GetOrdinal("ListName"))
        //                };
        //            }
        //            else
        //            {
        //                return NotFound($"List with ID {ListID} not found.");
        //            }
        //        }
        //        using (var cmdTasks = new SqlCommand("GetTaskData", conn))
        //        {
        //            cmdTasks.CommandType = CommandType.StoredProcedure;
        //            cmdTasks.Parameters.AddWithValue("@ListID", ListID);
        //            using var readerTasks = await cmdTasks.ExecuteReaderAsync();
        //            while (await readerTasks.ReadAsync())
        //            {
        //                tasks.Add(new ViewToDoTasks
        //                {
        //                    TaskID = readerTasks.GetInt32(readerTasks.GetOrdinal("TaskID")),
        //                    TaskName = readerTasks.GetString(readerTasks.GetOrdinal("TaskName")),
        //                    TaskDueDate = readerTasks.GetDateTime(readerTasks.GetOrdinal("TaskDueDate"))
        //                });
        //            }
        //        }
        //        todolist.Tasks = tasks;
        //        return Ok(todolist);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log error as needed
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        //[HttpPost]
        //[Route("api/CreateList")]
        //public async Task<IActionResult> CreateList([FromBody] CreateToDoList todolist)
        //{
        //    if (todolist == null || string.IsNullOrWhiteSpace(todolist.ListName))
        //    {
        //        return BadRequest("List Name Cannot Be Empty");
        //    }

        //    int newListId;
        //    try
        //    {
        //        using var connection = new SqlConnection(_connectionString);
        //        await connection.OpenAsync();

        //        using (var cmd = new SqlCommand("InsertListOnly", connection))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@ListName", todolist.ListName);

        //            var outputIdParam = new SqlParameter("@NewListID", SqlDbType.Int)
        //            {
        //                Direction = ParameterDirection.Output
        //            };
        //            cmd.Parameters.Add(outputIdParam);

        //            await cmd.ExecuteNonQueryAsync();
        //            newListId = (int)outputIdParam.Value;

        //            if (newListId == 0)
        //            {
        //                return BadRequest("List name already exists.");
        //            }
        //        }

        //        if (todolist.Tasks != null)
        //        {
        //            foreach (var task in todolist.Tasks)
        //            {
        //                if (string.IsNullOrWhiteSpace(task.TaskName))
        //                {
        //                    return BadRequest("Task Name Cannot Be Empty");
        //                }

        //                var taskDueDate = task.TaskDueDate;
        //                if (!taskDueDate.HasValue || taskDueDate == default || taskDueDate.Value.Date == DateTime.Today)
        //                {
        //                    taskDueDate = DateTime.Today.AddDays(1);
        //                }

        //                using var cmd = new SqlCommand("InsertTask", connection);
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@TaskName", task.TaskName);
        //                cmd.Parameters.AddWithValue("@TaskDueDate", taskDueDate);
        //                cmd.Parameters.AddWithValue("@ListID", newListId);

        //                try
        //                {
        //                    await cmd.ExecuteNonQueryAsync();
        //                }
        //                catch (Exception ex)
        //                {
        //                    return StatusCode(500, $"TaskName cannot be duplicate: {ex.Message}");
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }

        //    return Ok(new { message = "List and Tasks inserted successfully.", ListID = newListId });
        //}

        //[HttpPost]
        //[Route("api/UpdateList")]
        //public async Task<IActionResult> UpdateList([FromBody] ViewToDoList todolist)
        //{
        //    if (todolist == null)
        //    {
        //        return BadRequest("Invalid Input.");
        //    }
        //    if (string.IsNullOrEmpty(todolist.ListName))
        //    {
        //        return BadRequest("List Name Cannot Be Empty");
        //    }

        //    try
        //    {
        //        using var connection = new SqlConnection(_connectionString);
        //        await connection.OpenAsync();

        //        //
        //        string? currentListName = null;

        //        using (var cmdList = new SqlCommand("GetListByID", connection))
        //        {
        //            cmdList.CommandType = CommandType.StoredProcedure;
        //            cmdList.Parameters.AddWithValue("@ListID", todolist.ListID);
        //            using var readerList = await cmdList.ExecuteReaderAsync();
        //            if (await readerList.ReadAsync())
        //            {
        //                currentListName = readerList.GetString(readerList.GetOrdinal("ListName"));
        //            }
        //            else
        //            {
        //                return NotFound($"List with ID {todolist.ListID} not found.");
        //            }
        //        }


        //        if (!string.Equals(currentListName, todolist.ListName, StringComparison.Ordinal))
        //        {
        //            using var updateListNameCmd = new SqlCommand("UpdateListName", connection);
        //            updateListNameCmd.CommandType = CommandType.StoredProcedure;
        //            updateListNameCmd.Parameters.AddWithValue("@ListID", todolist.ListID);
        //            updateListNameCmd.Parameters.AddWithValue("@ListName", todolist.ListName);
        //            await updateListNameCmd.ExecuteNonQueryAsync();
        //        }


        //        var existingTasks = new Dictionary<int, ViewToDoTasks>();
        //        using (var cmdTasks = new SqlCommand("GetTaskData", connection))
        //        {
        //            cmdTasks.CommandType = CommandType.StoredProcedure;
        //            cmdTasks.Parameters.AddWithValue("@ListID", todolist.ListID);
        //            using var readerTasks = await cmdTasks.ExecuteReaderAsync();
        //            while (await readerTasks.ReadAsync())
        //            {
        //                existingTasks[readerTasks.GetInt32(readerTasks.GetOrdinal("TaskID"))] = new ViewToDoTasks
        //                {
        //                    TaskID = readerTasks.GetInt32(readerTasks.GetOrdinal("TaskID")),
        //                    TaskName = readerTasks.GetString(readerTasks.GetOrdinal("TaskName")),
        //                    TaskDueDate = readerTasks.GetDateTime(readerTasks.GetOrdinal("TaskDueDate"))
        //                };
        //            }
        //        }

        //        var incomingTasks = todolist.Tasks ?? new List<ViewToDoTasks>();


        //        foreach (var dbTask in existingTasks.Values)
        //        {
        //            bool found = false;
        //            foreach (var incTask in incomingTasks)
        //            {

        //                if ((incTask.TaskID == dbTask.TaskID))
        //                {
        //                    found = true;
        //                    break;
        //                }
        //            }
        //            if (!found)
        //            {
        //                using var deleteCmd = new SqlCommand("DeleteTask", connection);
        //                deleteCmd.CommandType = CommandType.StoredProcedure;
        //                deleteCmd.Parameters.AddWithValue("@TaskID", dbTask.TaskID);
        //                await deleteCmd.ExecuteNonQueryAsync();
        //            }
        //        }

        //        foreach (var dbTask in existingTasks.Values)
        //        {
        //            foreach (var incTask in incomingTasks)
        //            {
        //                if ((dbTask.TaskID == incTask.TaskID))
        //                {
        //                    if (dbTask.TaskName != incTask.TaskName || dbTask.TaskDueDate != incTask.TaskDueDate)
        //                    {
        //                        using var updateCmd = new SqlCommand("UpdateTaskData", connection);
        //                        updateCmd.CommandType = CommandType.StoredProcedure;
        //                        updateCmd.Parameters.AddWithValue("@TaskID", dbTask.TaskID);
        //                        updateCmd.Parameters.AddWithValue("@TaskName", incTask.TaskName);
        //                        updateCmd.Parameters.AddWithValue("@TaskDueDate", incTask.TaskDueDate);
        //                        await updateCmd.ExecuteNonQueryAsync();
        //                    }
        //                    break;
        //                }
        //            }
        //        }

        //        foreach (var incTask in incomingTasks)
        //        {
        //            //bool exists = false;
        //            //foreach (var dbTask in existingTasks.Values)
        //            //{
        //            //    if (dbTask.TaskID == incTask.TaskID)
        //            //    {
        //            //        exists = true;
        //            //        break;
        //            //    }
        //            //}
        //            if (incTask.TaskID == null)
        //            {
        //                using var insertCmd = new SqlCommand("InsertTask", connection);
        //                insertCmd.CommandType = CommandType.StoredProcedure;
        //                insertCmd.Parameters.AddWithValue("@TaskName", incTask.TaskName);
        //                insertCmd.Parameters.AddWithValue("@TaskDueDate", incTask.TaskDueDate);
        //                insertCmd.Parameters.AddWithValue("@ListID", todolist.ListID);
        //                await insertCmd.ExecuteNonQueryAsync();
        //            }
        //        }

        //        return Ok(new { message = "List and tasks updated successfully.", todolist.ListID });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        //[HttpPost]
        //[Route("api/DeleteList")]
        //public async Task<IActionResult> DeleteList(int ListID)
        //{
        //    try
        //    {
        //        using (var connection = new SqlConnection(_connectionString))
        //        using (var command = new SqlCommand("DeleteList", connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.Parameters.AddWithValue("@ListID", ListID);
        //            await connection.OpenAsync();
        //            int rowsAffected = await command.ExecuteNonQueryAsync();
        //            if (rowsAffected == 0)
        //            {
        //                return NotFound($"List with ID {ListID} not found.");
        //            }
        //            connection.Close();
        //        }
        //        return Ok(new { message = $"List with ID {ListID} deleted successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        //EF //LINQ

        [HttpGet]
        [Route("api/EF_GetAllList")]
        public async Task<ActionResult<ViewToDoList>> EF_GetAllList()
        {
            try
            {
                //var lists = _dbContext.ListTbls.Where(l => !l.ListIsDeleted)
                //    .Select(l => new {l.ListId, l.ListName, l.ListCreatedOn})
                //    .ToList();

                //if (lists.Count == 0)
                //{
                //    return NotFound("No List Present");
                //}

                //bool haslist = _dbContext.ListTbls.Any(l => !l.ListIsDeleted);

                //if (!haslist)
                //    return NotFound("No List is found");

                //var lists = _dbContext.ListTbls.Where(l => l.ListIsDeleted)
                //    .AsNoTracking()
                //    .Select(l => new { l.ListId, l.ListName, l.ListCreatedOn })
                //    .ToList();

                var lists = await _ListTBLService.FetchAllListsAsync();

                if (lists == null || !lists.Any())
                    return NotFound("No List is found");


                return Ok(lists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("api/EF_GetListByID")]

        public async Task<ActionResult<ViewToDoList>> EF_GetListByID(int? ListID)
        {
            if(ListID <= 0)
            {
                return BadRequest("Invalid ListID.");
            }
            if (!ListID.HasValue)
            {
                return BadRequest("ListID Cannot Be Null.");
            }
            try
            {
                bool exists = await _dbContext.ListTbls.AnyAsync(l => ListID == l.ListId && !l.ListIsDeleted);
                if (!exists)
                {
                    return BadRequest("ListID Not Found.");
                }
                else
                {
                    var list = await _dbContext.ListTbls.Where(l => !l.ListIsDeleted && l.ListId == ListID)
                    .AsNoTracking()
                    .Select(l => new
                    {
                        l.ListId,
                        l.ListName,
                        Tasks = _dbContext.TaskTbls.Where(t => t.ListId == l.ListId && !t.TaskIsDeleted)
                            .Select(t => new { t.TaskId, t.TaskName, t.TaskDueDate })
                            .ToList()
                    })
                    .FirstOrDefaultAsync();

                    if (list == null)
                        return NotFound();

                    return Ok(list);
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("api/EF_CreateList")]
        public async Task<IActionResult> EF_CreateList([FromBody] CreateToDoList todolist)
        {
            if (todolist == null || string.IsNullOrWhiteSpace(todolist.ListName))
            {
                return BadRequest("List Name Cannot Be Empty");
            }
            //if (to)
            //{

            //}

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                bool exists = await _dbContext.ListTbls.AnyAsync(l => l.ListName == todolist.ListName && !l.ListIsDeleted);

                if (exists)
                {
                    return BadRequest("List name already exists.");
                }

                var newList = new ListTbl
                {
                    ListName = todolist.ListName,
                    ListCreatedOn = DateTime.UtcNow,
                    ListIsDeleted = false
                };

                _dbContext.ListTbls.Add(newList);
                await _dbContext.SaveChangesAsync();

                if (todolist.Tasks != null)
                {
                    foreach (var task in todolist.Tasks)
                    {
                        if (string.IsNullOrWhiteSpace(task.TaskName))
                        {
                            return BadRequest("Task Name Cannot Be Empty");
                        }

                        
                        var dueDate = task.TaskDueDate;
                        if (!task.TaskDueDate.HasValue || task.TaskDueDate.Value.Date == DateTime.UtcNow.Date)
                        {
                            dueDate = DateTime.Today.AddDays(1);
                        }
                        task.TaskDueDate = dueDate;

                        var newTask = new TaskTbl
                        {
                            TaskName = task.TaskName,
                            TaskIsDeleted = false,
                            TaskCreatedOn = DateTime.UtcNow,
                            TaskDueDate = dueDate,
                            ListId = newList.ListId
                        };

                        _dbContext.TaskTbls.Add(newTask);
                    }

                    await _dbContext.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return Ok(new { message = "List and Tasks inserted successfully.", ListID = newList.ListId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("api/EF_UpdateList")]
        public async Task<IActionResult> EF_UpdateList([FromBody] ViewToDoList todolist)
        {
            if (todolist == null)
            {
                return BadRequest("Invalid input or List Name cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(todolist.ListName))
            {
                return BadRequest("List Name cannot be empty");
            }

            

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var existingList = await _dbContext.ListTbls.Include(t => t.TaskTbls)
                    .FirstOrDefaultAsync(l => l.ListId == todolist.ListID && !l.ListIsDeleted);

                if (existingList == null)
                    return NotFound($"List with ID {todolist.ListID} not found.");

                if (!string.Equals(existingList.ListName, todolist.ListName, StringComparison.Ordinal))
                {
                    existingList.ListName = todolist.ListName;
                    existingList.ListIsModified = true;
                    existingList.ListModifiedOn = DateTime.UtcNow;
                }

                var incomingTasks = todolist.Tasks ?? new List<ViewToDoTasks>();

                
                
                foreach (var existingTask in existingList.TaskTbls.ToList())
                {
                    //if (!incomingTasks.Any(t => t.TaskID == existingTask.TaskId))
                    //{
                    //    _dbContext.TaskTbls.Remove(existingTask);
                    //}

                    bool found = false;
                    foreach (var incTask in incomingTasks)
                    {

                        if (incomingTasks.Any(t => t.TaskID == existingTask.TaskId))
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        _dbContext.TaskTbls.Remove(existingTask);
                    }

                }


                foreach (var task in incomingTasks)
                {
                    if (task.TaskID < 0)
                    {
                        return BadRequest("Invalid TaskID");
                    }
                    var existingTask = existingList.TaskTbls.FirstOrDefault(t => t.TaskId == task.TaskID);
                    if (existingTask != null)
                    {
                        if (task.TaskName != existingTask.TaskName || task.TaskDueDate != existingTask.TaskDueDate && task.TaskID.HasValue)
                        {
                            existingTask.TaskName = task.TaskName;
                            existingTask.TaskDueDate = task.TaskDueDate;
                            existingTask.TaskIsModified = true;
                            existingTask.TaskModifiedOn = DateTime.UtcNow;
                        }
                    }
                    if (!task.TaskID.HasValue)
                    {
                        var newTask = new TaskTbl
                        {
                            TaskName = task.TaskName,
                            TaskDueDate = task.TaskDueDate,
                            TaskIsDeleted = false,
                            TaskCreatedOn = DateTime.UtcNow,
                            ListId = existingList.ListId
                        };
                        _dbContext.TaskTbls.Add(newTask);
                    }
                }

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "List and tasks updated successfully.", todolist.ListID });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("api/EF_DeleteList")]
        public async Task<IActionResult> EF_DeleteList(int ListID)
        {
            try
            {
                var list = await _dbContext.ListTbls.Include(t => t.TaskTbls)
                    .FirstOrDefaultAsync(l => l.ListId == ListID && !l.ListIsDeleted);

                if (list == null)
                {
                    return NotFound($"List with ID {ListID} not found.");
                }

                list.ListIsDeleted = true;

                foreach (var task in list.TaskTbls)
                {
                    task.TaskIsDeleted = true;
                }

                await _dbContext.SaveChangesAsync();

                return Ok(new { message = $"List with ID {ListID} deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        //
        //
        //[HttpPost("GetAllList")]
        //public async Task<IActionResult> GetAllList()
        //{
        //    await using var con = new SqlConnection(_connectionString);
        //    await using var cmd = new SqlCommand("GetAllList", con);
        //    var lists = new List<object>();
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    await con.OpenAsync();
        //    await using var reader = await cmd.ExecuteReaderAsync();
        //    while (await reader.ReadAsync())
        //    {
        //        var l = new
        //        {
        //            ListID = reader.GetInt32(reader.GetOrdinal("ListID")),
        //            ListName = reader.GetString(reader.GetOrdinal("ListName"))
        //        };
        //        lists.Add(l);
        //    }
        //    con.Close();
        //    return Ok(lists);
        //}
        //[HttpPost("UpdateListTasksByReplacing")]
        //public async Task<IActionResult> UpdateListTasks(int listID, [FromBody] List<ToDoTasks> tasks)
        //{
        //    if (listID <= 0)
        //    {
        //        return BadRequest("Invalid ListID.");
        //    }
        //    if (tasks == null)
        //    {
        //        return BadRequest("Task data is required.");
        //    }
        //    try
        //    {
        //        using var conn = new SqlConnection(_connectionString);
        //        await conn.OpenAsync();
        //        // Check if ListID exists and is not soft deleted
        //        using (var checkCmd = new SqlCommand("SELECT COUNT(1) FROM ListTBL WHERE ListID = @ListID AND ListIsDeleted = 0", conn))
        //        {
        //            checkCmd.Parameters.AddWithValue("@ListID", listID);
        //            object? result = await checkCmd.ExecuteScalarAsync();
        //            int exists = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
        //            if (exists == 0)
        //            {
        //                return NotFound($"List with ID {listID} is not found or has been deleted.");
        //            }
        //        }
        //        string taskDataJson = JsonSerializer.Serialize(tasks);
        //        using var cmd = new SqlCommand("Compare", conn);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@ListID", listID);
        //        cmd.Parameters.AddWithValue("@TaskData", taskDataJson);
        //        await cmd.ExecuteNonQueryAsync();
        //        return Ok(new { message = "Tasks updated successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}
        //
        //
        //[HttpPost("UpdateByCompare")]
        //public async Task<IActionResult> UpdateByCompare([FromBody] ToDoList toDoList)
        //{
        //    if (toDoList == null || toDoList.ListID == null || toDoList.ListID <= 0 || toDoList.Tasks == null)
        //    {
        //        return BadRequest("Invalid input: ListID and Tasks are required.");
        //    }
        //    using var connection = new SqlConnection(_connectionString);
        //    await connection.OpenAsync();
        //    foreach (var task in toDoList.Tasks)
        //    {
        //        using var cmd = new SqlCommand("UpdateCompare", connection)
        //        {
        //            CommandType = CommandType.StoredProcedure
        //        };
        //        cmd.Parameters.AddWithValue("@ListID", toDoList.ListID.Value);
        //        cmd.Parameters.AddWithValue("@TaskID", (object?)task.TaskID ?? DBNull.Value);
        //        cmd.Parameters.AddWithValue("@TaskName", task.TaskName);
        //        cmd.Parameters.AddWithValue("@TaskDueDate", task.TaskDueDate);
        //        await cmd.ExecuteNonQueryAsync();
        //    }
        //    return Ok(new { Message = "All tasks updated successfully." });
        //}
        //
        //?
        //[HttpPost("CompareUpdate")]
        //public async Task<IActionResult> CompareUpdate([FromBody] ToDoList toDoList)
        //{
        //    if (toDoList == null || string.IsNullOrEmpty(toDoList.ListName) || toDoList.Tasks == null)
        //    {
        //        return BadRequest("Invalid input");
        //    }
        //    int? listId = await GetListIDByName(toDoList.ListName);
        //    if (listId == null)
        //    {
        //        return NotFound($"ListName '{toDoList.ListName}' not found.");
        //    }
        //    using (var connection = new SqlConnection(_connectionString))
        //    {
        //        await connection.OpenAsync();
        //        foreach (var task in toDoList.Tasks)
        //        {
        //            using (var cmd = new SqlCommand("UpdateCompare", connection))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@ListID", listId);
        //                cmd.Parameters.AddWithValue("@ListName", toDoList.ListName);
        //                cmd.Parameters.AddWithValue("@TaskID", (object?)task.TaskID ?? DBNull.Value);
        //                cmd.Parameters.AddWithValue("@TaskName", task.TaskName);
        //                cmd.Parameters.AddWithValue("@TaskDueDate", task.TaskDueDate);
        //                await cmd.ExecuteNonQueryAsync();
        //            }
        //        }
        //    }
        //    return Ok(new { Message = "Tasks compared and updated successfully." });
        //}
        //private async Task<int?> GetListIDByName(string listName)
        //{
        //    using (var connection = new SqlConnection(_connectionString))
        //    {
        //        await connection.OpenAsync();
        //        using (var cmd = new SqlCommand("SELECT ListID FROM ListTBL WHERE ListName = @ListName AND ListIsDeleted = 0", connection))
        //        {
        //            cmd.Parameters.AddWithValue("@ListName", listName);
        //            var result = await cmd.ExecuteScalarAsync();
        //            if (result != null && int.TryParse(result.ToString(), out int listId))
        //            {
        //                return listId;
        //            }
        //            return null;
        //        }
        //    }
        //}
        //?
        //
        //[HttpPost("UpdateListName")]
        //public async Task<IActionResult> UpdateListName(int ListID, string NewListName)
        //{
        //    var listTBLs = new List<ListTBL>();
        //    // Fetch existing lists from DB to check for ListID existence
        //    using (var con = new SqlConnection(_connectionString))
        //    {
        //        await con.OpenAsync();
        //        using (var cmmd = new SqlCommand("SELECT ListID, ListName FROM ListTBL WHERE ListIsDeleted = 0", con))
        //        using (var reader = await cmmd.ExecuteReaderAsync())
        //        {
        //            while (await reader.ReadAsync())
        //            {
        //                listTBLs.Add(new ListTBL { ListID = reader.GetInt32(reader.GetOrdinal("ListID")), ListName = reader.GetString(reader.GetOrdinal("ListName")) });
        //            }
        //        }
        //        con.Close();
        //    }
        //    bool exists = false;
        //    foreach (var list in listTBLs)
        //    {
        //        if (list.ListID == ListID)
        //        {
        //            exists = true;
        //            break;
        //        }
        //    }
        //    using var connection = new SqlConnection(_connectionString);
        //        using var cmd = new SqlCommand("UpdateListName", connection);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@ListID", ListID);
        //    if(exists)
        //    {
        //        cmd.Parameters.AddWithValue("@ListName", NewListName ?? string.Empty);
        //        await connection.OpenAsync();
        //        await cmd.ExecuteNonQueryAsync();
        //        connection.Close();
        //        return Ok(new { message = "List Name changed successfully." });
        //    }
        //    else
        //    {
        //        return BadRequest("List ID not present");
        //    }
        //}
        //
        //

    }
}
