using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class EscrowRule02
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Map0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Draw>>" : string.Join("|", ordered);
        }

        public string Resolve1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Draw>>" : string.Join("|", ordered);
        }

        public string Resolve2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LoanBalance>>" : string.Join("|", ordered);
        }

        public string Normalize3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Remittance>>" : string.Join("|", ordered);
        }

        public string Compute4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Apply5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupInvestor>>" : string.Join("|", ordered);
        }

    }
}
// rev 83
