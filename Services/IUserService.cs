using CrudUsuarios.Shared;
using CrudUsuarios.Domain.Models;

namespace CrudUsuarios.Services;

public interface IUserService
{
    IEnumerable<User> GetAll();
    User? GetById(int id);
    void Add(UserDto dto);
    void Update(UserUpdateDto dto);
    void Delete(int id);
}
