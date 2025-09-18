using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Operacion
    {
        private CD_Historial historial= new CD_Historial();
        private double resultado = 0;

        //Sumar
        public double OperacionSuma(double a,double b)
        {
            resultado = a+b;
            historial.GuardarOperacion($"{a} + {b} = {resultado}");
            return resultado;
        }

        //Restar
        public double OperacionResta(double a, double b)
        {
            resultado = a - b;
            historial.GuardarOperacion($"{a} - {b} = {resultado}");
            return resultado;
        }

        //Multiplicar
        public double OperacionMultiplicacion(double a, double b)
        {
            resultado = a * b;
            historial.GuardarOperacion($"{a} * {b} = {resultado}");
            return resultado;
        }

        //Dividir
        public double OperacionDivision(double a, double b)
        {
            resultado = b!=0 ? a / b : 0;
            historial.GuardarOperacion($"{a} / {b} = {Math.Round(resultado,2)}");
            return Math.Round(resultado,2);
        }

        //Listar
        public List<string> OperacionListar()
        {
            return historial.ObtenerHistorial();
        }
    }//clase
}
