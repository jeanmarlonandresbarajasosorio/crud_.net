using CrudUsuarios.Models;
using CrudUsuarios.Repositories;
using System.Collections.Generic;

namespace CrudUsuarios.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Usuario> GetAll() => _repository.GetAll();
        public Usuario GetById(int id) => _repository.GetById(id);
        public void Add(Usuario usuario) => _repository.Add(usuario);
        public void Update(Usuario usuario) => _repository.Update(usuario);
        public void Delete(int id) => _repository.Delete(id);
    }
}
