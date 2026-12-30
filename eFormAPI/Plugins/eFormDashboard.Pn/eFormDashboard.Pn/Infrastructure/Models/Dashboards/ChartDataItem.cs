﻿// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

 using System;

 namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards
{
    public class ChartDataItem
    {
        public int AnswerId { get; set; }
        public string Name { get; set; }
        public DateTime Finished { get; set; }
        public string LocationTagName { get; set; }
        public int LocationTagId { get; set; }
        public bool IsTag { get; set; }
        public int Weight { get; set; }
        public int OptionIndex { get; set; }
    }
}