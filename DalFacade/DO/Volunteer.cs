namespace DO;

/// <summary>
/// Contains details for manager and volunteer
/// </summary>
/// <param name="id"> Personal unique id </param>
/// <param name="fullName"> first name and last name </param>
/// <param name="phoneNumber"> Phone number with 10 digits and begin with "0"</param>
/// <param name="email"> email address </param>
/// <param name="passWord"> access code </param>
/// <param name="address"> Full current address </param>
/// <param name="latitude"> A number indicating how far a point on Earth is south or north of the equator </param>
/// <param name="longitude"> A number indicating how far a point on Earth is east or west of the equator </param>
/// <param name="role"> what is the role of the volunteer </param>
/// <param name="active"> Is the volunteer active or inactive? </param>
/// <param name="maximumDistanceToReceiveCall"> Each volunteer will define through the display the maximum distance for receiving a call. will be able to choose a reading from among all the readings that are within this distance range.</param>
/// <param name="typeOfDistance">Aerial distance, walking distance, driving distance </param>
public record Volunteer
(
    int id,
    string fullName,
    string phoneNumber,
    string email,
    Role role,
    bool active,
    string? passWord = null,
    string? address = null,
    double? latitude = null,
    double? longitude = null,
    double? maximumDistanceToReceiveCall = null,
    TypeOfDistance typeOfDistance = 0 // Aerial
)
{
    public Volunteer() : this(0, "", "", "", 0, true) { } // empty ctor for stage 3 
}

