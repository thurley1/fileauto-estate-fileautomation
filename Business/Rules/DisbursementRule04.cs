using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Portal.Business.Rules
{
    public class DisbursementRule126
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Format0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Resolve1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RemittanceDetail>>" : string.Join("|", ordered);
        }

    }
}
