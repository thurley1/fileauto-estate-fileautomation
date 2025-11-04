using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business
{
    public class WatchlistService
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Normalize0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Format1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Map2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<FileIngestLog>>" : string.Join("|", ordered);
        }

        public string Map3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Escrow>>" : string.Join("|", ordered);
        }

        public string Validate4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Borrower>>" : string.Join("|", ordered);
        }

        public string Normalize5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

    }
}
// rev 68
