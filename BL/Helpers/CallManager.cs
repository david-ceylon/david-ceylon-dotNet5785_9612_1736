/// <summary>
/// contains the logic of the call
/// </summary>
/// 

using System.Net.Mail;
using System.Net;
using BO;

namespace Helpers;

internal static class CallManager
{

    internal static ObserverManager Observers = new(); //stage 5

    private static DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4

    /// <summary>
    /// Calculates the status of a call based on its assignments.
    /// </summary>
    /// <param name="call">The call to calculate the status for.</param>
    /// <param name="callAssignInList">List of call assignments.</param>
    /// <returns>The status of the call.</returns>
    public static BO.Status CalculateCallStatus(DO.Call call)
    {

        IEnumerable<DO.Assignment> allAssignments;
        IEnumerable<DO.Volunteer> volunteers;
        DateTime dalClock; //stage 7
        TimeSpan dalRiskRang;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            allAssignments = s_dal.Assignment.ReadAll();
            dalClock = s_dal.Config.Clock;
            dalRiskRang = s_dal.Config.RiskRange;
            volunteers = s_dal.Volunteer.ReadAll();
        }
        // Lire les affectations de l'appel depuis la couche de données
        var assignments = allAssignments.Where(assignment => assignment.callId == call.id).ToList();


        // Créer une liste d'objets BO.CallAssignInList à partir des affectations
        var callAssignInList = assignments.Select(a => new BO.CallAssignInList
        {
            VolunteerId = a.volunteerId,
            VolunteerName = volunteers.FirstOrDefault(x=>x.id==a.volunteerId)?.fullName,
            FinishTime = a.finishTreatment,
            AssignTime = a.startTreatment,
            FinishType = (BO.FinishType?)a.finishType
        }).ToList();

        // Vérifier si l'appel est en cours de traitement
        bool haveAssignment = callAssignInList.Any(c=>c.FinishType != BO.FinishType.managerCancellation&&c.FinishType!=BO.FinishType.selfCancellation);
        bool hasTreated = callAssignInList.Any(c => c.FinishType == BO.FinishType.Treated);
        bool hasExpired = callAssignInList.Any(c => c.FinishType == BO.FinishType.expired);
        bool isNull = callAssignInList.Any(c => c.FinishType == null);

