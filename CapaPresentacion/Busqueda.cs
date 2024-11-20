using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class Busqueda : Form
    {
        private TcpClient cliente;
        private NetworkStream stream;

        public Busqueda()
        {
            InitializeComponent();
        }
        private void Busqueda_Load(object sender, EventArgs e)
        {
            try
            {
                // Conectar con el servidor
                cliente = new TcpClient("127.0.0.1", 9999);
                stream = cliente.GetStream();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con el servidor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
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

        private void Busqueda_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (txtSector.Text != string.Empty)
            {
                try
                {
                    // Obtener el sector ingresado por el usuario
                    string sector = txtSector.Text.Trim();
                    // Construir el mensaje a enviar al servidor
                    string mensaje = "Sector:" + sector;

                    // Enviar el mensaje al servidor y recibir la respuesta
                    string respuesta = EnviarMensaje(mensaje);

                    // Procesar la respuesta y cargar las subestaciones en la lista
                    if (!string.IsNullOrWhiteSpace(respuesta) && !(respuesta== "No hay subestaciones con este sector."))
                    {
                        string[] subestaciones = respuesta.Split(';');

                        lstSubestaciones.Items.Clear();
                        foreach (string subestacion in subestaciones)
                        {

                            lstSubestaciones.Items.Add(subestacion);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron subestaciones para el sector especificado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al consultar subestación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Debe ingresar un sector para realizar la búsqueda.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void Busqueda_FormClosing(object sender, FormClosingEventArgs e)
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

        private void txtSector_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSector_Click(object sender, EventArgs e)
        {

        }
    }
}
