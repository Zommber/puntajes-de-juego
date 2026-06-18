using System;
using System.Drawing;
using System.Windows.Forms;

namespace puntajes_de_juego
{
    public partial class Form1 : Form
    {
        private int[] puntajes = new int[5];
        private int contador = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (contador >= puntajes.Length)
            {
                MessageBox.Show("Lista llena", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRegistrar.Enabled = false;
                return;
            }

            if (!int.TryParse(txtPuntaje.Text.Trim(), out int valor) || valor < 0)
            {
                MessageBox.Show("Ingrese un número válido (no negativo).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPuntaje.Focus();
                return;
            }

            puntajes[contador] = valor;
            contador++;

            lstPuntajes.Items.Add(valor);

            txtPuntaje.Clear();
            txtPuntaje.Focus();

            if (contador >= puntajes.Length)
            {
                MessageBox.Show("Lista llena", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRegistrar.Enabled = false;
            }

            CalcularMetricas();
        }

        private void CalcularMetricas()
        {
            if (contador == 0)
            {
                lblRecord.Text = "N/A";
                return;
            }

            int max = int.MinValue;
            int visitados = 0;

            foreach (int p in puntajes)
            {
                if (visitados >= contador) break;
                if (p > max) max = p;
                visitados++;
            }

            lblRecord.Text = max.ToString();
        }

        private void txtPuntaje_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstPuntajes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}