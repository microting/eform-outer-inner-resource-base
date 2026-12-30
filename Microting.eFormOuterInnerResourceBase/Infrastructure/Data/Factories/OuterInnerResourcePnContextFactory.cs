// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Factories;

public class OuterInnerResourcePnContextFactory : IDesignTimeDbContextFactory<OuterInnerResourcePnDbContext>
{
    public OuterInnerResourcePnDbContext CreateDbContext(string[] args)
    {
        var defaultCs =
            "Server = localhost; port = 3306; Database = outer-inner-resource-pn; user = root; password = secretpassword; Convert Zero Datetime = true;";
        var optionsBuilder = new DbContextOptionsBuilder<OuterInnerResourcePnDbContext>();
        optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)),
            builder => { builder.EnableRetryOnFailure(); });

        return new OuterInnerResourcePnDbContext(optionsBuilder.Options);
        // dotnet ef migrations add InitialCreate --project Microting.eFormOuterInnerResourceBase --startup-project DBMigrator
    }
}