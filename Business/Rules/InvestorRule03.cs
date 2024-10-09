using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class InvestorRule82
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Lookup0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Lookup2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

        public string Validate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Validate4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<EscrowDisbursement>>" : string.Join("|", ordered);
        }

        public string Compute5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

    }
}
