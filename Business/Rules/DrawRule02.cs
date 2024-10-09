using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class DrawRule63
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Normalize0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ErrorQueue>>" : string.Join("|", ordered);
        }

        public string Lookup1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

    }
}
