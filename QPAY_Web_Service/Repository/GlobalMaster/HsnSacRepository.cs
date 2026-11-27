using Azure.Core;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using QPay.BAL.IRepository.GlobalMaster;
using QPay.DAL.Repository;
using QPay.UI.Customer;
using QPay.UI.Models.GlobalMaster;
using System.Data;
using static QPay.UI.Models.GlobalMaster.GlobalMasters;

namespace QPay.BAL.Repository.GlobalMaster
{
    public class HsnSacRepository : IHsnSacRepository
    {
        private readonly DbRepository _dbRepository;
        private readonly IConfiguration _configuration;
        public HsnSacRepository(DbRepository dbRepository, IConfiguration configuration)
        {
            this._dbRepository = dbRepository;
            this._configuration = configuration;
        }

        public async Task<DataSet> SearchDetails(string UserId)
        {
            var parameters = new Dictionary<string, object?>
            {
                ["@Action"] = "Get",
                ["@UserId"] = UserId
            };
            return _dbRepository.ExecuteStoredProcedureToDataSetAsync("Proc_ManageHsnSac", parameters, 1500);
        }

        public async Task<DataSet> GetGSTtype()
        {
            var parameters = new Dictionary<string, object?>
            {
                ["@Action"] = "GetGstTypes",
            };
            return _dbRepository.ExecuteStoredProcedureToDataSetAsync("Proc_ManageHsnSac", parameters, 1500);
        }

        public async Task<DataSet> ExporttoExcel(string UserId)
        {
            var parameters = new Dictionary<string, object?>
            {
                ["@Action"] = "Export",
                ["@UserId"] = UserId
            };
            return _dbRepository.ExecuteStoredProcedureToDataSetAsync("Proc_ManageHsnSac", parameters, 1500);
        }

        public async Task<GlobalMastersResponse> Create(HsnSacRequest request )
        {
            GlobalMastersResponse globalmastersResponse = new GlobalMastersResponse();

            string storeProcedure = "Proc_ManageHsnSac";
            var parameters = new DynamicParameters();

            parameters.Add("@HsnSacId", request.HsnSacId);
            parameters.Add("@HsnSacCode", request.HsnSacCode.Trim());
            parameters.Add("@Description", request.Description.Trim());
            parameters.Add("@CodeType", request.CodeType);
            parameters.Add("@CGSTPercentage", request.CGSTPercentage);
            parameters.Add("@SGSTPercentage", request.SGSTPercentage);
            parameters.Add("@IGSTPercentage", request.IGSTPercentage);
            parameters.Add("@CessPercentage", request.CessPercentage);
            parameters.Add("@EffectiveFrom", request.EffectiveFrom);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@Action", "Create");
 
            // Replace with your authenticated user ID.
            parameters.Add("@UserId", request.HsnSacId > 0
                ? request.ModifiedBy
                : request.CreatedBy);


            var res = await _dbRepository.GetItemsAsync(storeProcedure, parameters);

            if (!string.IsNullOrWhiteSpace(res))
            {
                try
                {

                    var resultList = JsonConvert.DeserializeObject<List<ResponseModelGST>>(res);
                    var message = resultList?.FirstOrDefault()?.Error_Message ?? string.Empty;

                    if (message.Contains("successfully"))
                    {
                        // Success
                        globalmastersResponse.response = message;
                    }
                    else if (message.Contains("already exists"))
                    {
                        globalmastersResponse.response = message;
                    }
                    else
                    {
                        // Failure
                        globalmastersResponse.response = "Failed";
                    }
                }
                catch
                {
                    globalmastersResponse.response = "Error while processing response.";
                }
            }
            else
            {
                globalmastersResponse.response = "Failed";
            }
            return globalmastersResponse;
        }
        public class ResponseModelGST
        {
            public string? HsnSacId { get; set; }
            public string? Error_Message { get; set; }
        }

        public async Task<GlobalMastersResponse> Edit(HsnSacRequest request)
        {
            GlobalMastersResponse globalmastersResponse = new GlobalMastersResponse();

            string storeProcedure = "Proc_ManageHsnSac";
            var parameters = new DynamicParameters();

            parameters.Add("@Action", "Edit");
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@HsnSacId", request.HsnSacId);
            parameters.Add("@HsnSacCode", request.HsnSacCode.Trim());
            parameters.Add("@Description", request.Description.Trim());
            parameters.Add("@CodeType", request.CodeType);
            parameters.Add("@CGSTPercentage", request.CGSTPercentage);
            parameters.Add("@SGSTPercentage", request.SGSTPercentage);
            parameters.Add("@IGSTPercentage", request.IGSTPercentage);
            parameters.Add("@CessPercentage", request.CessPercentage);
            parameters.Add("@EffectiveFrom", request.EffectiveFrom);
            parameters.Add("@IsActive", request.IsActive);

            // Replace with your authenticated user ID.
            parameters.Add("@UserId", request.HsnSacId > 0
                ? request.ModifiedBy
                : request.CreatedBy);

            var res = await _dbRepository.GetItemsAsync(storeProcedure, parameters);

            if (!string.IsNullOrWhiteSpace(res))
            {
                try
                {
                    var resultList = JsonConvert.DeserializeObject<List<ResponseModel>>(res);
                    var message = resultList?.FirstOrDefault()?.Error_Message ?? string.Empty;

                    if (message.Contains("successfully"))
                    {
                        // Success
                        globalmastersResponse.response = message;
                    }
                    else if (message.Contains("already exists"))
                    {
                        globalmastersResponse.response = message;
                    }
                    else
                    {
                        // Failure
                        globalmastersResponse.response = "Failed";
                    }
                }
                catch
                {
                    globalmastersResponse.response = "Error while processing response.";
                }
            }
            else
            {
                globalmastersResponse.response = "Failed";
            }
            return globalmastersResponse;
        }

        public async Task<GlobalMastersResponse> Delete(int HsnSacId, int UserId)
        {
            GlobalMastersResponse globalmastersResponse = new GlobalMastersResponse();

            string storeProcedure = "Proc_ManageHsnSac";
            var parameters = new DynamicParameters();

            parameters.Add("@Action", "Delete");
            parameters.Add("@HsnSacId", HsnSacId        );
            parameters.Add("@UserId", UserId);

            var res = await _dbRepository.GetItemsAsync(storeProcedure, parameters);

            if (!string.IsNullOrWhiteSpace(res))
            {
                try
                {
                    globalmastersResponse.response = "Deleted Successfully";
                }
                catch
                {
                    globalmastersResponse.response = "Error while processing response.";
                }
            }
            else
            {
                globalmastersResponse.response = "Failed";
            }
            return globalmastersResponse;
        }

    }
}
