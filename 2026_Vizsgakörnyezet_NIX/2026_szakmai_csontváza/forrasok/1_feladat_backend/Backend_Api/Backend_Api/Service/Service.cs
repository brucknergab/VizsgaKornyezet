using AutoMapper;
using Backend_Api.DTOs;
using Backend_Api.Entities;
using Backend_Api.Interfaces;
namespace Backend_Api.Service
{
    public class Service(IRepository repo, IMapper mapper) : IService
    {
        public async Task<Dto?> GetByIdDTOAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            return mapper.Map<Dto>(entity);
        }
    }
}