        if (haveAssignment)
        {
            if (hasTreated)
            {
                return BO.Status.Closed;
            }
            if (hasExpired || call.maxTime <dalClock)
            {
                return BO.Status.Expired;
            }
            else 
            {
                if (call.maxTime < dalClock)
                    return BO.Status.Expired;
                if ((call.maxTime - dalRiskRang) < dalClock)
                    return BO.Status.InTreatmentAndInRisk;
                return BO.Status.InTreatment;
            }
        }
        else
        {
            if (call.maxTime < dalClock)
                return BO.Status.Expired;
            if ((call.maxTime - dalRiskRang) < dalClock)
                return BO.Status.OpenAndInRisk;
            return BO.Status.Open;
        }
        return BO.Status.Open;
    }



    /// <summary>
    /// Validates if the given ID is valid.
    /// </summary>
    /// <param name="id">The ID to validate.</param>
    /// <returns>True if the ID is valid, otherwise false.</returns>
    public static bool isValidId(int id)
    {

        return (id >= 0);

    }

    /// <summary>
    /// Validates if the given call type is valid.
    /// </summary>
    /// <param name="callType">The call type to validate.</param>
    /// <returns>True if the call type is valid, otherwise false.</returns>
    public static bool isValidCallType(BO.CallType callType)
    {
        return (callType == BO.CallType.None ||
                callType == BO.CallType.Need_For_Medication ||
                callType == BO.CallType.Medical_Transportation ||
                callType == BO.CallType.Urgent_Medical_Assistance ||
                callType == BO.CallType.Accompaniment_To_Medical_Appointments ||
                callType == BO.CallType.Psychological_Support ||
                callType == BO.CallType.Essential_Shopping_Assistance ||
                callType == BO.CallType.Help_With_Medical_Paperwork ||
                callType == BO.CallType.Training_And_Prevention);
    }

    /// <summary>
    /// Validates if the given status is valid.
    /// </summary>
    /// <param name="status">The status to validate.</param>
    /// <returns>True if the status is valid, otherwise false.</returns>
    public static bool isValidStatus(BO.Status status)
    {

        return (status == BO.Status.Open || status == BO.Status.InTreatment || status == BO.Status.Closed || status == BO.Status.Expired || status == BO.Status.OpenAndInRisk || status == BO.Status.InTreatmentAndInRisk);

    }

    /// <summary>
    /// Validates the given BO call.
    /// </summary>
    /// <param name="call">The BO call to validate.</param>
    /// <exception cref="BO.BlInvalidIdCallException">Thrown when the call ID is invalid.</exception>
    /// <exception cref="BO.BlInvalidCallTypeException">Thrown when the call type is invalid.</exception>
    /// <exception cref="BO.BlInvalidStatusException">Thrown when the call status is invalid.</exception>
    public static void isValidBoCall(BO.Call call)
    {

        if (Helpers.CallManager.isValidId(call.Id) == false)

            throw new BO.BlInvalidIdCallException($"Id : {call.Id} is not valid");



        if (Helpers.CallManager.isValidCallType(call.CallType) == false)

            throw new BO.BlInvalidCallTypeException($"CallType {call.CallType} is not valid");



        if (Helpers.CallManager.isValidStatus(call.Status) == false)

            throw new BO.BlInvalidStatusException($"CallType {call.Status} is not valid");



        //if (Helpers.VolunteerManager.isValidAddress(call.Address) == false)

        //    throw new BO.BlInvalidAddressException($"address {call.Address} is not valid");



        //if (!((call.Latitude, call.Longitude) == Helpers.VolunteerManager.GetCoordinates(call.Address)))

        //    throw new BO.BlInvalidCoordinatesException($"Coordinates ({call.Latitude},{call.Longitude}) is not valid");

    }


    /// <summary>
    /// Checks the logical consistency of the given BO call.
    /// </summary>
    /// <param name="call">The BO call to check.</param>
    /// <exception cref="BlILogicCallException">Thrown when the call logic is invalid.</exception>
    public static void isLogicBoCall(BO.Call call)
    {

        if (call.MaxTime <= call.StartTime)

            throw new BO.BlILogicCallException("the start time must be biger than the maximum time.");



        if (Helpers.VolunteerManager.isValidAddress(call.Address) == false)

            throw new BO.BlILogicCallException($"address {call.Address} is not valid.");



        //if (!((call.Latitude, call.Longitude) == Helpers.VolunteerManager.GetCoordinates(call.Address)))

        //    throw new BO.BlILogicCallException($"Coordinates ({call.Latitude},{call.Longitude}) are not valid");

    }


    /// <summary>
    /// Validates if the call with the given ID can be deleted.
    /// </summary>
    /// <param name="callId">The ID of the call to validate for deletion.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when the call does not exist.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the call cannot be deleted.</exception>
    public static void isValidDel(int callId)
    {
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> allAssignments;
        IEnumerable<DO.Volunteer> volunteers;
        DateTime dalClock; //stage 7
        TimeSpan dalRiskRang;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = s_dal.Call.ReadAll();
            allAssignments = s_dal.Assignment.ReadAll();
            dalClock = s_dal.Config.Clock;
            dalRiskRang = s_dal.Config.RiskRange;
            volunteers = s_dal.Volunteer.ReadAll();
        }


        if (calls.FirstOrDefault(x=>x.id==callId) == null)

            throw new BO.BlDoesNotExistException($"Call with ID={callId} not found");



        DO.Call callData = calls.FirstOrDefault(x => x.id == callId);

        // Lire les affectations de l'appel depuis la couche de données
        var assignments = allAssignments.Where(assignment => assignment.callId == callId).ToList();


        var callAssignInList = assignments.Select(a => new BO.CallAssignInList

        {

            VolunteerId = a.volunteerId,

            VolunteerName = volunteers.FirstOrDefault(x=>x.id==a.volunteerId)?.fullName,

            FinishTime = a.finishTreatment,

            AssignTime = a.startTreatment,

            FinishType = a.finishType.HasValue ? (BO.FinishType)a.finishType.Value : null

            //FinishType = (BO.FinishType)a.finishType

        }).ToList();



        BO.Status status = CallManager.CalculateCallStatus(callData);



        if (status != BO.Status.Open || (callAssignInList != null && callAssignInList.Count > 0))

        {

            throw new InvalidOperationException("Cannot delete call. moi The call is either not open or has been assigned to a volunteer.");

        }

    }


    internal static async Task CallCancelledMail(DO.Assignment asm)
    {
        var systemMail = new MailAddress("david.ceylon1998@gmail.com", "Big Boss");
        const string systemMailPassword = "XXXX XXXX XXXX XXXX";
        const string subject = "Your assignment has been cancelled.\n";

        
        DO.Volunteer volunteer;
        DO.Call call;

        // Configure the SMTP client.
        using var smtpClient = new SmtpClient
        {
            Host = "smtp.gmail.com",
            Port = 587,
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(systemMail.Address, systemMailPassword)

        };

        // Read volunteer and call data with proper locking.
        lock (AdminManager.BlMutex)
        {
            volunteer = s_dal.Volunteer.Read(v => v.id == asm.volunteerId)
                        ?? throw new BlDoesNotExistException($"Volunteer with id = {asm.volunteerId} does not exist");
            call = s_dal.Call.Read(c => c.id == asm.callId)
                    ?? throw new BlDoesNotExistException($"Call with id = {asm.callId} does not exist");
        }

        var volunteerMail = new MailAddress(volunteer.email, volunteer.fullName);

        // Construct the email body.
        string body = $"Dear {volunteer.fullName},\n\nYour assignment for the call {call.id} has been cancelled by the manager.\n";

        using var message = new MailMessage(systemMail, volunteerMail)
        {
            Subject = subject,
            Body = body,
            IsBodyHtml = false // Set to true if you want to send HTML content
        };

        try
        {
            await smtpClient.SendMailAsync(message);
        }
        catch (SmtpException smtpEx)
        {
            throw;
        }
        catch (InvalidOperationException invOpEx)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    internal static async Task NotifyNewCallAvailable(DO.Call newCall)
    {
        var systemMail = new MailAddress("david.ceylon1998@gmail.com", "Big Boss");
        const string systemMailPassword = "XXXX XXXX XXXX XXXX";
        const string subject = "New Call Available Notification";

        List<DO.Volunteer> volunteers;

        // Configure the SMTP client.
        using var smtpClient = new SmtpClient
        {
            Host = "smtp.gmail.com",
            Port = 587,
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(systemMail.Address, systemMailPassword)
        };

        // Read volunteer data with proper locking.
        lock (AdminManager.BlMutex)
        {
            volunteers = s_dal.Volunteer.ReadAll(x => x.maximumDistanceToReceiveCall == 0 || Helpers.Tools.CalculateDistanceByType(newCall, x, x.typeOfDistance) < x.maximumDistanceToReceiveCall).ToList();
        }
        foreach (var volunteer in volunteers)
        {
            var volunteerMail = new MailAddress(volunteer.email, volunteer.fullName);

            // Construct the email body.
            string body = $"Dear {volunteer.fullName},\n\nA new call is available for you.\nDetails:\n - Address: {newCall.address}\n - Start Time: {newCall.startTime}\n - Description: {newCall.Description}\n";

            using var message = new MailMessage(systemMail, volunteerMail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = false // Set to true if you want to send HTML content
            };

            try
            {
                await smtpClient.SendMailAsync(message);
            }
            catch (SmtpException smtpEx)
            {
                throw;
            }
            catch (InvalidOperationException invOpEx)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

}
