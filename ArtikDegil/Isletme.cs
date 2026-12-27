using System;
using System.Collections.Generic;
using System.Text;

namespace ArtikDegil
{
    public class Isletme : KullaniciBase
    {
        public string IsletmeTuru { get; set; }

        public Isletme(string adSoyad, string ilce, string isletmeTuru) : base(adSoyad, ilce)
        {
            this.IsletmeTuru = isletmeTuru;
        }

        public override string RolGetir()
        {
            return "Bağışçı İşletme";
        }

        public override string BilgiOzeti()
        {
            return base.BilgiOzeti() + $" - [{IsletmeTuru}]";
        }
    }
}
