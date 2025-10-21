using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DAO
{
    public class personaDAO
    {
        private Stack<string> pilaPersonas = new Stack<string>();

        public void Push(TextBox tbNombre, TextBox tbApellido, TextBox tbProfesion, TextBox tbSalario, ListBox listBox)
        {
            string nombre = tbNombre.Text.Trim();
            string apellido = tbApellido.Text.Trim();
            string profesion = tbProfesion.Text.Trim();
            string salarioTexto = tbSalario.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) ||
                string.IsNullOrEmpty(profesion) || string.IsNullOrEmpty(salarioTexto))
            {
                MessageBox.Show("Debe llenar todos los campos antes de agregar.");
                return;
            }

            // ✅ Validar que el salario sea numérico
            if (!decimal.TryParse(salarioTexto, out decimal salario))
            {
                MessageBox.Show("El campo 'Salario' debe ser un número válido.");
                tbSalario.Focus();
                return;
            }

            string persona = $"{nombre} {apellido} - {profesion} - C${salario:F2}";
            pilaPersonas.Push(persona);
            ActualizarListBox(listBox);

            tbNombre.Clear();
            tbApellido.Clear();
            tbProfesion.Clear();
            tbSalario.Clear();
        }

        public void Pop(ListBox listBox)
        {
            if (pilaPersonas.Count == 0)
            {
                MessageBox.Show("No hay elementos para eliminar.");
                return;
            }

            pilaPersonas.Pop();
            ActualizarListBox(listBox);
        }

        public void Peek()
        {
            if (pilaPersonas.Count == 0)
            {
                MessageBox.Show("La pila está vacía.");
                return;
            }

            string tope = pilaPersonas.Peek();
            MessageBox.Show($"Tope actual:\n{tope}");
        }

        public int Count()
        {
            return pilaPersonas.Count;
        }

        private void ActualizarListBox(ListBox listBox)
        {
            listBox.Items.Clear();
            foreach (var persona in pilaPersonas)
            {
                listBox.Items.Add(persona);
            }
        }
    }
}
