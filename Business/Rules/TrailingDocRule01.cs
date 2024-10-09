using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class TrailingDocRule34
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Validate0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RemittanceDetail>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Score2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Normalize3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RemittanceDetail>>" : string.Join("|", ordered);
        }

        public string Select4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Remittance>>" : string.Join("|", ordered);
        }

        public string Score5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

    }
}
