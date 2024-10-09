using System;

namespace Harborline.Portal.Models
{
    public class BankFileRow0
    {
        public string Status { get; set; }
        public string LoanNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Comment { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
