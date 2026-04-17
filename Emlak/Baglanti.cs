using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Emlak
{
    public class Baglanti
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection ("Server=.\\SQLEXPRESS;Database=EMLAK_BD;Trusted_Connection=True;");
        }

    }
}
