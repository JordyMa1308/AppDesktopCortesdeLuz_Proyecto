using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    public class CNSubestacion
    {
        public List<ESubestacion> mostrarSubestaciones()
        {
            List<ESubestacion> listaEstaciones = new List<ESubestacion>();
            DALSubestacion dalSubestacion = new DALSubestacion();

            listaEstaciones = dalSubestacion.MostrarSubestaciones();
            return listaEstaciones;

        }
        public List<ESubestacion> subestacionxSector(ESector sector)
        {
            List<ESubestacion> listaEstaciones = new List<ESubestacion>();
            DALSubestacion dalSubestacion = new DALSubestacion();

            listaEstaciones = dalSubestacion.SubestacionesxSector(sector);
            return listaEstaciones;
        }
    }
}
