// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsGroupPlanning.Pn.Infrastructure.Helpers
{
    using Models;
    using Newtonsoft.Json.Linq;

    public static class ItemsHelper
    {
        public static ItemsListPnItemModel ComposeValues(ItemsListPnItemModel item, JToken headers, JToken itemObj)
        {
            if (int.TryParse(headers[0]["headerValue"].ToString(), out var locationId))
            {
                item.ItemNumber = itemObj[locationId].ToString(); // Number
            }
            if (int.TryParse(headers[1]["headerValue"].ToString(), out locationId))
            {
                item.Name = itemObj[locationId].ToString(); //Name
            }
            if (int.TryParse(headers[2]["headerValue"].ToString(), out locationId))
            {
                item.LocationCode = itemObj[locationId].ToString(); //Location Code
            }
            if (int.TryParse(headers[3]["headerValue"].ToString(), out locationId))
            {
                item.Type = itemObj[locationId].ToString(); //Type
            }
            return item;
        }
    }
}