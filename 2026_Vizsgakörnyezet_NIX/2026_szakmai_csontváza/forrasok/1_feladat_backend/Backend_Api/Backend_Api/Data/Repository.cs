using Backend_Api.Entities;
using Backend_Api.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Backend_Api.Data
{
    public class Repository(AppDbContext context) : IRepository
    {
        public Task<Entity?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
