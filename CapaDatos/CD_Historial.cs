using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Historial
    {
        //Crear el List para almacenar el historial
        private static List<string> historial=new List<string>();

        //Metodo para registrar la operacion 
        public void GuardarOperacion(string operacion)
        {
            historial.Add(operacion);
        }

        //Metodo para obtener el historial
        public List<string> ObtenerHistorial()
        {
            return historial;
        }
    }
}
