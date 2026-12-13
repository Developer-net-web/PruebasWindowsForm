using Pruebas.Clases;

namespace Pruebas
{
    public partial class Pruebas : Form
    {
        public Pruebas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Aqui envio un saludo de hola mundo
            MessageBox.Show("¡Hola, mundo!");

            // Aqui envio un saludo de hola mundo con la ayuda de VS
            MessageBox.Show("Hola soy Cafe Virtual.", "Esto es un saludo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            Saludar claseDeBienvenida = new Saludar();

            string nombre = "Alejandro";
            int edad = 25;

            claseDeBienvenida.SaludarUsuario(nombre);
            claseDeBienvenida.SaludarUsuario(nombre, edad);

            Despedida claseDeDespedida = new Despedida();

            claseDeDespedida.SaludarUsuario(nombre);

        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            MessageBox.Show("Entraste al boton");
        }
    }
}
