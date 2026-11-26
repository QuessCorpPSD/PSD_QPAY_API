using QPay.UI.Models.GlobalMaster;
using System.Data;
using static QPay.UI.Models.GlobalMaster.GlobalMasters;

namespace QPay.BAL.IRepository.GlobalMaster
{
    public interface IHsnSacRepository
    {
        Task<DataSet> SearchDetails(string UserId);
        Task<DataSet> GetGSTtype();

        Task<DataSet> ExporttoExcel(string UserId);
        Task<GlobalMastersResponse> Create(HsnSacRequest request);
        Task<GlobalMastersResponse> Edit(HsnSacRequest request);
        Task<GlobalMastersResponse> Delete(int HsnSacId,int UserId);
    }
}
