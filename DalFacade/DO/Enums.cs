namespace DO;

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



    //none,
    //Preparing,
    //transporting,
    //falafel,
    //couscous
}

public enum FinishType
{
    Treated,
    selfCancellation,
    managerCancellation,
    expired
}




