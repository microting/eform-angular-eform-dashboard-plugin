/*
The MIT License (MIT)

Copyright (c) 2007 - 2019 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Claims;
using ClosedXML.Excel;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards.Export;
using Microsoft.AspNetCore.Http;
using Microting.eFormApi.BasePn.Infrastructure.Helpers;

namespace eFormDashboard.Pn.Services.InterviewsExcelService
{
    public class InterviewsExcelService : IInterviewsExcelService
    {
        private static readonly string[] Headers =
            { "Id", "Date", "Question", "Filter Question", "Filter Answer", "Tag", "Comments" };

        private readonly IHttpContextAccessor _httpAccessor;

        public InterviewsExcelService(IHttpContextAccessor httpAccessor)
        {
            _httpAccessor = httpAccessor;
        }

        public bool WriteInterviewsExportToExcelFile(List<InterviewsExportModel> excelModel, string destFile)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.AddWorksheet("Interviews");

                for (var col = 0; col < Headers.Length; col++)
                {
                    worksheet.Cell(1, col + 1).SetValue(Headers[col]);
                }

                var row = 2;
                foreach (var interview in excelModel)
                {
                    worksheet.Cell(row, 1).SetValue(interview.Id);
                    worksheet.Cell(row, 2).SetValue(
                        interview.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    worksheet.Cell(row, 3).SetValue(interview.Question);
                    worksheet.Cell(row, 4).SetValue(interview.FilterQuestion);
                    worksheet.Cell(row, 5).SetValue(interview.FilterAnswer);
                    worksheet.Cell(row, 6).SetValue(interview.Tag);
                    worksheet.Cell(row, 7).SetValue(interview.Comments);
                    row++;
                }

                workbook.SaveAs(destFile);
            }

            return true;
        }

        #region Working with file system

        private int UserId
        {
            get
            {
                string value = _httpAccessor?.HttpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                return value == null ? 0 : int.Parse(value);
            }
        }

        private static string GetExcelStoragePath()
        {
            string path = Path.Combine(PathHelper.GetStoragePath(), "excel-storage");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            return path;
        }

        /// <summary>
        /// Path for a new export file
        /// </summary>
        /// <exception cref="ArgumentNullException">userId</exception>
        public string CreateFilePath()
        {
            var userId = UserId;
            if (userId <= 0)
            {
                throw new ArgumentNullException(nameof(userId));
            }

            return Path.Combine(GetExcelStoragePath(), $"interviews-{userId}-{DateTime.UtcNow.Ticks}.xlsx");
        }

        #endregion
    }
}
