using DAO;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace last_test
{
    public partial class Form1 : Form
    {
        private personaDAO personaDAO = new personaDAO();
    


    
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            personaDAO.Push(tbNombre, tbApellido, tbProfesion, tbSalario, listBox1);
            MessageBox.Show($"Personas en pila: {personaDAO.Count()}");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            personaDAO.Pop(listBox1);
            MessageBox.Show($"Personas en pila: {personaDAO.Count()}");
        }

        private void btnVerTope_Click(object sender, EventArgs e)
        {
            personaDAO.Peek();
        }
    }
}
