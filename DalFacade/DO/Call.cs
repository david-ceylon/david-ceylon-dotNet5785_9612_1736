namespace DO;

/// <summary>
/// Contains details for a call opened by an administrator, and handled by a volunteer
/// </summary>
/// <param name="id"> Represents a number that uniquely identifies the call </param>
/// <param name="callType"> The specific system type </param>
/// <param name="Description"> Detailed details of the call</param>
/// <param name="address"> Full and real address in correct format, of the reading location. </param>
/// <param name="latitude"> a number indicating how far a point on the Earth is south or north of the equator. </param>
/// <param name="longitude"> A number indicating how far a point on Earth is east or west of the equator </param>
/// <param name="startTime"> Time (date and time) when the call was opened by the manager. </param>
/// <param name="maxTime"> Time (date and time) by which the reading should be closed. </param>
public record Call
(
    int id,
    CallType callType,
    string address,
    double latitude,
    double longitude,
    DateTime startTime,
    string? Description = null,
    DateTime? maxTime = null
)
{
    public Call() : this(0, 0, "", 0, 0, DateTime.Now) { } // empty ctor for stage 3 
    
}


