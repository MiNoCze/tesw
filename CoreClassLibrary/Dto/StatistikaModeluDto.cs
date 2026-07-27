using System;
using System.Collections.Generic;
using System.Text;

namespace CoreClassLibrary.Dto
{
    public class StatistikaModeluDto
    {
        public string VyrobceNazev { get; set; } = String.Empty;
        public string ModelNazev { get; set; } = String.Empty;
        public decimal BezDph { get; set; }
        public decimal VcetneDph { get; set; }
    }
}
