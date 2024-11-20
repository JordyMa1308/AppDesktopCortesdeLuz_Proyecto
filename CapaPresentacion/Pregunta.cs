using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class Pregunta : Form
    {
        private TcpClient cliente;
        private NetworkStream stream;

        public Pregunta()
        {
            InitializeComponent();
        }

        private void Pregunta_Load(object sender, EventArgs e)
        {
            panelRespuesta.Visible = false;
            try
            {
                // Establecer conexión con el servidor al cargar el formulario
                cliente = new TcpClient("127.0.0.1", 9999);
                stream = cliente.GetStream();

                // Obtener las subestaciones del servidor y cargarlas en el ComboBox
                string respuesta = EnviarMensaje("GET_SUBESTACIONES");
                string[] subestaciones = respuesta.Split(';');

                cmbSubestacion.Items.Clear();
                foreach (string subestacion in subestaciones)
                {
                    if (!string.IsNullOrWhiteSpace(subestacion))
                    {
                        //Agregar subestaciones al ComboBox
                        cmbSubestacion.Items.Add(subestacion);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con el servidor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSubestacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSubestacion.SelectedItem != null)
                {
                    int subestacion = cmbSubestacion.SelectedIndex + 1;

                    // Consultar el horario de la subestación seleccionada
                    string mensaje = "Pregunta:" + subestacion.ToString();
                    string respuesta = EnviarMensaje(mensaje);
                    panelRespuesta.Visible = true;
                    if (respuesta == "S")
                    {
                        
                        lblHorario.Text = "Si";
                    }
                    else
                    {
                        lblHorario.Text = "No";
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar subestación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string EnviarMensaje(string mensaje)
        {
            try
            {
                // Enviar mensaje al servidor
                byte[] buffer = Encoding.UTF8.GetBytes(mensaje);
                stream.Write(buffer, 0, buffer.Length);

                // Recibir respuesta del servidor
                byte[] respuestaBuffer = new byte[1024];
                int bytesRecibidos = stream.Read(respuestaBuffer, 0, respuestaBuffer.Length);
                return Encoding.UTF8.GetString(respuestaBuffer, 0, bytesRecibidos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al enviar mensaje al servidor: {ex.Message}");
            }
        }

        private void Pregunta_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Cerrar conexión con el servidor al cerrar el formulario
                if (stream != null)
                {
                    stream.Close();
                }
                if (cliente != null)
                {
                    cliente.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cerrar la conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
