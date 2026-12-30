// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsGroupPlanning.Pn.Abstractions
{
    using Infrastructure.Models;
    using Infrastructure.Models.Report;

    public interface IExcelService
    {
        bool WriteRecordsExportModelsToExcelFile(
            ReportModel reportModel,
            GenerateReportModel generateReportModel,
            string destFile);
        
        bool WriteTableToExcel(string name, string description, ItemListPnCaseResultListModel reportModel, ItemListCasesPnRequestModel requestModel, string destFile);
        
        string CopyTemplateForNewAccount(string templateName);

    }
}