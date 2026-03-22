using practicaBD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;

namespace practicaBD

{
    public partial class Form1 : Form
    {
        SerialPort serialPort = new SerialPort();
        Datos dt = new Datos();

        public Form1()
        {
            InitializeComponent();
            serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceive);
        }


        private void DataReceive(object sender, SerialDataReceivedEventArgs e)
        {
            string data = serialPort.ReadLine().Trim();

            this.Invoke(new MethodInvoker(delegate {
                richTextBox1.AppendText($"[Arduino]: {data}{Environment.NewLine}");
            }));

            if (data.StartsWith("CHECK:"))
            {
                string contrasena = data.Replace("CHECK:", "").Trim();
                bool existe = dt.ExisteContrasena(contrasena);
                string respuesta = existe ? "OK" : "FAIL";
                serialPort.WriteLine(respuesta);

                this.Invoke(new MethodInvoker(delegate {
                    richTextBox1.AppendText($"[PC → Arduino]: {respuesta}{Environment.NewLine}");
                }));
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            new Form3().ShowDialog();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            new Form4().ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                serialPort.PortName = comboBox1.Text;
                serialPort.BaudRate = 9600;
                serialPort.Open();
                MessageBox.Show("Conectado", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                button1.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            SerialPort.GetPortNames().ToList().ForEach(port => comboBox1.Items.Add(port));
        }
    }
}