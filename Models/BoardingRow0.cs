using System;

namespace Harborline.Portal.Models
{
    public class BoardingRow0
    {
        public string LoanNumber { get; set; }
        public string Status { get; set; }
        public string SourceFile { get; set; }
        public string Reference { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
