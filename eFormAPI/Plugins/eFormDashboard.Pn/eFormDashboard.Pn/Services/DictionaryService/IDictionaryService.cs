// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.Threading.Tasks;
using eFormDashboard.Pn.Infrastructure.Models;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards;
using Microting.eFormApi.BasePn.Infrastructure.Models.API;
using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

namespace eFormDashboard.Pn.Services.DictionaryService
{
    public interface IDictionaryService
    {
        Task<OperationDataResult<List<CommonDictionaryModel>>> GetSurveys();
        Task<OperationDataResult<List<CommonDictionaryModel>>> GetTags();
        Task<OperationDataResult<List<QuestionDictionaryModel>>> GetQuestions(int eFormId);
        Task<OperationDataResult<List<CommonDictionaryModel>>> GetFilterAnswers(
            DashboardItemAnswerRequestModel requestModel);
        Task<OperationDataResult<List<CommonDictionaryModel>>> GetLocationsByeFormId(int eFormId);
    }
}