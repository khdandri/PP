using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Models
{
    public class ImportResult
    {
        public int TotalProcessed { get; set; }
        public int ValidCount { get; set; }
        public int InvalidCount { get; set; }
        public List<string> Errors { get; set; } = new();
    
}
}
