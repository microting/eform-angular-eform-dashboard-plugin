// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Linq;
using eFormDashboard.Pn.Infrastructure.Data.Seed.Data;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
using Microting.eFormDashboardBase.Infrastructure.Data;

namespace eFormDashboard.Pn.Infrastructure.Data.Seed
{
    public class eFormDashboardPluginSeed
    {
        public static void SeedData(eFormDashboardPnDbContext dbContext)
        {
            var configurationSeedData = new eFormDashboardConfigurationSeedData();
            foreach (var configurationItem in configurationSeedData.Data)
            {
                if (!dbContext.PluginConfigurationValues.Any(x => x.Name == configurationItem.Name))
                {
                    var newConfigValue = new PluginConfigurationValue()
                    {
                        Name = configurationItem.Name,
                        Value = configurationItem.Value,
                        CreatedAt = DateTime.UtcNow,
                        Version = 1,
                        WorkflowState = Microting.eForm.Infrastructure.Constants.Constants.WorkflowStates.Created,
                        CreatedByUserId = 1
                    };
                    dbContext.PluginConfigurationValues.Add(newConfigValue);
                    dbContext.SaveChanges();
                }
            }

            // Seed plugin permissions
            var newPermissions = eFormDashboardPermissionsSeedData.Data
                .Where(p => dbContext.PluginPermissions.All(x => x.ClaimName != p.ClaimName))
                .Select(p => new PluginPermission
                    {
                        PermissionName = p.PermissionName,
                        ClaimName = p.ClaimName,
                        CreatedAt = DateTime.UtcNow,
                        Version = 1,
                        WorkflowState = Microting.eForm.Infrastructure.Constants.Constants.WorkflowStates.Created,
                        CreatedByUserId = 1
                    }
                );
            dbContext.PluginPermissions.AddRange(newPermissions);

            dbContext.SaveChanges();
        }
    }
}