// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.Extensions.Localization;
using Microting.eFormApi.BasePn.Localization.Abstractions;

namespace eFormDashboard.Pn.Services.Common.eFormDashboardLocalizationService
{
    public class EFormDashboardLocalizationService : IeFormDashboardLocalizationService
    {
        private readonly IStringLocalizer _localizer;
        
        // ReSharper disable once SuggestBaseTypeForParameter
        public EFormDashboardLocalizationService(IEformLocalizerFactory factory)
        {
            _localizer = factory.Create(typeof(EformDashboardPlugin));
        }
        
        public string GetString(string key)
        {
            var str = _localizer[key];
            return str.Value;
        }

        public string GetString(string format, params object[] args)
        {
            var message = _localizer[format];

            return message?.Value == null ? null : string.Format(message.Value, args);
        }
    }
}