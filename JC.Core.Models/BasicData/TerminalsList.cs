using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.BasicData
{
    public class TerminalsList
    {
        public List<Terminals> Rows { get; set; }

        public int total { get; set; }

        public int records { get; set; }

        public int page { get; set; }
    }
}
