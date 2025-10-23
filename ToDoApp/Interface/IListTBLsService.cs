using Microsoft.AspNetCore.Mvc;
using ToDoApp.Models;
using static ToDoApp.Services.ListTBLService;

namespace ToDoApp.Interface
{
    public interface IListTBLsService
    {
        Task<List<ToDoListDto>> FetchAllListsAsync();
    }
}
