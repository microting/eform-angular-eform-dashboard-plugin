// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Reflection;
using eFormDashboard.Pn.Infrastructure.Constants;
using eFormDashboard.Pn.Infrastructure.Data.Seed;
using eFormDashboard.Pn.Infrastructure.Data.Seed.Data;
using eFormDashboard.Pn.Services.Common.eFormDashboardLocalizationService;
using eFormDashboard.Pn.Services.DashboardService;
using eFormDashboard.Pn.Services.DictionaryService;
using eFormDashboard.Pn.Services.WordService;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microting.eFormApi.BasePn;
using Microting.eFormApi.BasePn.Infrastructure.Database.Extensions;
using Microting.eFormApi.BasePn.Infrastructure.Helpers;
using Microting.eFormApi.BasePn.Infrastructure.Models.Application;
using Microting.eFormApi.BasePn.Infrastructure.Settings;
using Microting.eFormDashboardBase.Infrastructure.Data;
using Microting.eFormDashboardBase.Infrastructure.Data.Factories;

namespace eFormDashboard.Pn
{
    public class EformDashboardPlugin : IEformPlugin
    {
        public string Name => "Microting eForm Dashboard Plugin";
        public string PluginId => "eform-angular-eform-dashboard-plugin";
        public string PluginPath => PluginAssembly().Location;
        public string PluginBaseUrl => "eform-dashboard-pn";

        public Assembly PluginAssembly()
        {
            return typeof(EformDashboardPlugin).GetTypeInfo().Assembly;
        }

        public void Configure(IApplicationBuilder appBuilder)
        {
            // Do nothing
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IeFormDashboardLocalizationService, EFormDashboardLocalizationService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IDictionaryService, DictionaryService>();
            services.AddTransient<IWordService, WordService>();
        }

        public void ConfigureOptionsServices(IServiceCollection services, IConfiguration configuration)
        {
            // services.ConfigurePluginDbOptions<eFormDashboardBaseSettings>(
            //     configuration.GetSection("eFormDashboardBaseSettings"));
        }

        public void ConfigureDbContext(IServiceCollection services, string connectionString)
        {
            services.AddDbContext<eFormDashboardPnDbContext>(o => o.UseMySql(connectionString, new MariaDbServerVersion(
                new Version(10, 4, 0)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
                builder.MigrationsAssembly(PluginAssembly().FullName);
            }));

            var contextFactory = new eFormDashboardPnDbContextFactory();
            var context = contextFactory.CreateDbContext(new[] {connectionString});

            context.Database.Migrate();

            // Seed database
            SeedDatabase(connectionString);
        }

        public MenuModel HeaderMenu(IServiceProvider serviceProvider)
        {
            var localizationService = serviceProvider
                .GetService<IeFormDashboardLocalizationService>();

            var result = new MenuModel();
            result.LeftMenu.Add(new MenuItemModel()
            {
                Name = localizationService.GetString("eFormDashboard"),
                E2EId = "",
                Link = "",
                Guards = new List<string>() { eFormDashboardClaims.AccesseFormDashboardPlugin },
                MenuItems = new List<MenuItemModel>()
                {
                    new MenuItemModel()
                    {
                        Name = localizationService.GetString("Dashboards"),
                        E2EId = "eform-dashboard-pn-dashboards",
                        Link = "/plugins/eform-dashboard-pn/dashboards",
                        Position = 1
                    },
                }
            });
            return result;
        }

        public void SeedDatabase(string connectionString)
        {
            var contextFactory = new eFormDashboardPnDbContextFactory();
            using (var context = contextFactory.CreateDbContext(new []{connectionString}))
            {
                eFormDashboardPluginSeed.SeedData(context);
            }
        }

        public void AddPluginConfig(IConfigurationBuilder builder, string connectionString)
        {
            var seedData = new eFormDashboardConfigurationSeedData();
            var contextFactory = new eFormDashboardPnDbContextFactory();
            builder.AddPluginConfiguration(
                connectionString,
                seedData,
                contextFactory);
        }

        public PluginPermissionsManager GetPermissionsManager(string connectionString)
        {
            var contextFactory = new eFormDashboardPnDbContextFactory();
            var context = contextFactory.CreateDbContext(new[] { connectionString });

            return new PluginPermissionsManager(context);
        }
    }
}