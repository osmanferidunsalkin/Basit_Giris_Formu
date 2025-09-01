using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace c_sharp_notları
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        string isim = "osman", Parola = "12345";
        string userName, Password;


        private void btnGiriş_Click(object sender, EventArgs e)
        {
            userName = kullanıcıAdı.Text;
            Password = Şifre.Text;

            if (userName == isim)
            {
                if (Parola == Password)
                {
                    MessageBox.Show("KULLANICI ADI VE ŞİFRE DOĞRUDUR");
                }

                else
                {
                    MessageBox.Show("ŞİFRE YANLIŞTIR!!!");
                }
            }

            if (userName != isim)
            {
                if (Parola != Password)
                {
                    MessageBox.Show("KULLANICI ADI VE ŞİFRESİ YANLIŞTIR");
                }
                else
                {
                    MessageBox.Show("KULLANICI ADI YANLIŞTIR");
                }   
            }








        }
    }
}
