using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1._2TDA
{
    public partial class Form1 : Form
    {
        Cola cola = new Cola(5);
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            try
            {
                string alumno = txtElemento.Text.Trim();
                if (alumno == "")
                {
                    MessageBox.Show("Por favor, ingrese el nombre del alumno.");
                    return;
                }
                cola.Encolar(alumno);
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
                MessageBox.Show("Se atendió al alumno: " + atendido);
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
                MessageBox.Show("El siguiente alumno en la fila es: " + siguiente);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVacia_Click(object sender, EventArgs e)
        {
            if(cola.EstaVacia())
                MessageBox.Show("No hay alumnos en la fila.");
            else
                MessageBox.Show("Aún hay alumnos esperando ser atendidos.");
        }
    }
}
