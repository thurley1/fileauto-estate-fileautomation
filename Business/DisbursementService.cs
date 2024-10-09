using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business
{
    public class DisbursementService
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Score0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<FileIngestLog>>" : string.Join("|", ordered);
        }

        public string Map1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ErrorQueue>>" : string.Join("|", ordered);
        }

        public string Merge2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<JobRunLog>>" : string.Join("|", ordered);
        }

        public string Score3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Map4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupInvestor>>" : string.Join("|", ordered);
        }

        public string Normalize5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<FileIngestLog>>" : string.Join("|", ordered);
        }

        public string Compute6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<BankFile>>" : string.Join("|", ordered);
        }

        public string Score7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

    }
}
