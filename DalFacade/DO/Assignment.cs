namespace DO;

/// <summary>
/// Records the assignment of a call to the volunteer who chose to handle it
/// </summary>
/// <param name="id"> Represents a number that uniquely identifies the allocation entity </param>
/// <param name="callId"> Represents a number that identifies the call that the volunteer chose to handle </param>
/// <param name="volunteerId"> represents the ID of the volunteer who chose to take care of the reading </param>
/// <param name="startTreatment"> Time (date and time) when the current call was processed. </param>
/// <param name="finishTreatment"> Time (date and time) when the current volunteer finished handling the current call. </param>
/// <param name="finishType"> The manner in which the treatment of the current reading was completed by the current volunteer. </param>
public record Assignment
(
    int id,
    int callId,
    int volunteerId,
    DateTime startTreatment,
    DateTime? finishTreatment = null,
    FinishType? finishType = null
)
{
    public Assignment() : this(0, 0, 0, DateTime.Now) { } // empty ctor for stage 3 
}
