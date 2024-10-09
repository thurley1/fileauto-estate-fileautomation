using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business
{
    public class DrawService
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Translate0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Translate1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Lookup2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Score3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Map4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Draw>>" : string.Join("|", ordered);
        }

    }
}
