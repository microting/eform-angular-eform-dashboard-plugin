// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using eFormDashboard.Pn.Services.Common.eFormDashboardPnSettingsService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

namespace eFormDashboard.Pn.Controllers
{
    public class eFormDashboardSettingsController : Controller
    {
        private readonly IeFormDashboardPnSettingsService _eformDashboardPnSettingsService;

        public eFormDashboardSettingsController(IeFormDashboardPnSettingsService eformDashboardPnSettingsService)
        {
            _eformDashboardPnSettingsService = eformDashboardPnSettingsService;
        }

        // [HttpGet]
        // [Authorize(Roles = EformRole.Admin)]
        // [Route("api/eform-dashboard-pn/settings")]
        // public async Task<OperationDataResult<eFormDashboardBaseSettings>> GetSettings()
        // {
        //     return await _eformDashboardPnSettingsService.GetSettings();
        // }
        //
        // [HttpPost]
        // [Authorize(Roles = EformRole.Admin)]
        // [Route("api/eform-dashboard-pn/settings")]
        // public async Task<OperationResult> UpdateSettings([FromBody] eFormDashboardBaseSettings baseSettings)
        // {
        //     return await _eformDashboardPnSettingsService.UpdateSettings(baseSettings);
        // }

        
    }
}