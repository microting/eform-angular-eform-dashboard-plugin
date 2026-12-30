﻿// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

 using System.Collections.Generic;

 namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards.RawData
{
    /// <summary>
    /// Table (Location)
    /// </summary>
    public class DashboardViewChartRawDataItemModel
    {
        public string RawValueName { get; set; } // Location / Year name


        public List<DashboardViewChartRawDataValuesModel> RawDataValues { get; set; }
            = new List<DashboardViewChartRawDataValuesModel>();
    }
}