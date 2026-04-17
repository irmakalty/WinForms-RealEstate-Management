using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Emlak
{
    public partial class Form1 : Form
    {
        Emlak_CRUD islemler=new Emlak_CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }
        void ListeyiYenile()
        {
            gridEmlak.DataSource = islemler.GetKonutListesi();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Konut yeniEv = new Konut(); // 1. Yeni bir Konut nesnesi oluşturuyoruz

            // 2. Kutulardaki verileri nesneye dolduruyoruz
            // Dikkat: Semt, Fiyat, Metrekare -> Babadan (Gayrimenkul) geliyor

            yeniEv.Semt = txtSemt.Text;
            yeniEv.Fiyat = Convert.ToDecimal(txtFiyat.Text);
            yeniEv.Metrekare= Convert.ToInt32(txtMetreKare.Text);

            // OdaSayisi -> Kendisinden (Konut) geliyor
            yeniEv.OdaSayisi= txtOdaSayisi.Text;

            islemler.KonutEkle(yeniEv);
            MessageBox.Show(" ev başarıyla kaydedildi");
            ListeyiYenile();


        }
    }
}
