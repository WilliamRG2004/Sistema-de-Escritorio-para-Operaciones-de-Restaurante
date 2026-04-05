using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NCategoria
    {
        private DCategoria dCategoria = new DCategoria();

        public String Registrar(Categoria categoria)
        {
            return dCategoria.Registrar(categoria);
        }

        public String Modificar(Categoria categoria)
        {
            return dCategoria.Modificar(categoria);
        }

        public String Eliminar(int id_Categoria)
        {
            return dCategoria.Eliminar(id_Categoria);
        }

        public List<Categoria> ListarTodo()
        {
            return dCategoria.ListarTodo();
        }

        
    }
}
