// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.eFormOuterInnerResourceBase.Infrastructure.Data.Entities;

public class ResourceTimeRegistrationVersion : BaseEntity
{
    public int InnerResourceId { get; set; }

    public virtual InnerResource InnerResource { get; set; }

    public int OuterResourceId { get; set; }

    public virtual OuterResource OuterResource { get; set; }

    public DateTime DoneAt { get; set; }

    public int SDKCaseId { get; set; }

    public int SDKFieldValueId { get; set; }

    public int TimeInSeconds { get; set; }

    public int TimeInMinutes { get; set; }

    public int TimeInHours { get; set; }

    public int SDKSiteId { get; set; }

    public int ResourceTimeRegistrationId { get; set; }

    public virtual ResourceTimeRegistration ResourceTimeRegistration { get; set; }
}