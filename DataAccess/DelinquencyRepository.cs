using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.DataAccess
{
    public class DelinquencyRepository
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Score0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RemittanceDetail>>" : string.Join("|", ordered);
        }

        public string Format1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Compute2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<PaymentTransaction>>" : string.Join("|", ordered);
        }

        public string Format3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Format4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupInvestor>>" : string.Join("|", ordered);
        }

    }
}
// rev 36
