// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Claims;
using eFormDashboard.Pn.Infrastructure.Constants;
using eFormDashboard.Pn.Infrastructure.Enum.Excel;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards.Export;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microting.eFormApi.BasePn.Infrastructure.Helpers;
using OfficeOpenXml;

namespace eFormDashboard.Pn.Services.InterviewsExcelService
{
    public class InterviewsExcelService : IInterviewsExcelService
    {
        private readonly IHttpContextAccessor _httpAccessor;
        private readonly ILogger<InterviewsExcelService> _logger;

        public InterviewsExcelService(
            ILogger<InterviewsExcelService> logger,
            IHttpContextAccessor httpAccessor)
        {
            _logger = logger;
            _httpAccessor = httpAccessor;
        }

        public bool WriteInterviewsExportToExcelFile(List<InterviewsExportModel> excelModel, string destFile)
        {
            var file = new FileInfo(destFile);
            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets[ExcelConsts.Interviews.TemplateSheetNumber];
                var colCount = worksheet.Dimension.Columns;
                var rowIndex = ExcelConsts.Interviews.StartRow;
                excelModel.ForEach(excelRow =>
                {
                    for (var col = ExcelConsts.Interviews.StartCol; col <= colCount; col++)
                    {
                        var columnIndex = (InterviewsExport)col;
                        if (columnIndex > 0)
                        {
                            var columnName = columnIndex.ToString();
                            if (columnName != null)
                            {
                                var value = excelRow?.GetType().GetProperty(columnName)?.GetValue(excelRow, null);
                                if (value != null)
                                {
                                    if (value is DateTime dateTime)
                                    {
                                        worksheet.Cells[rowIndex, col].Value =
                                            dateTime.ToString(CultureInfo.InvariantCulture);
                                    }
                                    else if (value is decimal decimalValue)
                                    {
                                        worksheet.Cells[rowIndex, col].Style.Numberformat.Format = "0.00";
                                        worksheet.Cells[rowIndex, col].Value = decimalValue;
                                    }
                                    else
                                    {
                                        worksheet.Cells[rowIndex, col].Value = value;
                                    }
                                }
                            }
                        }
                    }

                    rowIndex++;
                });
                package.Save();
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
        /// Will return filename for excel file
        /// </summary>
        /// <returns></returns>
        private static string BuildFileNameForExcelFile(int userId, string templateId)
        {
            return $"{templateId}-{userId}-{DateTime.UtcNow.Ticks}.xlsx";
        }

        /// <summary>
        /// Get path and filename for particular user
        /// </summary>
        /// <returns></returns>
        private static string GetFilePathForUser(int userId, string templateId)
        {
            string filesDir = GetExcelStoragePath();
            string destFile = Path.Combine(filesDir, BuildFileNameForExcelFile(userId, templateId));
            return destFile;
        }

        /// <summary>
        /// Copy template file to new excel file
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">userId</exception>
        public string CopyTemplateForNewAccount(string templateId)
        {
            string destFile = null;
            try
            {
                var userId = UserId;
                if (userId <= 0)
                {
                    throw new ArgumentNullException(nameof(userId));
                }

                var assembly = typeof(EformDashboardPlugin).GetTypeInfo().Assembly;
                var resourceStream = assembly.GetManifestResourceStream(
                    $"eFormDashboard.Pn.Resources.Templates.{templateId}.xlsx");

                destFile = GetFilePathForUser(userId, templateId);
                if (File.Exists(destFile))
                {
                    File.Delete(destFile);
                }
                using (var fileStream = File.Create(destFile))
                {
                    resourceStream?.Seek(0, SeekOrigin.Begin);
                    resourceStream?.CopyTo(fileStream);
                }
                return destFile;
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                if (File.Exists(destFile))
                {
                    File.Delete(destFile);
                }
                return null;
            }
        }

        #endregion
    }
}
