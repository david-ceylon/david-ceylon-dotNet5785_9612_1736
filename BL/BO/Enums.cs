/// <summary>
/// contains enums for the Bl layer
/// </summary>
/// <param name="Role"> role of the user </param>
/// 
/// <summary>
/// contains enums for the Bl layer
/// </summary>
/// <param name="Role"> role of the user </param>
/// <param name="TypeOfDistance"> type of distance calculation </param>
/// <param name="CallType"> type of call </param>
/// <param name="FinishType"> type of finish </param>
/// <param name="StatusInProgress"> status in progress </param>
/// <param name="Status"> status of the call </param>
/// <param name="VolunteerInListData"> fields of volunteer in list </param>
/// <param name="CallInListData"> fields of call in list </param>
/// <param name="ClosedCallInListData"> fields of closed call in list </param>
/// <param name="OpenCallInListData"> fields of open call in list </param>
/// <param name="TimeUnit"> unit of time </param>

namespace BO;
public enum Role
{
    volunteer,
    manager
}

public enum TypeOfDistance
{
    Aerial,
    walking,
    driving
}
[Serializable]
public enum CallType
{
    None,
    Need_For_Medication, // Request for urgent delivery of medications to the home.
    Medical_Transportation, // Need for transport to or from a hospital or clinic.
    Urgent_Medical_Assistance, // Request for immediate medical support before official responders arrive.
    Accompaniment_To_Medical_Appointments, // Request for a volunteer to accompany an elderly or disabled person.
    Psychological_Support, // Need for conversation or active listening in situations of stress or anxiety.
    Essential_Shopping_Assistance, // Need for delivery of groceries or essential items for quarantined or homebound individuals.
    Help_With_Medical_Paperwork, // Assistance in filling out forms or understanding medical documents.
    Training_And_Prevention // Requests for volunteers to organize workshops on first aid or disease prevention.
}

public enum FinishType
{
    Treated,
    selfCancellation,
    managerCancellation,
    expired
}


public enum StatusInProgress
{
    InProgress,
    InRisk
}


public enum Status
{
    Open,
    InTreatment,
    Closed,
    Expired,
    OpenAndInRisk,
    InTreatmentAndInRisk
}
public enum VolunteerInListData
{
    Id,
    Name,
    sumCallDone,
    sumCallAnnulated,
    sumCallFailed,
    CallTypeInProgress
}

public enum CallInListData
{
    None,
    //Id,
    CallId,
    CallType,
    //StartTime,
    RemainingTime,
    LastVolunteer,
    CallDuration,
    Status,
    SumAssignment
}
public enum ClosedCallInListData
{
    Id,
    CallType,   
    Address,
    StartTime,
    StartTreatment,
    FinishTreatment,
    FinishType
}

public enum  OpenCallInListData
{
    Id,
    CallType,
    Address,
    StartTime,
    StartTreatment,
    FinishTreatment,
    FinishType
}

public enum TimeUnit
{
    Minute,
    Hour,
    Day,
    Month,
    Year
}