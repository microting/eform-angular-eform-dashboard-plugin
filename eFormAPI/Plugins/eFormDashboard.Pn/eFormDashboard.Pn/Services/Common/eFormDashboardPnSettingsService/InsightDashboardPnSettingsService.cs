// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Security.Claims;
using eFormDashboard.Pn.Services.Common.eFormDashboardLocalizationService;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microting.eFormDashboardBase.Infrastructure.Data;

namespace eFormDashboard.Pn.Services.Common.eFormDashboardPnSettingsService
{
    public class eFormDashboardPnSettingsService : IeFormDashboardPnSettingsService
    {
        private readonly ILogger<eFormDashboardPnSettingsService> _logger;
        private readonly IeFormDashboardLocalizationService _localizationService;
        private readonly eFormDashboardPnDbContext _dbContext;
        // private readonly IPluginDbOptions<eFormDashboardBaseSettings> _options;
        private readonly IHttpContextAccessor _httpContextAccessor;
        
        public eFormDashboardPnSettingsService(ILogger<eFormDashboardPnSettingsService> logger,
            IeFormDashboardLocalizationService localizationService,
            eFormDashboardPnDbContext dbContext,
            // IPluginDbOptions<eFormDashboardBaseSettings> options,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _dbContext = dbContext;
            // _options = options;
            _httpContextAccessor = httpContextAccessor;
            _localizationService = localizationService;
        }
        
        // public async Task<OperationDataResult<eFormDashboardBaseSettings>> GetSettings()
        // {
        //     try
        //     {
        //         var option = _options.Value;
        //
        //         if (option?.SdkConnectionString == "...")
        //         {
        //             var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;
        //
        //             var dbNameSection = Regex.Match(connectionString, @"(Database=(...)_eform-angular-\w*-plugin;)").Groups[0].Value;
        //             var dbPrefix = Regex.Match(connectionString, @"Database=(\d*)_").Groups[1].Value;
        //             var sdk = $"Database={dbPrefix}_SDK;";
        //             connectionString = connectionString.Replace(dbNameSection, sdk);
        //             await _options.UpdateDb(settings => { settings.SdkConnectionString = connectionString;}, _dbContext, UserId);
        //         }
        //
        //         return new OperationDataResult<eFormDashboardBaseSettings>(true, option);
        //     }
        //     catch(Exception e)
        //     {
        //         Trace.TraceError(e.Message);
        //         _logger.LogError(e.Message);
        //         return new OperationDataResult<eFormDashboardBaseSettings>(false,
        //             _localizationService.GetString("ErrorWhileObtainingDashboardSettings"));
        //     }
        // }
        //
        // public async Task<OperationResult> UpdateSettings(eFormDashboardBaseSettings baseSettings)
        // {
        //     try
        //     {
        //         await _options.UpdateDb(settings =>
        //         {
        //             settings.SdkConnectionString = baseSettings.SdkConnectionString;
        //         }, _dbContext, UserId);
        //
        //         return new OperationResult(true,
        //             _localizationService.GetString("SettingsHaveBeenUpdatedSuccessfully"));
        //     }
        //     catch(Exception e)
        //     {
        //         Trace.TraceError(e.Message);
        //         _logger.LogError(e.Message);
        //         return new OperationResult(false, _localizationService.GetString("ErrorWhileUpdatingSettings"));
        //     }
        // }
        
        public int UserId
        {
            get
            {
                var value = _httpContextAccessor?.HttpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                return value == null ? 0 : int.Parse(value);
            }
        }
    }
}