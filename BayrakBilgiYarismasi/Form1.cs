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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace BayrakBilgiYarismasi
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_start_Click(object sender, EventArgs e)
        {
            if (txt_nickname.Text == "") // Bir şey girilmemişse uyarı veriyor.
            {
                MessageBox.Show("Oyuncu Adı Girilmeden Oyun Başlamaz");
            }
            else
            {
                Form2 form2 = new Form2(); 
                form2.Show();  // Diğer formu açıyor.
            }
        }
    }
}
