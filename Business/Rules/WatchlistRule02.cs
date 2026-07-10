using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class WatchlistRule67
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Resolve0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<BankFile>>" : string.Join("|", ordered);
        }

        public string Select1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

        public string Format2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

    }
}
// rev 110
