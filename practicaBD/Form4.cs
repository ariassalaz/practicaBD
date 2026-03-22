using practicaBD;
using System;
using System.Windows.Forms;

namespace practicaBD
{
    public partial class Form4 : Form
    {
        Datos dt = new Datos();

        public Form4() { InitializeComponent(); }


        private void button1_Click_1(object sender, EventArgs e)
        {
            string desc = textBox1.Text.Trim();
            string nuevaPass = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(desc) || string.IsNullOrEmpty(nuevaPass))
            {
                MessageBox.Show("Llena todos los campos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar que existe el registro con esa descripción
            bool existe = dt.ExisteDescripcion(desc);
            if (!existe)
            {
                MessageBox.Show("No se encontró ningún registro con esa descripción.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool ok = dt.Ejecutar($"UPDATE contrasenas SET contrasena='{nuevaPass}' WHERE descripcion='{desc}' AND activa=1;");
            MessageBox.Show(ok ? "Contraseña actualizada correctamente." : "Error al actualizar.",
                "Sistema", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (ok) button2_Click_1(sender, e);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }
    }
}