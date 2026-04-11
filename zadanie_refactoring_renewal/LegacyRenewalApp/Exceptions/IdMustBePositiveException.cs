using System;

namespace LegacyRenewalApp.Exceptions;

public class IdMustBePositiveException : Exception
{
    public IdMustBePositiveException() : base("Id Must be positive"){ }
}