

namespace BlImplementation;
using BlApi;
using Helpers;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Cryptography;

internal class VolunteerImplementation : IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

   
    #region Stage 5
    public void AddObserver(Action listObserver) =>
    Helpers.VolunteerManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
    Helpers.VolunteerManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
    Helpers.VolunteerManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
    Helpers.VolunteerManager.Observers.RemoveObserver(id, observer); //stage 5

    #endregion Stage 5




    // Create a new volunteer
    public void CreateVolunteer(BO.Volunteer boVolunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        try
        {
            Helpers.VolunteerManager.isValidBoVolunteer(boVolunteer);
        }
        catch (BO.BlInvalidDataException ex)
        {
            throw new BO.InputErrorExeption(ex.Message);
        }
        (boVolunteer.latitude,boVolunteer.longitude)=Helpers.VolunteerManager.GetCoordinates(boVolunteer.address);//pas optimal 
        DO.Volunteer doVolunteer = new(boVolunteer.Id, boVolunteer.Name, boVolunteer.phoneNumber, boVolunteer.email, (DO.Role)boVolunteer.role, boVolunteer.active,
                boVolunteer.passWord, boVolunteer.address, boVolunteer.latitude, boVolunteer.longitude, boVolunteer.maximumDistanceToReceiveCall,
                (DO.TypeOfDistance)boVolunteer.typeOfDistance);

        try
        {

            // Charger toutes les appels depuis le DAL
            lock (AdminManager.BlMutex)//stage 7
                _dal.Volunteer.Create(doVolunteer);
           // Helpers.VolunteerManager.sendWelcomEmail(doVolunteer.email);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Volunteer with ID={boVolunteer.Id} already exists", ex);
        }
        Helpers.VolunteerManager.Observers.NotifyListUpdated(); //stage 5
    }

    // Delete a volunteer by ID
    public void DeleteVolunteer(int volunteerId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        try
        {
            // Charger toutes les appels depuis le DAL
            lock (AdminManager.BlMutex)//stage 7
                _dal.Volunteer.Delete(volunteerId);
        }
        catch (DO.DalDeletionImpossibleExeption ex)
        {
            throw new BO.BlDeletionImpossibleExeption($"Volunteer with ID={volunteerId} not found", ex);
        }
        Helpers.VolunteerManager.Observers.NotifyListUpdated(); //stage 5
    }

    // Read the role of a volunteer by name and password
    public BO.Role ReadRole(string volunteerName, string password)
    {
        IEnumerable<DO.Volunteer> volunteers;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
            volunteers = _dal.Volunteer.ReadAll();

        DO.Volunteer? doVolunteer =volunteers.FirstOrDefault(volunteer =>
        volunteer.fullName == volunteerName && volunteer.passWord == password);

        if (doVolunteer == null)
            throw new BO.BlDoesNotExistException($"Volunteer with name={volunteerName} and password={password} not found");
        return (BO.Role)doVolunteer.role;
    }

    // Read a volunteer and their current call by volunteer ID
    public BO.Volunteer ReadVolunteerAndHisCall(int volunteerId)
    {
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> assignments;
        IEnumerable<DO.Volunteer> volunteers;
        DateTime dalClock; //stage 7
        TimeSpan dalRiskRang;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = _dal.Call.ReadAll();
            assignments = _dal.Assignment.ReadAll();
            dalClock = _dal.Config.Clock;
            dalRiskRang = _dal.Config.RiskRange;
            volunteers = _dal.Volunteer.ReadAll();
        }

        DO.Volunteer? doVolunteer =volunteers.FirstOrDefault(x=>x.id==volunteerId);
        if (doVolunteer == null)
            throw new BO.BlDoesNotExistException($"Volunteer with ID={volunteerId} not found");

        // Search if the volunteer has a call in progress
        DO.Assignment? curentAssignemt =
            assignments.FirstOrDefault(assignement => assignement.volunteerId == volunteerId && assignement.finishType == null);
        BO.CallInProgress? callInProgress = new BO.CallInProgress();
        

        // If the volunteer has a call in progress, create a BO.CallInProgress object
        if (curentAssignemt != null)
        {
            DO.Call? call = calls.FirstOrDefault(x=>x.id==curentAssignemt.callId);
            if (call == null)
                throw new BO.BlDoesNotExistException($"call with ID={curentAssignemt.callId} not found");

            callInProgress.Id = curentAssignemt.id;
            callInProgress.CallId = curentAssignemt.callId;
            callInProgress.CallType = (BO.CallType)call.callType;
            callInProgress.Description = call.Description;
            callInProgress.Address = call.address;
            callInProgress.StartTime = call.startTime;
            callInProgress.MaxTime = call.maxTime;
            callInProgress.StartTreatment = curentAssignemt.startTreatment;
            callInProgress.DistanceCallVolunteer = Helpers.Tools.CalculateDistanceByType(call, doVolunteer, doVolunteer.typeOfDistance);
            callInProgress.Statut = (call.maxTime == null ? BO.StatusInProgress.InProgress :
                    (dalClock > call.maxTime - dalRiskRang) ? BO.StatusInProgress.InRisk : BO.StatusInProgress.InProgress);
        }

        BO.Volunteer boVolunteer = new BO.Volunteer();
        boVolunteer.Id = doVolunteer.id;
        boVolunteer.Name = doVolunteer.fullName;
        boVolunteer.phoneNumber = doVolunteer.phoneNumber;
        boVolunteer.email = doVolunteer.email;
        boVolunteer.passWord = doVolunteer.passWord;
        boVolunteer.address = doVolunteer.address;
        boVolunteer.longitude = doVolunteer.longitude;
        boVolunteer.latitude = doVolunteer.latitude;
        boVolunteer.role = (BO.Role)doVolunteer.role;
        boVolunteer.active = doVolunteer.active;
        boVolunteer.maximumDistanceToReceiveCall = doVolunteer.maximumDistanceToReceiveCall;
        boVolunteer.typeOfDistance = (BO.TypeOfDistance)doVolunteer.typeOfDistance;
        boVolunteer.sumCallDone = assignments.Where(assignement => assignement.finishType == DO.FinishType.Treated && volunteerId == assignement.volunteerId).Count();
        boVolunteer.sumCallAnnulated = assignments.Where(assignement => assignement.finishType == DO.FinishType.selfCancellation && volunteerId == assignement.volunteerId).Count();
        boVolunteer.sumCallFailed = assignments.Where(assignement => assignement.finishType == DO.FinishType.expired && volunteerId == assignement.volunteerId).Count();
        boVolunteer.callInProgress = callInProgress;

        return boVolunteer;
    }

    // Read a list of volunteers, optionally filtered by active status and sorted by specified data
    public IEnumerable<BO.VolunteerInList>? ReadVolunteers(bool? active, BO.VolunteerInListData? dataToSort)
    {
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> assignments;
        IEnumerable<DO.Volunteer> volunteers;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = _dal.Call.ReadAll();
            assignments = _dal.Assignment.ReadAll();
            volunteers = _dal.Volunteer.ReadAll();
        }


        var boVolunteerList = volunteers.Where(volunteer => active == null || volunteer.active == active)
     .OrderBy<DO.Volunteer, object?>(volunteer =>
            dataToSort switch
            {
                BO.VolunteerInListData.Id => volunteer.id,
                BO.VolunteerInListData.Name => volunteer.fullName,
                BO.VolunteerInListData.sumCallDone => assignments.Where(assignement => assignement.finishType == DO.FinishType.Treated && assignement.volunteerId == volunteer.id).Count(),
                BO.VolunteerInListData.sumCallAnnulated => assignments.Where(assignement => assignement.finishType == DO.FinishType.selfCancellation && assignement.volunteerId == volunteer.id).Count(),
                BO.VolunteerInListData.sumCallFailed => assignments.Where(assignement => assignement.finishType == DO.FinishType.expired && assignement.volunteerId == volunteer.id).Count(),
                // Not sure about this one
                BO.VolunteerInListData.CallTypeInProgress => assignments.Where(assignement => assignement.volunteerId == volunteer.id && assignement.finishType == null)
                                       .Select(assignement => (BO.CallType)calls.FirstOrDefault(x=>x.id==assignement.callId).callType).FirstOrDefault(),
                _ => volunteer.id
            }
        )
     .Select(doVolunteer => new BO.VolunteerInList()
     {
         Id = doVolunteer.id,
         Name = doVolunteer.fullName,
         active = doVolunteer.active,
         sumCallDone = assignments.Where(assignement => assignement.finishType == DO.FinishType.Treated && assignement.volunteerId == doVolunteer.id).Count(),
         sumCallAnnulated = assignments.Where(assignement => assignement.finishType == DO.FinishType.selfCancellation && assignement.volunteerId == doVolunteer.id).Count(),
         sumCallFailed = assignments.Where(assignement => assignement.finishType == DO.FinishType.expired && assignement.volunteerId == doVolunteer.id).Count(),
         idCallInProgress = assignments.Where(assignement => assignement.volunteerId == doVolunteer.id && assignement.finishType == null)
                                                        .Select(assignment => assignment.callId).FirstOrDefault(),
         CallTypeInProgress = assignments.Where(assignement => assignement.volunteerId == doVolunteer.id && assignement.finishType == null)
                                                        .Select(assignment => (BO.CallType)calls.FirstOrDefault(x => x.id == assignment.callId).callType).FirstOrDefault(),
     });

        return boVolunteerList;
    }

    // Update a volunteer's information
    public void UpdateVolunteer(BO.Volunteer volunteer, int volunteerId)
    {
        IEnumerable<DO.Volunteer> volunteers;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
            volunteers = _dal.Volunteer.ReadAll();


        AdminManager.ThrowOnSimulatorIsRunning();
        // Check if the volunteer is allowed to make the change
        if (volunteerId != volunteer.Id && volunteers.FirstOrDefault(x=>x.id==volunteerId).role != DO.Role.manager)
            throw new BO.BlNotAllowedException($"you are not allowed to change");
        try
        {
            Helpers.VolunteerManager.isValidBoVolunteer(volunteer);
        }
        catch (BO.BlInvalidDataException ex)
        {
            throw new BO.InputErrorExeption(ex.Message);
        }

        DO.Volunteer doOldVolunteer = volunteers.FirstOrDefault(x => x.id == volunteerId);

        if (doOldVolunteer.id != volunteer.Id ||
            (((BO.Role)doOldVolunteer.role != volunteer.role) && (volunteer.role != BO.Role.manager)))
            throw new BO.BlNotAllowedException($"you are not allowed to change");

        (volunteer.latitude, volunteer.longitude) = Helpers.VolunteerManager.GetCoordinates(volunteer.address);

        DO.Volunteer doVolunteer = new DO.Volunteer(volunteer.Id, volunteer.Name, volunteer.phoneNumber, volunteer.email, (DO.Role)volunteer.role, volunteer.active,
                volunteer.passWord, volunteer.address, volunteer.latitude, volunteer.longitude, volunteer.maximumDistanceToReceiveCall,
                (DO.TypeOfDistance)volunteer.typeOfDistance);

        try
        {
            lock (AdminManager.BlMutex)//stage 7
                _dal.Volunteer.Update(doVolunteer);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Volunteer with ID={volunteerId} not found", ex);
        }
        Helpers.VolunteerManager.Observers.NotifyListUpdated(); //stage 5
        Helpers.VolunteerManager.Observers.NotifyItemUpdated(volunteerId); //stage 5
    }

    public int GetVolunteerIdByName(string volunteerName)
    {
        IEnumerable<DO.Volunteer> volunteers;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            volunteers = _dal.Volunteer.ReadAll();
        }
        var volunteer =  volunteers.FirstOrDefault(v => v.fullName == volunteerName);
        if (volunteer == null)
            throw new BO.BlDoesNotExistException($"Volunteer with name={volunteerName} not found");
        return volunteer.id;
    }
}
