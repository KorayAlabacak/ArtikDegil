using System;
using System.Collections.Generic;
using System.Text;

namespace ArtikDegil
{
    public sealed class Gonullu : KullaniciBase
    {
        public int KurtarilanPaketSayisi { get; set; }

        public Gonullu(string adSoyad, string ilce) : base(adSoyad, ilce)
        {
            this.KurtarilanPaketSayisi = 0;
        }

        public override string RolGetir()
        {
            return "Gönüllü / İhtiyaç Sahibi";
        }

        public override string BilgiOzeti()
        {
            return base.BilgiOzeti() + $" - Kurtarılan: {KurtarilanPaketSayisi} Paket";
        }
    }
}