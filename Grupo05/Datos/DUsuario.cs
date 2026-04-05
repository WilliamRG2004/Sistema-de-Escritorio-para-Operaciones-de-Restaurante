using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DUsuario
    {
        public String Registrar(Usuario usuario)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    context.Usuario.Add(usuario);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Usuario usuario)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Usuario usuarioTemp = context.Usuario.Find(usuario.IdUsuario);
                    usuarioTemp.NombreUsuario = usuario.NombreUsuario;
                    usuarioTemp.Login = usuario.Login;
                    usuarioTemp.Pasword = usuario.Pasword;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id_Usuario)
        {
            try
            {
                using (var context = new DBEFEntities())
                {
                    Usuario usuarioTemp = context.Usuario.Find(id_Usuario);
                    context.Usuario.Remove(usuarioTemp);
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Usuario> ListarTodo()
        {
            List<Usuario> usuarioes = new List<Usuario>();
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    usuarioes = context.Usuario.ToList();
                }
                return usuarioes;
            }
            catch (Exception ex)
            {
                return usuarioes;
            }
        }

        public List<Usuario> ConsultarUsuario(String login, String pasword)
        {
            List<Usuario> usuarioes = new List<Usuario>();
            
            try
            {
                using (var context = new DBEFEntities())
                {
                    // Solución error en DatagriView
                    context.Configuration.LazyLoadingEnabled = false;
                    usuarioes = context.Usuario.Where(d => d.Login==login && d.Pasword==pasword).ToList();

                }
                return usuarioes;



            }
            catch (Exception ex)
            {
                return usuarioes;
            }
        }

             



    }
}
