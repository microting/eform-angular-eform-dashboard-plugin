// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards.Export;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

namespace eFormDashboard.Pn.Services.InterviewsService
{
    public interface IInterviewsService
    {
        Task<OperationDataResult<FileStreamModel>> GenerateFile(
            DashboardItemExportRequestModel requestModel);
    }
}