// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

namespace eFormDashboard.Pn.Services.DashboardService
{
    public interface IDashboardService
    {
        Task<OperationDataResult<DashboardsListModel>> GetAll(DashboardsRequestModel requestModel);
        Task<OperationDataResult<int>> Create(DashboardCreateModel createModel);
        Task<OperationResult> Copy(int dashboardId);
        Task<OperationResult> Update(DashboardEditModel editModel);
        Task<OperationResult> Remove(int dashboardId);

        Task<OperationDataResult<DashboardViewModel>> GetSingleForView(
            int dashboardId,
            bool onlyTextData,
            int? dashBoardItemId = null);

        Task<OperationDataResult<DashboardEditModel>> GetSingleForEdit(int dashboardId);
    }
}