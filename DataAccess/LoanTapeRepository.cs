using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.DataAccess
{
    public class LoanTapeRepository
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Format0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupLoanStatus>>" : string.Join("|", ordered);
        }

        public string Score2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LoanBalance>>" : string.Join("|", ordered);
        }

        public string Validate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

        public string Validate4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<FileIngestLog>>" : string.Join("|", ordered);
        }

    }
}
