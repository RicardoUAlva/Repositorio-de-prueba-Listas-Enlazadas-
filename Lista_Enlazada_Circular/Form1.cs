using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Enlazada_Circular
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Lista li = new Lista();

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            li.Listar(listBox1);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            li.InsertarFinal(int.Parse(textNuevo.Text));
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (li.Buscar(int.Parse(textNuevo.Text)))
            {
                MessageBox.Show("Dato encontrado");
            }
            else
            {
                MessageBox.Show("Dato no encontrado");
            }
        }

        private void textModifica_TextChanged(object sender, EventArgs e)
        {

        }

        private void textNuevo_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonInicio_Click(object sender, EventArgs e)
        {
            li.InsertarInicio(int.Parse(textNuevo.Text));
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            li.Eliminar(int.Parse(textNuevo.Text));
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            li.Modificar(int.Parse(textNuevo.Text), int.Parse(textModifica.Text));
        }
    }
}
