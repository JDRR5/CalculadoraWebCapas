using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CapaDatos;

namespace CapaNegocio
{
    public class CN_Operacion
    {
        //Crear el objeto de la capa de datos
        CD_Operacion operacion=new CD_Operacion();

        public double Sumar(double a,double b)
        {
            return operacion.OperacionSuma(a,b);
        }

        public double Restar(double a, double b)
        {
            return operacion.OperacionResta(a, b);
        }

        public double Multiplicar(double a, double b)
        {
            return operacion.OperacionMultiplicacion(a, b);
        }

        public double Dividir(double a, double b)
        {
            return operacion.OperacionDivision(a, b);
        }

        public List<string> Listar()
        {
            return operacion.OperacionListar();
        }
    }//clase
}
