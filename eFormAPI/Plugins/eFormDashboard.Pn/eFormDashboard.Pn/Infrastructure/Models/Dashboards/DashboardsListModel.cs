// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards
{
    public class DashboardsListModel
    {
        public int Total { get; set; }
        public List<DashboardModel> DashboardList { get; set; }
            = new List<DashboardModel>();
    }
}