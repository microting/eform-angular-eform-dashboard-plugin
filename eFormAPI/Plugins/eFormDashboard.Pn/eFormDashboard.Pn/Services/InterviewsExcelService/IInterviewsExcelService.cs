// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards.Export;

namespace eFormDashboard.Pn.Services.InterviewsExcelService
{
    public interface IInterviewsExcelService
    {
        bool WriteInterviewsExportToExcelFile(List<InterviewsExportModel> excelModel, string destFile);
        string CopyTemplateForNewAccount(string templateId);
    }
}