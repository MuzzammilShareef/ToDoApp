using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Data;
using ToDoApp.Interface;
using ToDoApp.Models;

namespace ToDoApp.Services
{
    public class ListTBLService : IListTBLsService
    {
        private readonly string _connectionString;
        private readonly TaskToDoContext _dbContext;

        public ListTBLService(TaskToDoContext dbContext)
        {
            try
            {
                _dbContext = dbContext;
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


        public async Task<List<ToDoListDto>> FetchAllListsAsync()
        {

            var lists = await _dbContext.ListTbls
            .Where(l => !l.ListIsDeleted)
            .AsNoTracking()
            .Select(l => new ToDoListDto
            {
                ListId = l.ListId,
                ListName = l.ListName,
                ListCreatedOn = l.ListCreatedOn
            })
            .ToListAsync();

            //var lists = await _dbContext.ListTbls.Where(l => l.ListIsDeleted)
            //    .AsNoTracking()
            //    .Select(l => new { l.ListId, l.ListName, l.ListCreatedOn })
            //    .ToListAsync();

            return lists;

        }
        public class ToDoListDto
        {
            public int ListId { get; set; }
            public string ListName { get; set; }
            public DateTime ListCreatedOn { get; set; }
        }
    }
}
