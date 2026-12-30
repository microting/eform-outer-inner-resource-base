// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations.Schema;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class OuterInnerResourceSiteVersion : BaseEntity
{
    public int MicrotingSdkeFormId { get; set; }

    public int Status { get; set; }

    public int OuterInnerResourceId { get; set; }

    [ForeignKey("OuterInnerResourceSite")] public int OuterInnerResourceSiteId { get; set; }

    public int MicrotingSdkSiteId { get; set; }

    public int? MicrotingSdkCaseId { get; set; }
}