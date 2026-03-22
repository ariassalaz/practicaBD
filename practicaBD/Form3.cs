using practicaBD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace practicaBD
{
    public partial class Form3 : Form
    {
        Datos dt = new Datos();

        public Form3() { InitializeComponent(); }
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox3.Text.Trim(), out int id))
            {
                MessageBox.Show("Ingresa un ID válido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var datos = dt.ObtenerPorId(id);
            if (!datos.HasValue)
            {
                MessageBox.Show("No se encontró ningún registro con ese ID.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var conf = MessageBox.Show($"¿Deseas dar de baja el registro con ID {id}?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (conf == DialogResult.Yes)
            {
                bool ok = dt.Ejecutar($"UPDATE contrasenas SET activa=0 WHERE id={id};");
                MessageBox.Show(ok ? "Dada de baja correctamente." : "Error al dar de baja.",
                    "Sistema", MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) button2_Click_1(sender, e);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            textBox3.Clear();
            textBox3.Focus();
        }
    }
}