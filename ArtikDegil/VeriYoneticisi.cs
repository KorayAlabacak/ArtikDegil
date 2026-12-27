using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

using System.Collections.Generic;
using System.Linq;

namespace ArtikDegil
{
    public static class VeriYoneticisi
    {
        public static List<GidaIlani> Ilanlar = new List<GidaIlani>();
        public static int SonId = 1;

        
        public static List<GidaIlani> Filtrele(string kategori, string aramaMetni)
        {
            var sorgu = from ilan in Ilanlar
                        where ilan.StokMiktari > 0
                        select ilan;

            if (kategori != "Tümü" && !string.IsNullOrEmpty(kategori))
            {
                sorgu = from ilan in sorgu
                        where ilan.Kategori == kategori
                        select ilan;
            }

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                string aranan = aramaMetni.ToLower();
                sorgu = from ilan in sorgu
                        where ilan.GidaAdi.ToLower().Contains(aranan) || ilan.Bagisci.Ilce.ToLower().Contains(aranan)
                        select ilan;
            }

            return sorgu.ToList();
        }
    }
}