using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DALCorte
    {
        private ConexionDB conexion = new ConexionDB();

        SqlCommand comando = new SqlCommand();

        public List<ECorte> MostrarCorte(ESubestacion subestacion)
        {
            SqlDataReader leer;
            List<ECorte> eCortes = new List<ECorte>();

            try
            {
                // Abrir conexión
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "ObtenerCortesPorSubestacion"; // Procedimiento almacenado
                comando.CommandType = CommandType.StoredProcedure;

                // Agregar parámetro del procedimiento almacenado
                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@SubestacionId", subestacion.Id);

                leer = comando.ExecuteReader();

                while (leer.Read())
                {
                    // Crear nuevo objeto ECorte y asignar valores
                    ECorte corte = new ECorte();
                    corte.Id = int.Parse(leer["id"].ToString());
                    ESubestacion sub = new ESubestacion
                    {
                        Id = int.Parse(leer["subestacion_Id"].ToString()) // Cambiar al nombre correcto de la columna
                    };
                    corte.Subestacion = sub;
                    corte.FechaInicio = DateTime.Parse(leer["fechaInicio"].ToString());
                    corte.FechaFin = DateTime.Parse(leer["fechaFin"].ToString());
                    corte.HorarioInicio = TimeSpan.Parse(leer["horarioInicio"].ToString());
                    corte.HorarioFin = TimeSpan.Parse(leer["horarioFin"].ToString());

                    eCortes.Add(corte);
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

            return eCortes;
        }


    }
}
