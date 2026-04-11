using System;

namespace LegacyRenewalApp.Exceptions;

public class SeatCountMustBePositive : Exception
{
    public SeatCountMustBePositive() : base("Seat count must be positive") { }
}