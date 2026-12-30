// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards
{
    public class DashboardModel
    {
        public int Id { get; set; }
        public string DashboardName { get; set; }
        public int eFormId { get; set; }
        public string SurveyName { get; set; }
        public string LocationName { get; set; }
        public int? LocationId { get; set; }
        public string TagName { get; set; }
        public int? TagId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}