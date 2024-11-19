using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacionServidor
{
    public partial class Servidor : Form
    {
        private TcpListener servidor;
        private bool ejecutando = true;

        // Lista para rastrear clientes conectados
        private List<TcpClient> clientesConectados = new List<TcpClient>();

        public Servidor()
        {
            InitializeComponent();
        }

        private void Servidor_Load(object sender, EventArgs e)
        {
            servidor = new TcpListener(IPAddress.Any, 9999);

            // Inicia el servidor en un hilo secundario
            Thread servidorHilo = new Thread(IniciarServidor)
            {
                IsBackground = true // Permite que el hilo termine automáticamente al cerrar la aplicación
            };
            servidorHilo.Start();
        }

        private void IniciarServidor()
        {
            servidor.Start();
            while (ejecutando)
            {
                try
                {
                    // Acepta conexiones entrantes
                    TcpClient cliente = servidor.AcceptTcpClient();
                    lock (clientesConectados)
                    {
                        clientesConectados.Add(cliente); // Agregar cliente a la lista
                    }

                    // Actualizar el ListBox en el hilo principal
                    ActualizarListaClientes(" Cliente Conectado: IP------" + cliente.Client.RemoteEndPoint.ToString());

                    Thread clienteHilo = new Thread(new ParameterizedThreadStart(ManejarCliente))
                    {
                        IsBackground = true
                    };
                    clienteHilo.Start(cliente);
                }
                catch (SocketException ex)
                {
                    if (!ejecutando)
                        break; // El servidor se detuvo manualmente
                    Console.WriteLine($"[Error] {ex.Message}");
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Detener el servidor de manera segura
            ejecutando = false;
            servidor.Stop();
        }

        private void ManejarCliente(object clienteObj)
        {
            TcpClient cliente = (TcpClient)clienteObj;
            NetworkStream stream = cliente.GetStream();

            try
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int bytesRecibidos = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRecibidos > 0)
                    {
                        string mensaje = Encoding.UTF8.GetString(buffer, 0, bytesRecibidos);
                        string respuesta = ProcesarMensaje(mensaje);

                        byte[] respuestaBytes = Encoding.UTF8.GetBytes(respuesta);
                        stream.Write(respuestaBytes, 0, respuestaBytes.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Cliente desconectado] {ex.Message}");
            }
            finally
            {
                // Eliminar cliente de la lista y actualizar ListBox
                lock (clientesConectados)
                {
                    clientesConectados.Remove(cliente);
                }
                ActualizarListaClientes("Cliente Desconectado: IP----- " + cliente.Client.RemoteEndPoint.ToString());

                try
                {
                    if (stream != null)
                        stream.Close();
                    if (cliente != null)
                        cliente.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error al cerrar cliente] {ex.Message}");
                }
            }
        }

        private static string ProcesarMensaje(string mensaje)
        {
            try
            {
                CNSubestacion cNSubestacion = new CNSubestacion();

                if (mensaje == "GET_SUBESTACIONES")
                {
                    List<ESubestacion> subestaciones = cNSubestacion.mostrarSubestaciones();
                    StringBuilder datos = new StringBuilder();
                    foreach (var sub in subestaciones)
                    {
                        if (!string.IsNullOrWhiteSpace(sub.Nombre))
                        {
                            datos.Append(sub.Nombre + ";");
                        }
                    }
                    return datos.ToString().TrimEnd(';');
                }
                else if (mensaje.StartsWith("id"))
                {
                    string subestacionId = mensaje.Split(':')[1];
                    ESubestacion sub = new ESubestacion { Id = int.Parse(subestacionId) };

                    CNCorte corte = new CNCorte();
                    List<ECorte> cortes = corte.MostrarCorte(sub);

                    if (cortes.Count > 0)
                    {
                        return cortes[0].HorarioInicio.ToString() + "-" + cortes[0].HorarioFin.ToString();
                    }
                    else
                    {
                        return "No se encontraron cortes para esta subestación.";
                    }
                }
                else if (mensaje.StartsWith("Sector"))
                {
                    string sector = mensaje.Substring(mensaje.IndexOf(':') + 1).Trim();
                    ESector eSector = new ESector { Nombre = sector };

                    List<ESubestacion> subestaciones = cNSubestacion.subestacionxSector(eSector);
                    if (subestaciones.Count == 0)
                    {
                        return "No hay subestaciones con este sector.";
                    }
                    else
                    {
                        StringBuilder datos = new StringBuilder();
                        foreach (var sub in subestaciones)
                        {
                            if (!string.IsNullOrWhiteSpace(sub.Nombre))
                            {
                                datos.Append(sub.Nombre + ";");
                            }
                        }

                        return datos.ToString().TrimEnd(';');
                    }
                }
                else if(mensaje.StartsWith("Pregunta"))
                {
                    string subestacionId = mensaje.Split(':')[1];
                    ESubestacion sub = new ESubestacion { Id = int.Parse(subestacionId) };
                    
                    CNCorte corte = new CNCorte();
                    List<ECorte> cortes = corte.MostrarCorte(sub);
                    TimeSpan horaActual = DateTime.Now.TimeOfDay;
                    if (cortes.Count > 0)
                    {
                        if (horaActual <= cortes[0].HorarioFin && horaActual >= cortes[0].HorarioInicio)
                        {
                            return "N";
                        }
                        else
                        {
                            return "S";
                        }
                    }
                    else
                    {
                        return "No se encontraron cortes para esta subestación.";
                    }

                    
                }
                else
                {
                    return "Comando no reconocido.";
                }
            }
            catch (Exception ex)
            {
                return $"Error al procesar mensaje: {ex.Message}";
            }
        }

        // Método para actualizar el ListBox desde hilos secundarios
        private void ActualizarListaClientes(string mensaje)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ActualizarListaClientes(mensaje)));
            }
            else
            {
                lstClientes.Items.Add(mensaje); // Agrega el mensaje al ListBox
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}


