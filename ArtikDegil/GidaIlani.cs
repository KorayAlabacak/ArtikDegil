using System;
using System.Collections.Generic;
using System.Text;



namespace ArtikDegil
{
    public class GidaIlani : IRezerveEdilebilir
    {
        private int stokMiktari;
        public int Id { get; set; }
        public string GidaAdi { get; set; }
        public string Kategori { get; set; }
        public Isletme Bagisci { get; set; }
        public string SonOnayKodu { get; private set; }

       
        public int StokMiktari
        {
            get { return stokMiktari; }
            set
            {
                if (value < 0)
                    throw new Exception("Stok miktarı 0'dan küçük olamaz!");
                stokMiktari = value;
            }
        }

        public GidaIlani(int id, string gidaAdi, string kategori, int stok, Isletme bagisci)
        {
            this.Id = id;
            this.GidaAdi = gidaAdi;
            this.Kategori = kategori;
            this.StokMiktari = stok; 
            this.Bagisci = bagisci;
            this.SonOnayKodu = "";
        }

        
        public string RezerveEt(int adet)
        {
            if (adet <= 0)
                throw new Exception("Rezervasyon adedi en az 1 olmalıdır.");
            if (adet > stokMiktari)
                throw new Exception($"Yetersiz stok! Mevcut stok: {stokMiktari}");

            stokMiktari -= adet;

            
            string onEk = GidaAdi.Length >= 3 ? GidaAdi.Substring(0, 3).ToUpper() : GidaAdi.ToUpper();
            Random rnd = new Random();
            SonOnayKodu = $"{onEk}-{rnd.Next(1000, 9999)}";
            return SonOnayKodu;
        }

        public bool TeslimAl(string girilenKod)
        {
            
            if (!string.IsNullOrEmpty(SonOnayKodu) && string.Compare(SonOnayKodu, girilenKod.Trim(), true) == 0)
            {
                SonOnayKodu = ""; 
                return true;
            }
            return false;
        }

       
        public override string ToString()
        {
            return $"[{Id}] {GidaAdi} ({Kategori}) | Stok: {StokMiktari} | {Bagisci.BilgiOzeti()}";
        }
    }
}
