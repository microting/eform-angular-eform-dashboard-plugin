﻿// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

 using System.Collections.Generic;

 namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards
{
    public class DashboardViewChartDataMultiModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AnswersCount { get; set; }
        public bool IsTag { get; set; }

        public List<DashboardViewChartDataSingleModel> Series { get; set; }
            = new List<DashboardViewChartDataSingleModel>();
    }
}