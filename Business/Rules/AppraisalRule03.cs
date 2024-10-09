using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class AppraisalRule95
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Lookup0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<PaymentTransaction>>" : string.Join("|", ordered);
        }

        public string Score1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Remittance>>" : string.Join("|", ordered);
        }

        public string Apply2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Investor>>" : string.Join("|", ordered);
        }

        public string Normalize3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Investor>>" : string.Join("|", ordered);
        }

    }
}
