// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class OuterInnerResourceSite : PnBase
{
    public int MicrotingSdkeFormId { get; set; }

    public int Status { get; set; }

    [ForeignKey("OuterInnerResource")] public int OuterInnerResourceId { get; set; }

    public virtual OuterInnerResource OuterInnerResource { get; set; }

    public int MicrotingSdkSiteId { get; set; }

    public int? MicrotingSdkCaseId { get; set; }
}