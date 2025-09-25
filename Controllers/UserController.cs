using Microsoft.AspNetCore.Mvc;
using CrudUsuarios.Services;
using CrudUsuarios.Shared;

namespace CrudUsuarios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = _service.GetById(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public IActionResult Add(UserDto dto)
    {
        _service.Add(dto);
        return Ok(new { message = "Usuario agregado correctamente" });
    }

    [HttpPut]
    public IActionResult Update(UserUpdateDto dto)
    {
        _service.Update(dto);
        return Ok(new { message = "Usuario actualizado correctamente" });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _service.Delete(id);
        return Ok(new { message = "Usuario eliminado correctamente" });
    }
}
