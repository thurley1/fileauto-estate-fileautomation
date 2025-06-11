using System.ServiceModel;

namespace Harborline.Portal.Services
{
    [ServiceContract]
    public class CustodialService
    {
        [OperationContract]
        public int Outstanding(string loanNumber)
        {
            return loanNumber == null ? 0 : loanNumber.Length;
        }
    }
}
// rev 42
