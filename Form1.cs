using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TDA_E1_2
{
    public partial class Form1 : Form
    {
        Cola cola = new Cola(5);
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            try
            {
                string cliente = txtElemento.Text.Trim();
                if (cliente == "")
                {
                    MessageBox.Show("Escribe el nombre del cliente.");
                    return;
                }
                cola.Encolar(cliente);
                lblCola.Text = cola.MostrarCola();
                txtElemento.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            try
            {
                string atendido = cola.Desencolar();
                MessageBox.Show("Se atendió a: " + atendido);
                lblCola.Text = cola.MostrarCola();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            try
            {
                string siguiente = cola.Peek();
                MessageBox.Show("El siguiente cliente es: " + siguiente);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVacia_Click(object sender, EventArgs e)
        {
            if (cola.EstaVacia())
                MessageBox.Show("No hay clientes en la fila.");
            else
                MessageBox.Show("Aún hay clientes esperando.");
        }
    }
}
