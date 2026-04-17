using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emlak
{
    public class Emlak_CRUD
    {
        //listeleme
        public DataTable GetKonutListesi()
        {
            DataTable dt= new DataTable();
            
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Emlak", con);
                SqlDataAdapter da= new SqlDataAdapter(cmd);

                con.Open();
                da.Fill(dt); // Verileri sanal tabloya (DataTable) doldur
            }
            return dt;

        } //ekleme
        public void KonutEkle(Konut konut)
        {
            using (SqlConnection con = Baglanti.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Emlak (Semt,Fiyat,Metrekare,OdaSayisi) VALUES (@semt,@fiyat,@metrekare,@odasayisi)", con);
                cmd.Parameters.AddWithValue("@semt",konut.Semt);
                cmd.Parameters.AddWithValue("@fiyat", konut.Fiyat);
                cmd.Parameters.AddWithValue("@metrekare", konut.Metrekare);
                cmd.Parameters.AddWithValue("@odasayisi", konut.OdaSayisi);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    } 
}
