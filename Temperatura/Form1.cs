using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificarClima_Click(object sender, EventArgs e)
        {
            // Verificar se o campo está vazio:
            if (txbTemperatura.Text == "")
            {
                MessageBox.Show("Digite uma Temperatura Válida!!", "Erro!",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Pegar os valores do Forms:
                double temperatura = double.Parse(txbTemperatura.Text);

                // Verificar qual temperatura o usúario digitou:
                if (temperatura < 15)
                {
                    // Mudar a imagem:
                    pibTemperatura.Image = Properties.Resources.IconFrio_png;
                    lblResultado.Text = $"{temperatura}°C é considerado um clima frio para a data {DateTime.Now}.";
                }
                else if (temperatura < 30)
                {
                    // Mudar a imagem:
                    pibTemperatura.Image = Properties.Resources.IconSolNuvem_png;
                    lblResultado.Text = $"{temperatura}°C é considerado um clima agradável para a data {DateTime.Now}.";
                }
                else
                {
                    pibTemperatura.Image = Properties.Resources.IconSol_png;
                    lblResultado.Text = $"{temperatura}°C é considerado um clima quente para a data {DateTime.Now}.";
                }
            }
        }
    }
}
