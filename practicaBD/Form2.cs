using practicaBD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace practicaBD
{
    public partial class Form2 : Form
    {
        Datos dt = new Datos();

        public Form2() { InitializeComponent(); }


        private void button1_Click_1(object sender, EventArgs e)
        {
            string desc = textBox1.Text.Trim();   // DESCRIPCIÓN
            string pass = textBox2.Text.Trim();   // CONTRASEÑA
            bool activa = checkBox1.Checked;       // ACTIVA

            if (string.IsNullOrEmpty(desc) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Llena todos los campos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int activaVal = activa ? 1 : 0;
            bool ok = dt.Ejecutar($"INSERT INTO contrasenas(descripcion, contrasena, activa) " +
                                  $"VALUES('{desc}', '{pass}', {activaVal});");

            MessageBox.Show(ok ? "Contraseña registrada correctamente." : "Error al registrar.",
                "Sistema", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (ok) button2_Click_1(sender, e); // Limpiar
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            checkBox1.Checked = false;
            textBox1.Focus();
        }
    }
}