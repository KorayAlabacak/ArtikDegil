using System;
using System.Collections.Generic;
using System.Text;

namespace ArtikDegil
{
    public interface IRezerveEdilebilir
    {
        string RezerveEt(int adet);
        bool TeslimAl(string girilenKod);
    }
}
