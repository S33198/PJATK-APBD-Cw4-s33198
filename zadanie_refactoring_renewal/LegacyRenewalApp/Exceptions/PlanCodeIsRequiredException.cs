using System;

namespace LegacyRenewalApp.Exceptions;

public class PlanCodeIsRequiredException : Exception
{
    public PlanCodeIsRequiredException() : base("Plan code is required") { }
}