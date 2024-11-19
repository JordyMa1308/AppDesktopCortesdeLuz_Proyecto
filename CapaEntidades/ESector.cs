using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class ESector
    {
        public int Id { get; set; }
        public ESubestacion Subestacion { get; set; }
        public string Nombre { get; set; }
    }
}

