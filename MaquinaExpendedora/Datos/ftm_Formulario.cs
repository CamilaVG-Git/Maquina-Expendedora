using MaquinaExpendedora.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaquinaExpendedora.Datos
{
    public partial class ftm_Formulario : Form
    {
        MaquinaEntities db = new MaquinaEntities();
        public ftm_Formulario()
        {
            InitializeComponent();
        }

        private void btn_UpdateProduct_Click(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(txt_Codigo.Text);

            var producto = db.Productos.FirstOrDefault(p => p.Código == codigo);

            if (producto == null)
            {
                producto = new Productos();
                producto.Código = codigo;

                db.Productos.Add(producto);
            }

            producto.Producto = txt_Producto.Text;
            producto.Precio = Convert.ToDecimal(txt_Precio.Text);
            producto.Cantidad = Convert.ToInt32(txt_Cantidad.Text);

            db.SaveChanges();

            MessageBox.Show("Producto guardado correctamente");
        }
        private void CargarProductos()
        {
            dataGridView1.DataSource = db.Productos.ToList();
        }

        private void ftm_Formulario_Load(object sender, EventArgs e)
        {
            CargarProductos();
            db.SaveChanges();
            CargarProductos();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                txt_Producto.Text = fila.Cells["Producto"].Value.ToString();
                txt_Codigo.Text = fila.Cells["Código"].Value.ToString();
                txt_Precio.Text = fila.Cells["Precio"].Value.ToString();
                txt_Cantidad.Text = fila.Cells["Cantidad"].Value.ToString();
            }
        }
    }
}
