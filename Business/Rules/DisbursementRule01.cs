using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class DisbursementRule48
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Validate0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Format1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<FileIngestLog>>" : string.Join("|", ordered);
        }

        public string Merge2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<PaymentTransaction>>" : string.Join("|", ordered);
        }

        public string Compute3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<JobRunLog>>" : string.Join("|", ordered);
        }

        public string Compute4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Format5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

    }
}
// rev 48
