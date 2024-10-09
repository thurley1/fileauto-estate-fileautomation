using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class CovenantRule114
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Validate0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Lookup1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<BankFile>>" : string.Join("|", ordered);
        }

        public string Translate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Map3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Draw>>" : string.Join("|", ordered);
        }

        public string Score4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

    }
}
