using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using CapaEntidades;

namespace CapaPresentacion
{
    public partial class Consulta : Form
    {
        private TcpClient cliente;
        private NetworkStream stream;

        public Consulta()
        {
            InitializeComponent();
        }
        private string[] subestaciones = new string[20];

        private void Consulta_Load(object sender, EventArgs e)
        {
            //se oculta el listbox y el textbox, solo se muestra el combobox
            lstSubestaciones.Visible = false;
            txtSubestacion.Visible = false;
            try
            {
                // Establecer conexión con el servidor al cargar el formulario
                cliente = new TcpClient("127.0.0.1", 9999);
                stream = cliente.GetStream();

                // Obtener las subestaciones del servidor y cargarlas en el ComboBox
                string respuesta = EnviarMensaje("GET_SUBESTACIONES");
                subestaciones = respuesta.Split(';');

                cmbSubestacion.Items.Clear();
                foreach (string subestacion in subestaciones)
                {
                    if (!string.IsNullOrWhiteSpace(subestacion))
                    {
                        //agregamos las subestaciones al combobox
                        cmbSubestacion.Items.Add(subestacion);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con el servidor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSubestacion.SelectedItem != null)
                {
                    //extraigo el ID de la subestacion seleccionada
                    int subestacion = cmbSubestacion.SelectedIndex + 1;

                    // Consultar el horario de la subestación seleccionada
                    string mensaje = "id:"+subestacion.ToString();
                    string respuesta = EnviarMensaje(mensaje);

                    lblHorario.Text = respuesta;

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
                // Utilizamos esta parte para poder enviar mensajes al servidor con UTF8
                byte[] buffer = Encoding.UTF8.GetBytes(mensaje);
                stream.Write(buffer, 0, buffer.Length);

                // Con este mismo metodo vamos a Recibir respuesta del servidor
                byte[] respuestaBuffer = new byte[1024];
                int bytesRecibidos = stream.Read(respuestaBuffer, 0, respuestaBuffer.Length);
                return Encoding.UTF8.GetString(respuestaBuffer, 0, bytesRecibidos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al enviar mensaje al servidor: {ex.Message}");
            }
        }

        private void Consulta_FormClosing(object sender, FormClosingEventArgs e)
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

        private void cmbSubestacion_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtSubestacion_TextChanged(object sender, EventArgs e)
        {
            List<ESubestacion> listaSubestaciones = new List<ESubestacion>();

            try
            {
                // Enviar mensaje al servidor
                string mensaje = "Nombre:" + txtSubestacion.Text;
                string respuesta = EnviarMensaje(mensaje);

                // Procesar la respuesta del servidor
                if (respuesta == "No existe la subestacion")
                {
                    // Eliminar el último carácter del TextBox
                    if (txtSubestacion.Text.Length > 0)
                    {
                        txtSubestacion.Text = txtSubestacion.Text.Substring(0, txtSubestacion.Text.Length - 1);
                        txtSubestacion.SelectionStart = txtSubestacion.Text.Length; // Colocar el cursor al final
                    }
                    MessageBox.Show("No existen coincidencias para la búsqueda.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Limpiar la lista existente
                    listaSubestaciones.Clear();

                    // Dividir los datos en subestaciones individuales
                    string[] subestaciones = respuesta.Split(';');

                    foreach (string subestacion in subestaciones)
                    {
                        // Dividir en ID y nombre
                        string[] datos = subestacion.Split(',');
                        if (datos.Length == 2)
                        {
                            // Crear un objeto ESubestacion y agregarlo a la lista
                            ESubestacion sub = new ESubestacion
                            {
                                Id = int.Parse(datos[0]),
                                Nombre = datos[1]
                            };
                            listaSubestaciones.Add(sub);
                        }
                    }

                    // Cargar la lista en el ListBox
                    lstSubestaciones.DataSource = null; // Limpiar el ListBox
                    lstSubestaciones.DataSource = listaSubestaciones;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar subestación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lstSubestaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if(lstSubestaciones.SelectedItem != null)
                {
                    // Obtener la subestación seleccionada
                    ESubestacion subestacion = (ESubestacion)lstSubestaciones.SelectedItem;
                    string mensaje = "id:" + subestacion.Id;
                    string respuesta = EnviarMensaje(mensaje);
                    // Mostrar el horario de la subestación seleccionada
                    lblHorario.Text = respuesta;
                }


                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar horario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkPregunta_CheckedChanged(object sender, EventArgs e)
        {
            //si el checkbox esta seleccionado se muestra el listbox y el textbox
            if (chkPregunta.Checked)
            {
                cmbSubestacion.Visible=false;
                lstSubestaciones.Visible = true;
                txtSubestacion.Visible = true;
            }
            //si no esta seleccionado se muestra el combobox
            else
            {
                cmbSubestacion.Visible = true;
                lstSubestaciones.Visible = false;
                txtSubestacion.Visible = false;
            }
        }
    }
}
