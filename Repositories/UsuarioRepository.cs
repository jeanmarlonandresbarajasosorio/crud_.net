using CrudUsuarios.Models;
using System.Collections.Generic;
using System.Linq;

namespace CrudUsuarios.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly List<Usuario> _usuarios = new List<Usuario>();
        private int _nextId = 1;

        public IEnumerable<Usuario> GetAll() => _usuarios;

        public Usuario GetById(int id) => _usuarios.FirstOrDefault(u => u.Id == id);

        public void Add(Usuario usuario)
        {
            usuario.Id = _nextId++;
            _usuarios.Add(usuario);
        }

        public void Update(Usuario usuario)
        {
            var existing = GetById(usuario.Id);
            if (existing != null)
            {
                existing.Nombre = usuario.Nombre;
                existing.Email = usuario.Email;
            }
        }

        public void Delete(int id)
        {
            var usuario = GetById(id);
            if (usuario != null)
            {
                _usuarios.Remove(usuario);
            }
        }
    }
}
