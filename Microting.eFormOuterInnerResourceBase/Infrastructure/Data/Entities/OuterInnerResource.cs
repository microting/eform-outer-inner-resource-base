// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class OuterInnerResource : PnBase
{
    public OuterInnerResource()
    {
        OuterInnerResourceSites = new HashSet<OuterInnerResourceSite>();
    }

    [ForeignKey("InnerResource")] public int InnerResourceId { get; set; }

    public virtual InnerResource InnerResource { get; set; }

    [ForeignKey("OuterResource")] public int OuterResourceId { get; set; }

    public virtual OuterResource OuterResource { get; set; }

    public virtual ICollection<OuterInnerResourceSite> OuterInnerResourceSites { get; set; }
}