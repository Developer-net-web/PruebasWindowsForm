using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pruebas
{
    public class Saludar
    {
        public void SaludarUsuario(string nombreUsuario) 
        {
            // Metodo para saludar al usuario con su nombre
            MessageBox.Show("Hola " + nombreUsuario);            
        }

        public void SaludarUsuario(string nombreUsuario, int edad)
        {
            // Metodo para saludar al usuario con su nombre
            if (edad > 18)
            {
                MessageBox.Show("Hola " + nombreUsuario + ". Eres mayor de edad. Edad: " + edad);
            }
            else
            {
                MessageBox.Show("Hola " + nombreUsuario + ". Eres menor de edad. Edad: " + edad);
            }   
        }
    }
}
