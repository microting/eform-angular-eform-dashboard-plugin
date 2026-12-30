// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;

namespace eFormDashboard.Pn.Infrastructure.Data.Seed.Data
{
    public class eFormDashboardConfigurationSeedData : IPluginConfigurationSeedData
    {
        public PluginConfigurationValue[] Data => new[]
        {
            new PluginConfigurationValue()
            {
                Name = "eFormDashboardBaseSettings:MaxNumberOfWorkers",
                Value = "4"
            },
            new PluginConfigurationValue()
            {
                Name = "eFormDashboardBaseSettings:MaxParallelism",
                Value = "25000"
            },
            new PluginConfigurationValue()
            {
                Name = "eFormDashboardBaseSettings:SdkConnectionString",
                Value = "..."
            }
        };
    }
}