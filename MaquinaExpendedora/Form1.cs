using MaquinaExpendedora.Datos;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MaquinaExpendedora
{
    public partial class ftm_MaquinaExpendedora : Form
    {
        MaquinaEntities db = new MaquinaEntities();
        public ftm_MaquinaExpendedora()
        {
            InitializeComponent();
        }
        int estadoMaquina = 0;
        Productos productoActual = null;
        decimal cambioGlobal = 0;


        private void BuscarProducto(int Codigo)
        {
            productoActual = db.Productos.FirstOrDefault(c => c.Código == Codigo);

            if (productoActual == null)
            {
                lbl_Procesando.Text = "Producto no existe";
                pbx_Estado.BackColor = Color.Gray;
                return;
            }

            lbl_NombreProducto.Text = productoActual.Producto + " - $" + productoActual.Precio;

            if (Codigo == 1)
            {
                pxt_ImagenProducto.Image = Properties.Resources.Cocacola;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 2)
            {
                pxt_ImagenProducto.Image = Properties.Resources.Princesa;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 3)
            {
                pxt_ImagenProducto.Image = Properties.Resources.Kisses;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 4)
            {
                pxt_ImagenProducto.Image = Properties.Resources.Doritos;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 5)
            {
                pxt_ImagenProducto.Image = Properties.Resources.Agua;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 6)
            {
                pxt_ImagenProducto.Image = Properties.Resources.Santal;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 7)
            {
                pxt_ImagenProducto.Image = Properties.Resources.kitkat;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 8)
            {
                pxt_ImagenProducto.Image = Properties.Resources.sopa;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 9)
            {
                pxt_ImagenProducto.Image = Properties.Resources.lays;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 10)
            {
                pxt_ImagenProducto.Image = Properties.Resources.chocorica;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 11)
            {
                pxt_ImagenProducto.Image = Properties.Resources.milka;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 12)
            {
                pxt_ImagenProducto.Image = Properties.Resources.pañuelo;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 13)
            {
                pxt_ImagenProducto.Image = Properties.Resources.mym;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 14)
            {
                pxt_ImagenProducto.Image = Properties.Resources.casabito;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            else if (Codigo == 15)
            {
                pxt_ImagenProducto.Image = Properties.Resources.gatorade;
                pxt_ImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            }

            if (productoActual.Cantidad > 0)
            {
                pbx_Estado.BackColor = Color.Green;
                lbl_Procesando.Text = "Ingrese dinero";
                estadoMaquina = 1;
            }
            else
            {
                pbx_Estado.BackColor = Color.Red;
                lbl_Procesando.Text = "Agotado";
            }

            txt_info.Clear();
        }
        private void btn_0_Click(object sender, EventArgs e)
        {
            txt_info.Text += "0";
        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            txt_info.Text += "1";
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            txt_info.Text += "2";
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            txt_info.Text += "3";
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            txt_info.Text += "4";
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            txt_info.Text += "5";
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            txt_info.Text += "6";
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            txt_info.Text += "7";
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            txt_info.Text += "8";
        }

        private void btn_9_Click(object sender, EventArgs e)
        {
            txt_info.Text += "9";
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (txt_info.Text.Length > 0)
            {
                txt_info.Text = txt_info.Text.Substring(0, txt_info.Text.Length - 1);  
            }
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            ftm_Formulario frm = new ftm_Formulario();
            frm.Show();
        }

        private void btn_Acept_Click(object sender, EventArgs e)
        {
            if (txt_info.Text == "")
            {
                lbl_Procesando.Text = "Ingrese un valor";
                return;
            }

            if (estadoMaquina == 0)
            {
                int codigo = Convert.ToInt32(txt_info.Text);
                BuscarProducto(codigo);
            }
            else if (estadoMaquina == 1)
            {
                ProcesarPago(txt_info.Text);
            }
        }
        private void ProcesarPago(string dineroTexto)
        {
            if (productoActual == null)
            {
                lbl_Procesando.Text = "Seleccione un producto";
                return;
            }

            decimal dinero;
            if (!decimal.TryParse(dineroTexto, out dinero))
            {
                lbl_Procesando.Text = "Entrada inválida";
                return;
            }

            decimal precio = Convert.ToDecimal(productoActual.Precio);

            if (dinero < precio)
            {
                lbl_Procesando.Text = "Dinero insuficiente";
                return;
            }

            decimal cambio = dinero - precio;
            cambioGlobal = cambio;

            productoActual.Cantidad -= 1;
            db.SaveChanges();

            lbl_Procesando.Text = "Procesando...";
            progressBar1.Value = 0;
            timer1.Start();
        }

        private void Reiniciar()
        {
            estadoMaquina = 0;
            txt_info.Clear();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 5;
            }

            if (progressBar1.Value >= 100)
            {
                timer1.Stop();
                progressBar1.Value = 0;

                if (cambioGlobal > 0)
                    lbl_Procesando.Text = "Producto entregado | Cambio: $" + cambioGlobal;
                else
                    lbl_Procesando.Text = "Producto entregado";

                Reiniciar();
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            productoActual = null;

            pxt_ImagenProducto.Image = null;
            lbl_NombreProducto.Text = "";
            lbl_Procesando.Text = "Operación cancelada";

            pbx_Estado.BackColor = Color.Gray;
            Reiniciar();
        }
    }
}
