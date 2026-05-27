using Backend_Api.DTOs;
using Backend_Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Backend_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EntityController(IService service) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<Dto>> GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}