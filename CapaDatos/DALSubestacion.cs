using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;

namespace CapaDatos
{
    public class DALSubestacion
    {
        private ConexionDB conexion = new ConexionDB();

        SqlCommand comando = new SqlCommand();
        public List<ESubestacion> MostrarSubestaciones()
        {
            SqlDataReader leer;
            List<ESubestacion> listaSubestaciones = new List<ESubestacion>();

            try
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "sp_ObtenerTodasSubestaciones";
                comando.CommandType = CommandType.StoredProcedure;
                leer = comando.ExecuteReader();

                while (leer.Read())
                {
                    ESubestacion subestacion = new ESubestacion();
                    subestacion.Id = int.Parse(leer["id"].ToString());
                    subestacion.Nombre = leer["nombre"].ToString();

                    listaSubestaciones.Add(subestacion);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
            }

            return listaSubestaciones;
        }


        public List<ESubestacion> SubestacionesxSector(ESector sector)
        {
            SqlDataReader leer;
            List<ESubestacion> listaSubestaciones = new List<ESubestacion>();

            try
            {
                // Abrir conexión
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "BuscarSubestacionesPorSector"; // Procedimiento almacenado
                comando.CommandType = CommandType.StoredProcedure;

                // Agregar parámetro del procedimiento almacenado
                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@texto", sector.Nombre);

                leer = comando.ExecuteReader();

                while (leer.Read())
                {
                    ESubestacion eSubestacion = new ESubestacion();
                    eSubestacion.Id = int.Parse(leer["SubestacionId"].ToString());
                    eSubestacion.Nombre = leer["SubestacionNombre"].ToString();

                    listaSubestaciones.Add(eSubestacion);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
            }

            return listaSubestaciones;
        }

        public List<ESubestacion> SubestacionesxNombre(string nombre)
        {
            SqlDataReader leer;
            List<ESubestacion> listaSubestaciones = new List<ESubestacion>();

            try
            {
                // Abrir conexión
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "BuscarSubestacionesPorNombre"; // Procedimiento almacenado
                comando.CommandType = CommandType.StoredProcedure;

                // Agregar parámetro del procedimiento almacenado
                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@Nombre", nombre);

                leer = comando.ExecuteReader();

                while (leer.Read())
                {
                    ESubestacion eSubestacion = new ESubestacion();
                    eSubestacion.Id = int.Parse(leer["id"].ToString());
                    eSubestacion.Nombre = leer["nombre"].ToString();

                    listaSubestaciones.Add(eSubestacion);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
            }

            return listaSubestaciones;
        }

    }
}
