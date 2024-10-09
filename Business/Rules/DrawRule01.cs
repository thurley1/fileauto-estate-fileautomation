using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class DrawRule37
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Compute0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Resolve1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Score2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<JobRunLog>>" : string.Join("|", ordered);
        }

    }
}
