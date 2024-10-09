using System.ServiceModel;

namespace Harborline.Portal.Services
{
    [ServiceContract]
    public interface IInvestorReporting
    {
        [OperationContract]
        string Latest(string investorCode);
    }

    public class InvestorReportingService : IInvestorReporting
    {
        public string Latest(string investorCode)
        {
            return string.IsNullOrWhiteSpace(investorCode) ? "unknown" : investorCode.ToUpperInvariant();
        }
    }
}
