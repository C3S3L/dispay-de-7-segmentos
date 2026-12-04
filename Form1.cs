using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dispay_de_7_segmentos
{
    public partial class Form1 : Form
    {
        private PictureBox[] _imagenesDigitos;
        private volatile bool _escuchando = false;

        public Form1()
        {
            InitializeComponent();

            _imagenesDigitos = new PictureBox[]
            {
                pic0, pic1, pic2, pic3, pic4,
                pic5, pic6, pic7, pic8, pic9
            };

            OcultarTodosLosDigitos();
        }

        private void OcultarTodosLosDigitos()
        {
            foreach (PictureBox pic in _imagenesDigitos)
            {
                pic.Visible = false;
            }
        }

        private void MostrarDigitoEnForm(int numero)
        {
            OcultarTodosLosDigitos();
            if (numero >= 0 && numero <= 9)
            {
                _imagenesDigitos[numero].Visible = true;
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            if (!_escuchando || !serialPort1.IsOpen) return;

            try
            {
                string datos = serialPort1.ReadExisting();
                if (string.IsNullOrEmpty(datos)) return;

                foreach (char c in datos)
                {
                    if (c >= '0' && c <= '9')
                    {
                        int numero = c - '0';

                        if (InvokeRequired)
                        {
                            BeginInvoke(new Action<int>(MostrarDigitoEnForm), numero);
                        }
                        else
                        {
                            MostrarDigitoEnForm(numero);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (_escuchando && InvokeRequired)
                {
                    BeginInvoke(new Action(() =>
                        MessageBox.Show("Error al recibir datos: " + ex.Message)));
                }
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort1.IsOpen)
                {
                    // serialPort1.PortName = "COM3"; // Cambia al COM de tu Arduino si hace falta
                    serialPort1.BaudRate = 9600;
                    serialPort1.Open();
                    serialPort1.DiscardInBuffer();
                }

                _escuchando = true;
            }
            catch (Exception ex)
            {
                _escuchando = false;
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            _escuchando = false;

            try
            {
                if (serialPort1.IsOpen)
                {
                    serialPort1.DiscardInBuffer();
                    serialPort1.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desconectar: " + ex.Message);
            }

            OcultarTodosLosDigitos();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _escuchando = false;
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }
        }

        private void pic6_Click(object sender, EventArgs e)
        {

        }
    }
}
