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
        public ftm_MaquinaExpendedora()
        {
            InitializeComponent();
            MaquinaEntities db = new MaquinaEntities();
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
    }
}
