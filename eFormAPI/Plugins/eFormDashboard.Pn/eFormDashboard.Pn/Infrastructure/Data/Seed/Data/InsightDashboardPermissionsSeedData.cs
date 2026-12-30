// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using eFormDashboard.Pn.Infrastructure.Constants;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;

namespace eFormDashboard.Pn.Infrastructure.Data.Seed.Data
{
    public static class eFormDashboardPermissionsSeedData
    {
        public static PluginPermission[] Data => new []
        {
            new PluginPermission()
            {
                PermissionName = "Access eForm Dashboard Plugin",
                ClaimName = eFormDashboardClaims.AccesseFormDashboardPlugin,
            },
        };
    }
}