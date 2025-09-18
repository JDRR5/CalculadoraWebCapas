using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using CapaNegocio;

namespace CapaPresentacion
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        //Crear el objeto de negocio
        CN_Operacion operacion = new CN_Operacion();

        protected void btnSumar_Click(object sender, EventArgs e)
        {
            double n1=double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResultado.Text = "Resultado: " + operacion.Sumar(n1,n2);
            dgvHistorial.DataSource = operacion.Listar();
            dgvHistorial.DataBind();
        }

        protected void btnRestar_Click(object sender, EventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResultado.Text = "Resultado: " + operacion.Restar(n1, n2);
            dgvHistorial.DataSource = operacion.Listar();
            dgvHistorial.DataBind();
        }

        protected void btnMultiplicar_Click(object sender, EventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResultado.Text = "Resultado: " + operacion.Multiplicar(n1, n2);
            dgvHistorial.DataSource = operacion.Listar();
            dgvHistorial.DataBind();
        }

        protected void btnDividir_Click(object sender, EventArgs e)
        {
            double n1 = double.Parse(txtNum1.Text);
            double n2 = double.Parse(txtNum2.Text);
            lblResultado.Text = "Resultado: " + operacion.Dividir(n1, n2);
            dgvHistorial.DataSource = operacion.Listar();
            dgvHistorial.DataBind();
        }
    }
}