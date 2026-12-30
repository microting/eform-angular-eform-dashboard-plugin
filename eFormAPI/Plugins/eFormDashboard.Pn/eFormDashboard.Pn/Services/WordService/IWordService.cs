// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;

namespace eFormDashboard.Pn.Services.WordService
{
    public interface IWordService
    {
        Task<OperationDataResult<Stream>> GenerateWordDashboard(int dashboardId, List<IFormFile> files);
    }
}