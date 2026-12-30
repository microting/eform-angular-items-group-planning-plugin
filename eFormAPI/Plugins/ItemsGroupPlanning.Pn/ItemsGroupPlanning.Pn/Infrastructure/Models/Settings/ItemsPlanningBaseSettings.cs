// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsGroupPlanning.Pn.Infrastructure.Models.Settings
{
    public class ItemsPlanningBaseSettings
    {
        public string LogLevel { get; set; }
        
        public string LogLimit { get; set; }
        
        public string SdkConnectionString { get; set; }
        
        public string MaxParallelism { get; set; }
        
        public int NumberOfWorkers { get; set; }
        
        public string SiteIds { get; set; }
        
        public string Token { get; set; }
        
    }

    public class ItemsPlanningBaseBaseToken
    {
        public string Token { get; set; }
    }
}