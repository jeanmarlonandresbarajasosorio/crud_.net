using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CrudUsuarios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private static List<string> usuarios = new List<string> { "Juan", "María", "Pedro" };

        [HttpGet]
        public ActionResult<IEnumerable<string>> GetUsuarios()
        {
            return Ok(usuarios);
        }

       
        [HttpGet("{id}")]
        public ActionResult<string> GetUsuario(int id)
        {
            if (id < 0 || id >= usuarios.Count)
                return NotFound();

            return Ok(usuarios[id]);
        }

      
        [HttpPost]
        public ActionResult AddUsuario([FromBody] string nombre)
        {
            usuarios.Add(nombre);
            return Ok(new { mensaje = "Usuario agregado", nombre });
        }

   
        [HttpPut("{id}")]
        public ActionResult UpdateUsuario(int id, [FromBody] string nombre)
        {
            if (id < 0 || id >= usuarios.Count)
                return NotFound();

            usuarios[id] = nombre;
            return Ok(new { mensaje = "Usuario actualizado", nombre });
        }

      
        [HttpDelete("{id}")]
        public ActionResult DeleteUsuario(int id)
        {
            if (id < 0 || id >= usuarios.Count)
                return NotFound();

            var eliminado = usuarios[id];
            usuarios.RemoveAt(id);
            return Ok(new { mensaje = "Usuario eliminado", eliminado });
        }
    }
}
