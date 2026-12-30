// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ItemsGroupPlanning.Pn.Abstractions
{
    using System.Threading.Tasks;
    using Rebus.Bus;

    public interface IRebusService
    {
        Task Start(string connectionString);
        IBus GetBus();

    }
}