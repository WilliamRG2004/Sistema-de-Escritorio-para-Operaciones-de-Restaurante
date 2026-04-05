using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NUsuario
    {
        private DUsuario dUsuario = new DUsuario();

        public String Registrar(Usuario usuario)
        {
            return dUsuario.Registrar(usuario);
        }

        public String Modificar(Usuario usuario)
        {
            return dUsuario.Modificar(usuario);
        }

        public String Eliminar(int id_Usuario)
        {
            return dUsuario.Eliminar(id_Usuario);
        }

        public List<Usuario> ListarTodo()
        {
            return dUsuario.ListarTodo();
        }
        public List<Usuario> ConsultarUsuario(string login, string pasword)
        {
            return dUsuario.ConsultarUsuario(login,pasword);
        }

    }
}
