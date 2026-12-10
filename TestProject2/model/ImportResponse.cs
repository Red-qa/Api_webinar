using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.model
{
    internal class ImportResponse
    {
        public string[] channels { get; set; }
        public string jobId { get; set; }

        public object possibleResults { get; set; }
    }
}
