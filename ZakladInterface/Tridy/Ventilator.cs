using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public class Ventilator : IOvladani
    {
        public bool JeZapnuto { get; set; }

        public void Zapni()
        {
            JeZapnuto = true;
        }

        public void Vypni()
        {
            JeZapnuto = false;
        }
    }
}
