﻿// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

 using System.Collections.Generic;
 using eFormDashboard.Pn.Infrastructure.Models.Dashboards.RawData;

 namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards
{
    public class DashboardViewChartDataModel
    {
        public List<DashboardViewChartDataSingleModel> Single { get; set; }
            = new List<DashboardViewChartDataSingleModel>();

        public List<DashboardViewChartDataMultiModel> Multi { get; set; }
            = new List<DashboardViewChartDataMultiModel>();

        public List<DashboardViewChartDataMultiStackedModel> MultiStacked { get; set; }
            = new List<DashboardViewChartDataMultiStackedModel>();

        public List<DashboardViewChartRawDataModel> RawData { get; set; }
            = new List<DashboardViewChartRawDataModel>();
    }
}