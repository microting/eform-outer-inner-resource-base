// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class InnerResourceVersion : BaseEntity
{
    [StringLength(250)] public string Name { get; set; }

    [ForeignKey("InnerResource")] public int InnerResourceId { get; set; }

    public virtual InnerResource InnerResource { get; set; }

    public int? ExternalId { get; set; }
}