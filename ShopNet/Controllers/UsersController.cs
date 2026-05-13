using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopNet.ApiResponse;
using ShopNet.Dto;
using ShopNet.Helpers;
using ShopNet.Services.Interface;

namespace ShopNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        public UsersController(IUserService service) => _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UserResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var users = await _service.GetAllUsersAsync();
                return users.ToOkResponse("Users retrieved successfully");
            }
            catch (Exception ex)
            {
                return ex.Message.ToBadRequestResponse();
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetUser(int id)
        {
            try
            {
                var res = await _service.GetUserByIdAsync(id);
                return res == null ? "User not found".ToNotFoundResponse() : res.ToOkResponse();
            }
            catch (Exception ex) 
            { return ex.Message.ToBadRequestResponse(); }
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult> Register(RegisterDto dto)
        {
            try
            {
                return (await _service.RegisterUserAsync(dto)).ToOkResponse("Successful registration");
            }
            catch (Exception ex)
            { return ex.Message.ToBadRequestResponse(); }
        }
    }
}