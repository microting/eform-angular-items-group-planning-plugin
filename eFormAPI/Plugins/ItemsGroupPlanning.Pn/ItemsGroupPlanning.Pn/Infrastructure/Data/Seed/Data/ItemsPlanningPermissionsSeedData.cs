// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsGroupPlanning.Pn.Infrastructure.Data.Seed.Data
{
    using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
    using Microting.ItemsGroupPlanningBase.Infrastructure.Const;

    public static class ItemsGroupPlanningPermissionsSeedData
    {
        public static PluginPermission[] Data => new[]
        {
            new PluginPermission()
            {
                PermissionName = "Access ItemsPlanning Plugin",
                ClaimName = ItemsGroupPlanningClaims.AccessItemsGroupPlanningPlugin
            },
            new PluginPermission()
            {
                PermissionName = "Create Notification Rules",
                ClaimName = ItemsGroupPlanningClaims.CreateItemsLists
            },
        };
    }
}