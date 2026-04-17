using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emlak
{
    // Artık Konut sınıfı, Gayrimenkul'ün tüm özelliklerine sahip oldu.
    public class Konut:Gayrimenkul

    {
        // Sadece Konut'a özel olan özellik:
        public string OdaSayisi { get; set; }
    }
}
