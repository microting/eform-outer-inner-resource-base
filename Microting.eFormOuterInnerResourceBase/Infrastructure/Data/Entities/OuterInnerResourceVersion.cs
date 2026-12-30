// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class OuterInnerResourceVersion : BaseEntity
{
    public int InnerResourceId { get; set; }

    public virtual InnerResource InnerResource { get; set; }

    public int OuterResourceId { get; set; }

    public virtual OuterResource OuterResource { get; set; }

    [ForeignKey("OuterInnerResource")] public int OuterInnerResourceId { get; set; }

    public virtual OuterInnerResource OuterInnerResource { get; set; }
}