using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoApp.Models.Entities;

namespace ToDoApp.Interface
{
    public interface IUserAccountService
    {
        Task<List<UserAccount>> GetAllAsync();
        Task<UserAccount?> GetByIdAsync(int id);
        Task<UserAccount> CreateAsync(UserAccount userAccount);
    }
}
