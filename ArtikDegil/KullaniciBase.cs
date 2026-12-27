using System;
using System.Collections.Generic;
using System.Text;

namespace ArtikDegil
{
    public abstract class KullaniciBase
    {
        protected string adSoyad;
        protected string ilce;

        public string AdSoyad
        {
            get { return adSoyad; }
            set { adSoyad = value; }
        }

        public string Ilce
        {
            get { return ilce; }
            set { ilce = value; }
        }

        public KullaniciBase(string adSoyad, string ilce)
        {
            this.adSoyad = adSoyad;
            this.ilce = ilce;
        }

        
        public abstract string RolGetir();

       
        public virtual string BilgiOzeti()
        {
            return $"{adSoyad} ({ilce})";
        }
    }
}
