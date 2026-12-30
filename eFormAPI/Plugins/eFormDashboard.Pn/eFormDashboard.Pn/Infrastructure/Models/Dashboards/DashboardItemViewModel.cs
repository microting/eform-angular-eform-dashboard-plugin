﻿// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

 using System.Collections.Generic;
 using Microting.eFormDashboardBase.Infrastructure.Enums;

 namespace eFormDashboard.Pn.Infrastructure.Models.Dashboards
{
    public class DashboardItemViewModel
    {
        public int Id { get; set; }
        public string FirstQuestionName { get; set; }
        public string FirstQuestionType { get; set; }
        public string FilterQuestionName { get; set; }
        public string FilterAnswerName { get; set; }
        public int FieldId { get; set; }
        public int? FilterFieldOptionId { get; set; }
        public int? FilterFieldId { get; set; }
        public DashboardPeriodUnits Period { get; set; }
        public DashboardChartTypes ChartType { get; set; }
        public bool CompareEnabled { get; set; }
        public bool CalculateAverage { get; set; }
        public int Position { get; set; }

        public DashboardViewChartDataModel ChartData { get; set; }
            = new DashboardViewChartDataModel();
        public List<DashboardItemCompareModel> CompareLocationsTags { get; set; }
            = new List<DashboardItemCompareModel>();
        public List<DashboardItemIgnoredAnswerModel> IgnoredFieldValues { get; set; }
            = new List<DashboardItemIgnoredAnswerModel>();

        public List<DashboardItemTextQuestionDataModel> TextQuestionData { get; set; }
            = new List<DashboardItemTextQuestionDataModel>();
    }
}