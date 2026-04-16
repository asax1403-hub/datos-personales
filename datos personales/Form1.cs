using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace datos_personales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void botonresumen_Click(object sender, EventArgs e)
        {
            
            var nombre = txtboxnombre.Text.Trim();
            var apellidoP = txtboxapellidopaterno.Text.Trim();
            var apellidoM = txtboxapellidomaterno.Text.Trim();

            var intereses = new List<string>();
            if (checkcorrer.Checked) intereses.Add(checkcorrer.Text);
            if (checknadar.Checked) intereses.Add(checknadar.Text);
            if (checkpintar.Checked) intereses.Add(checkpintar.Text);
            if (checkmanejar.Checked) intereses.Add(checkmanejar.Text);
            if (checkcantar.Checked) intereses.Add(checkcantar.Text);
            if (checkbailar.Checked) intereses.Add(checkbailar.Text);

            var interesesTexto = intereses.Count > 0 ? string.Join(", ", intereses) : "Ninguno";

            string deporte;
            if (radiofutbol.Checked) deporte = radiofutbol.Text;
            else if (radiobasketball.Checked) deporte = radiobasketball.Text;
            else if (radiotenis.Checked) deporte = radiotenis.Text;
            else if (radiogolf.Checked) deporte = radiogolf.Text;
            else deporte = "No seleccionado";

            string nivel;
            if (radiobasico.Checked) nivel = radiobasico.Text;
            else if (radiointermedio.Checked) nivel = radiointermedio.Text;
            else if (radioavanzado.Checked) nivel = radioavanzado.Text;
            else nivel = "No seleccionado";

            var sb = new StringBuilder();
            sb.AppendLine("Resumen de datos:");
            sb.AppendLine();
            sb.AppendLine($"Nombre: {nombre}");
            sb.AppendLine($"Apellido paterno: {apellidoP}");
            sb.AppendLine($"Apellido materno: {apellidoM}");
            sb.AppendLine();
            sb.AppendLine($"Intereses: {interesesTexto}");
            sb.AppendLine($"Deporte: {deporte}");
            sb.AppendLine($"Nivel: {nivel}");

            MessageBox.Show(sb.ToString(), "Resumen", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
  }

