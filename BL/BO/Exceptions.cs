


using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

///<summary>
///contains exeptions for the Bl layer
/// </summary>
/// BlAlreadyExistsException: Thrown when an entity already exists in the system.
/// BlDoesNotExistException: Thrown when an entity does not exist in the system.
/// BlDeletionImpossibleExeption: Thrown when deletion of an entity is impossible.
/// BlNotAllowedException: Thrown when an action is not allowed.
/// InputErrorExeption: Thrown when there is an error in the input data.
/// BlInvalidNameException: Thrown when a provided name is invalid.
/// BlInvalidPhoneNumberException: Thrown when a provided phone number is invalid.
/// BlInvalidEmailException: Thrown when a provided email address is invalid.
/// BlInvalidPasswordException: Thrown when a provided password is invalid.
/// BlInvalidAddressException: Thrown when a provided address is invalid.
/// BlInvalidRoleException: Thrown when a provided role is invalid.
/// BlInvalidTypeOfDistanceException: Thrown when a provided type of distance is invalid.
/// BlInvalidSumCallDoneException: Thrown when a provided sum of calls done is invalid.
/// BlInvalidSumCallAnnulatedException: Thrown when a provided sum of calls annulled is invalid.
/// BlInvalidSumCallFailedException: Thrown when a provided sum of calls failed is invalid.
/// BlInvalidDataException: Thrown when provided data is invalid.
/// LogicErrorException: Thrown when a logical error occurs.
/// BlILogicCallException: General exception for logic errors.
/// BlInvalidIdCallException: Thrown when a provided ID is invalid.
/// BlInvalidCallTypeException: Thrown when a provided call type is invalid.
/// BlInvalidStatusException: Thrown when a provided status is invalid.
/// BlAuthorizationException: Thrown when authorization is denied.
namespace BO;

//quand on fait catch sur une exception, on peut faire catch sur une exception plus generale ???

[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string? message) : base(message) { }
    public BlAlreadyExistsException(string message, Exception innerException)
            : base(message, innerException) { }
}


[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, Exception innerException)
            : base(message, innerException) { }
}
[Serializable]
public class BlDeletionImpossibleExeption: Exception 
{
    public BlDeletionImpossibleExeption(string? message) : base(message) { }
    public BlDeletionImpossibleExeption(string message, Exception innerException)
            : base(message, innerException) { }
}



[Serializable]
public class BlNotAllowedException : Exception
{
    public BlNotAllowedException(string? message) : base(message) { }
}

[Serializable]
public class InputErrorExeption : Exception
{
    public InputErrorExeption(string? message) : base(message) { }
    public InputErrorExeption(string message, Exception innerException)
            : base(message, innerException) { }
}

//[Serializable]
//public class BlInvalidNameException : Exception
//{
//    public BlInvalidNameException(string? message) : base(message) { }
//}
//[Serializable]
//public class BlInvalidPhoneNumberException : Exception
//{
//    public BlInvalidPhoneNumberException(string? message) : base(message) { }
//}
//[Serializable]
//public class BlInvalidEmailException : Exception
//{
//    public BlInvalidEmailException(string? message) : base(message) { }
//}
//[Serializable]
//public class BlInvalidPasswordException : Exception
//{
//    public BlInvalidPasswordException(string? message) : base(message) { }
//}
//[Serializable]
//public class BlInvalidAddressException : Exception
//{
//    public BlInvalidAddressException(string? message) : base(message) { }
//}
//[Serializable]
//public class BlInvalidRoleException : Exception
//{
//    public BlInvalidRoleException(string? message) : base(message) { }
//}
//[Serializable]
//public class BlInvalidTypeOfDistanceException : Exception
//{
//    public BlInvalidTypeOfDistanceException(string? message) : base(message) { }
//}
[Serializable]
public class BlInvalidSumCallDoneException : Exception
{
    public BlInvalidSumCallDoneException(string? message) : base(message) { }
}
[Serializable]
public class BlInvalidSumCallAnnulatedException : Exception
{
    public BlInvalidSumCallAnnulatedException(string? message) : base(message) { }
}
[Serializable]
public class BlInvalidSumCallFailedException : Exception
{
    public BlInvalidSumCallFailedException(string? message) : base(message) { }
}
[Serializable]
public class BlInvalidDataException : Exception
{
    public BlInvalidDataException(string? message) : base(message) { }
    public BlInvalidDataException(string message, List<string> errors) : base($"{message}: {string.Join(", ", errors)}")
    {
    }
    public BlInvalidDataException(string message, Exception innerException)
            : base(message, innerException) { }
}


// Aviel
[Serializable]
public class LogicErrorException : Exception
{
    public LogicErrorException(string? message) : base(message) { }
    public LogicErrorException(string message, Exception innerException)
            : base(message, innerException) { }
}
public class BlILogicCallException : Exception // general exception for logic errors
{
    public BlILogicCallException(string? message) : base(message) { }
}

public class BlInvalidIdCallException : Exception
{
    public BlInvalidIdCallException(string? message) : base(message) { }
}
public class BlInvalidCallTypeException : Exception
{
    public BlInvalidCallTypeException(string? message) : base(message) { }
}
public class BlInvalidStatusException : Exception
{
    public BlInvalidStatusException(string? message) : base(message) { }
}
public class BlAuthorizationException : Exception
{
    public BlAuthorizationException(string? message) : base(message) { }
}
public class BLTemporaryNotAvailableException : Exception

{
    public BLTemporaryNotAvailableException(string? message) : base(message) { }
}

//[Serializable]
//public class DalNoFilterException : Exception
//{
//    public DalNoFilterException(string? message) : base(message) { }
//}

//[Serializable]
//public class DalXMLFileLoadCreateException : Exception
//{
//    public DalXMLFileLoadCreateException(string? message) : base(message) { }
//}
