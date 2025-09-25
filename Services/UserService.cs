using CrudUsuarios.Shared;
using CrudUsuarios.Domain.Models;
using CrudUsuarios.Data.Repositories;

namespace CrudUsuarios.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<User> GetAll() => _repository.GetAll();

    public User? GetById(int id) => _repository.GetById(id);

    public void Add(UserDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email
        };
        _repository.Add(user);
    }

    public void Update(UserUpdateDto dto)
    {
        var user = new User
        {
            Id = dto.Id,
            Name = dto.Name,
            Email = dto.Email
        };
        _repository.Update(user);
    }

    public void Delete(int id) => _repository.Delete(id);
}
