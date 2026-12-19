using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BayrakBilgiYarismasi
{
    public partial class Form2: Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        List<int> flags = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 }; // Fotoğrafları listedeki sayılarla eşleştirdik.
        int score = 0; // Kaç tanesini doğru bildiğimizi hesaplayabilmek için.
        int counter = 0; // Oyunun 5 soru sorma hakkını tutmak için.
        int a; // Listeden random olarak çıkan elemanı atamak için.

        private void Form2_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int index = rnd.Next(flags.Count);  // flags listesinden rastgele bir index seçiyor ve bu indexi "index" adındaki değişkene atıyor.
            a = flags[index]; 
            flags.RemoveAt(index); // Rasgele seçilen elemanın kendisini tekrar etmemesini sağlıyor.

            if (a == 1)
            {
                pictureBox1.Image = Properties.Resources.ABD;  //pictureBox1'in hangi resmi göstereceğini belirtiyor.
                lbl_trueAnswer.Text = "ABD"; //Doğru yanıt. 
            }
            if (a == 2)
            {
                pictureBox1.Image = Properties.Resources.Almanya;
                lbl_trueAnswer.Text = "Almanya";
            }
            if (a == 3)
            {
                pictureBox1.Image = Properties.Resources.Arjantin;
                lbl_trueAnswer.Text = "Arjantin";
            }
            if (a == 4)
            {
                pictureBox1.Image = Properties.Resources.Avustralya;
                lbl_trueAnswer.Text = "Avustralya";
            }
            if (a == 5)
            {
                pictureBox1.Image = Properties.Resources.Azerbaycan;
                lbl_trueAnswer.Text = "Azerbaycan";
            }
            if (a == 6)
            {
                pictureBox1.Image = Properties.Resources.Belcika;
                lbl_trueAnswer.Text = "Belçika";
            }
            if (a == 7)
            {
                pictureBox1.Image = Properties.Resources.Birlesik_Krallik;
                lbl_trueAnswer.Text = "Birleşik Krallık";
            }
            if (a == 8)
            {
                pictureBox1.Image = Properties.Resources.Brezilya;
                lbl_trueAnswer.Text = "Brezilya";
            }
            if (a == 9)
            {
                pictureBox1.Image = Properties.Resources.Bulgaristan;
                lbl_trueAnswer.Text = "Bulgaristan";
            }
            if (a == 10)
            {
                pictureBox1.Image = Properties.Resources.Cin;
                lbl_trueAnswer.Text = "Çin";
            }
            if (a == 11)
            {
                pictureBox1.Image = Properties.Resources.Fransa;
                lbl_trueAnswer.Text = "Fransa";
            }
            if (a == 12)
            {
                pictureBox1.Image = Properties.Resources.Guney_Kore;
                lbl_trueAnswer.Text = "Güney Kore";
            }
            if (a == 13)
            {
                pictureBox1.Image = Properties.Resources.Ispanya;
                lbl_trueAnswer.Text = "İspanya";
            }
            if (a == 14)
            {
                pictureBox1.Image = Properties.Resources.Italya;
                lbl_trueAnswer.Text = "İtalya";
            }
            if (a == 15)
            {
                pictureBox1.Image = Properties.Resources.Japonya;
                lbl_trueAnswer.Text = "Japonya";
            }
            if (a == 16)
            {
                pictureBox1.Image = Properties.Resources.Kanada;
                lbl_trueAnswer.Text = "Kanada";
            }
            if (a == 17)
            {
                pictureBox1.Image = Properties.Resources.Rusya;
                lbl_trueAnswer.Text = "Rusya";
            }
            if (a == 18)
            {
                pictureBox1.Image = Properties.Resources.Turkiye;
                lbl_trueAnswer.Text = "Türkiye";
            }
            if (a == 19)
            {
                pictureBox1.Image = Properties.Resources.Ukrayna;
                lbl_trueAnswer.Text = "Ukrayna";
            }
            if (a == 20)
            {
                pictureBox1.Image = Properties.Resources.Yunanistan;
                lbl_trueAnswer.Text = "Yunanistan";
            }
            lbl_trueCountry.Visible = false; // Doğru Ülke: yazısının gözükmesini engelliyor.
            lbl_trueAnswer.Visible = false; // Doğru yanıtın gözükmesini engelliyor.
            btn_nextFlag.Enabled = false; // Sonraki bayrak butonuna basılmamasını sağlıyor.
        }

        private void btn_nextFlag_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int index = rnd.Next(flags.Count);
            a = flags[index];
            flags.RemoveAt(index);


            if (a == 1)
            {
                pictureBox1.Image = Properties.Resources.ABD;
                lbl_trueAnswer.Text = "ABD";
            }
            if (a == 2)
            {
                pictureBox1.Image = Properties.Resources.Almanya;
                lbl_trueAnswer.Text = "Almanya";
            }
            if (a == 3)
            {
                pictureBox1.Image = Properties.Resources.Arjantin;
                lbl_trueAnswer.Text = "Arjantin";
            }
            if (a == 4)
            {
                pictureBox1.Image = Properties.Resources.Avustralya;
                lbl_trueAnswer.Text = "Avustralya";
            }
            if (a == 5)
            {
                pictureBox1.Image = Properties.Resources.Azerbaycan;
                lbl_trueAnswer.Text = "Azerbaycan";
            }
            if (a == 6)
            {
                pictureBox1.Image = Properties.Resources.Belcika;
                lbl_trueAnswer.Text = "Belçika";
            }
            if (a == 7)
            {
                pictureBox1.Image = Properties.Resources.Birlesik_Krallik;
                lbl_trueAnswer.Text = "Birleşik Krallık";
            }
            if (a == 8)
            {
                pictureBox1.Image = Properties.Resources.Brezilya;
                lbl_trueAnswer.Text = "Brezilya";
            }
            if (a == 9)
            {
                pictureBox1.Image = Properties.Resources.Bulgaristan;
                lbl_trueAnswer.Text = "Bulgaristan";
            }
            if (a == 10)
            {
                pictureBox1.Image = Properties.Resources.Cin;
                lbl_trueAnswer.Text = "Çin";
            }
            if (a == 11)
            {
                pictureBox1.Image = Properties.Resources.Fransa;
                lbl_trueAnswer.Text = "Fransa";
            }
            if (a == 12)
            {
                pictureBox1.Image = Properties.Resources.Guney_Kore;
                lbl_trueAnswer.Text = "Güney Kore";
            }
            if (a == 13)
            {
                pictureBox1.Image = Properties.Resources.Ispanya;
                lbl_trueAnswer.Text = "İspanya";
            }
            if (a == 14)
            {
                pictureBox1.Image = Properties.Resources.Italya;
                lbl_trueAnswer.Text = "İtalya";
            }
            if (a == 15)
            {
                pictureBox1.Image = Properties.Resources.Japonya;
                lbl_trueAnswer.Text = "Japonya";
            }
            if (a == 16)
            {
                pictureBox1.Image = Properties.Resources.Kanada;
                lbl_trueAnswer.Text = "Kanada";
            }
            if (a == 17)
            {
                pictureBox1.Image = Properties.Resources.Rusya;
                lbl_trueAnswer.Text = "Rusya";
            }
            if (a == 18)
            {
                pictureBox1.Image = Properties.Resources.Turkiye;
                lbl_trueAnswer.Text = "Türkiye";
            }
            if (a == 19)
            {
                pictureBox1.Image = Properties.Resources.Ukrayna;
                lbl_trueAnswer.Text = "Ukrayna";
            }
            if (a == 20)
            {
                pictureBox1.Image = Properties.Resources.Yunanistan;
                lbl_trueAnswer.Text = "Yunanistan";
            }
            comboBox1.Text = "";
            btn_nextFlag.Enabled = false;
            lbl_trueCountry.Visible = false;
            lbl_trueAnswer.Visible = false;
            btn_send.Enabled = true; // Gönder butonunu aktif hale getiriyor.
            counter += 1;
            if (counter == 5)
            {
                MessageBox.Show("Oyun Bitti");
                Application.Exit(); //Uygulamayı kapatıyor.
            }
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            if (a == 1)
            {
                if (comboBox1.Text == "ABD") // ComboBox ile pictureBox arasında bağlantıyı kontrol ediyor.
                {
                    lbl_trueCountry.Visible = true; // Doğru ülke: yazısını görünür hale getiriyor.
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green; // Doğru cevabın rengini yeşil yapıyor.
                    lbl_trueAnswer.Visible = true; // Doğru cevabı görünür yapıyor.
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true; // Sonraki bayrak butonunu aktif hale getiriyor.
                    btn_send.Enabled = false;  // Gönder butonunu devredışı bırakıyor.

                }
                else
                {
                    if (comboBox1.Text == "") // Boşluk kontrolü.
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red; // Doğru cevabın rengini kırmızı yapıyor.
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 2)
            {
                if (comboBox1.Text == "Almanya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 3)
            {
                if (comboBox1.Text == "Arjantin")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 4)
            {
                if (comboBox1.Text == "Avustralya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 5)
            {
                if (comboBox1.Text == "Azerbaycan")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 6)
            {
                if (comboBox1.Text == "Belçika")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 7)
            {
                if (comboBox1.Text == "Birleşik Krallık")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 8)
            {
                if (comboBox1.Text == "Brezilya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 9)
            {
                if (comboBox1.Text == "Bulgaristan")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }                  
                }
            }
            if (a == 10)
            {
                if (comboBox1.Text == "Çin")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 11)
            {
                if (comboBox1.Text == "Fransa")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 12)
            {
                if (comboBox1.Text == "Güney Kore")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 13)
            {
                if (comboBox1.Text == "İspanya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 14)
            {
                if (comboBox1.Text == "İtalya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 15)
            {
                if (comboBox1.Text == "Japonya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 16)
            {
                if (comboBox1.Text == "Kanada")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 17)
            {
                if (comboBox1.Text == "Rusya")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 18)
            {
                if (comboBox1.Text == "Türkiye")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 19)
            {
                if (comboBox1.Text == "Ukrayna")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            if (a == 20)
            {
                if (comboBox1.Text == "Yunanistan")
                {
                    lbl_trueCountry.Visible = true;
                    lbl_trueAnswer.ForeColor = System.Drawing.Color.Green;
                    lbl_trueAnswer.Visible = true;
                    score += 1;
                    lbl_score.Text = "[" + score + "/5]";
                    MessageBox.Show("Doğru Yanıt.");
                    btn_nextFlag.Enabled = true;
                    btn_send.Enabled = false;

                }
                else
                {
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Lütfen bir cevap girin.");
                        lbl_trueCountry.Visible = false;
                        lbl_trueAnswer.Visible = false;
                        btn_nextFlag.Enabled = false;
                        btn_send.Enabled = true;
                    }
                    else
                    {
                        lbl_trueCountry.Visible = true;
                        lbl_trueAnswer.ForeColor = System.Drawing.Color.Red;
                        lbl_trueAnswer.Visible = true;
                        MessageBox.Show("Yanlış Yanıt.");
                        btn_nextFlag.Enabled = true;
                        btn_send.Enabled = false;
                    }
                }
            }
            
                
            
        }
    }
}
