using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pruebas.Clases
{
    public class Despedida
    {
        public void SaludarUsuario(string nombreUsuario)
        {
            // Metodo para despedir al usuario con su nombre
            MessageBox.Show("Adios " + nombreUsuario);
        }
    }
}
