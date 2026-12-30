// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class OuterResource : PnBase
{
    public OuterResource()
    {
        OuterInnerResources = new HashSet<OuterInnerResource>();
    }

    [StringLength(250)] public string Name { get; set; }

    public int? ExternalId { get; set; }

    public virtual ICollection<OuterInnerResource> OuterInnerResources { get; set; }
}