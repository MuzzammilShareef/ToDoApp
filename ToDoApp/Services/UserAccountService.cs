using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Data;
using ToDoApp.Interface;
using ToDoApp.Models.Entities;

namespace ToDoApp.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly TaskToDoContext _dbContext;

        public UserAccountService(TaskToDoContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<UserAccount>> GetAllAsync()
        {
            return await _dbContext.UsersAccounts.ToListAsync();
        }

        public async Task<UserAccount?> GetByIdAsync(int id)
        {
            return await _dbContext.UsersAccounts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<UserAccount> CreateAsync(UserAccount userAccount)
        {
            userAccount.Password = PasswordHashHandler.HashPassword(userAccount.Password);
            await _dbContext.UsersAccounts.AddAsync(userAccount);
            await _dbContext.SaveChangesAsync();
            return userAccount;
        }
    }
}
