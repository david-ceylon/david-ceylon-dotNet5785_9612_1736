namespace BlImplementation;
using BlApi;
using BO;
using DO;
using Helpers;

internal class CallImplementation : ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;


    #region Stage 5
    public void AddObserver(Action listObserver) =>
    Helpers.CallManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
    Helpers.CallManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
    Helpers.CallManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
    Helpers.CallManager.Observers.RemoveObserver(id, observer); //stage 5

    #endregion Stage 5
    public void AssignCallFromBl(int volunteerID, int callId)//assign call direc (for simulator) 
    {
        DO.Call call;
        DO.Volunteer volunteer;
        DateTime dalClock;
        lock (AdminManager.BlMutex)
        { //stage 7
            dalClock = _dal.Config.Clock;
            volunteer = _dal.Volunteer.Read(volunteerID);
        }
        if (volunteer == null)
        {
            throw new BlDoesNotExistException($"Volunteer {volunteerID} not found");
        }

        if (volunteer.active == false)
            throw new LogicErrorException($"the volunteer {volunteer.fullName} is not active");

        try
        {
            lock (AdminManager.BlMutex) //stage 7
                call = _dal.Call.Read(callId);
        }
        catch (Exception ex)
        {
            throw new BO.BlDoesNotExistException("Call not found", ex);
        }

        // Check that the call has not expired
        if (call.maxTime.HasValue && call.maxTime.Value < dalClock)
        {
            throw new BO.LogicErrorException("Call has expired");
        }


        IEnumerable<DO.Assignment> assignments;
        // Check that the call is not already assigned to an open assignment
        lock (AdminManager.BlMutex) //stage 7
            assignments = _dal.Assignment.ReadAll().Where
            (a => a.callId == callId && (a.finishType == null || a.finishType == DO.FinishType.Treated || a.finishType == DO.FinishType.expired));

        if (assignments.Any())
        {
            throw new BO.LogicErrorException("Call is already assigned to an open assignment");
        }

        // Create a new assignment
        var newAssignment = new DO.Assignment
        {
            volunteerId = volunteerID,
            callId = callId,
            startTreatment = dalClock,
            finishTreatment = null,
            finishType = null
        };

        // Attempt to create the new assignment in the data layer
        lock (AdminManager.BlMutex) //stage 7
            _dal.Assignment.Create(newAssignment);

        Helpers.CallManager.Observers.NotifyListUpdated();
        Helpers.CallManager.Observers.NotifyItemUpdated(callId);

        Helpers.VolunteerManager.Observers.NotifyItemUpdated(volunteerID);
        Helpers.VolunteerManager.Observers.NotifyListUpdated();

        Helpers.AssignmentManager.Observers.NotifyListUpdated();
        Helpers.AssignmentManager.Observers.NotifyItemUpdated(newAssignment.id);
    }
    public void AssignCall(int volunteerID, int callId)//assign call from pl
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        // Retrieve the call from the data layer
        AssignCallFromBl(volunteerID, callId);
       
    }

    public void CancelCallFromBl(int volunteerID, int assignmentId)//cancel call direc (for simulator)
    {
        // Retrieve the assignment from the data layer
        DO.Assignment assignment;

        DateTime dalClock;
        lock (AdminManager.BlMutex) //stage 7
            dalClock = _dal.Config.Clock;


        try
        {
            lock (AdminManager.BlMutex) //stage 7
                assignment = _dal.Assignment.Read(assignmentId);
        }
        catch (Exception ex)
        {
            throw new BO.BlDoesNotExistException("Assignment not found", ex);
        }

        // Check authorization: requester must be the assigned volunteer or a manager
        DO.Volunteer? requester;
        lock (AdminManager.BlMutex) //stage 7
            requester = _dal.Volunteer.Read(volunteerID);
        if (requester.role != DO.Role.manager && assignment.volunteerId != volunteerID)
        {
            throw new BO.BlNotAllowedException("Unauthorized to cancel this assignment");
        }

        // Check that the assignment is still open
        if (assignment.finishTreatment != null && assignment.finishType != DO.FinishType.Treated && assignment.finishType != DO.FinishType.Treated)
        {
            throw new BO.LogicErrorException("Assignment already completed or cancelled");
        }

        // Mise à jour de l'affectation
        var doAssignment = new DO.Assignment
        {
            id = assignmentId,
            callId = assignment.callId,
            volunteerId = assignment.volunteerId,
            startTreatment = assignment.startTreatment,
            finishTreatment = dalClock, // Mise à jour de l'heure de fin selon l'horloge système
            finishType = (assignment.volunteerId == volunteerID) ? DO.FinishType.selfCancellation : DO.FinishType.managerCancellation, // Type de fin de traitement "Treated"
        };

        // Attempt to update the assignment in the data layer
        try
        {
            lock (AdminManager.BlMutex)
            { //stage 7
                _dal.Assignment.Update(doAssignment);
                if (doAssignment.finishType == DO.FinishType.managerCancellation)
                    Helpers.CallManager.CallCancelledMail(doAssignment);
            }
        }
        catch (Exception ex)
        {
            throw new BO.BlDoesNotExistException($"Assignment with ID={assignmentId} not found", ex);
        }


        Helpers.CallManager.Observers.NotifyListUpdated();
        Helpers.CallManager.Observers.NotifyItemUpdated(doAssignment.callId);

        Helpers.VolunteerManager.Observers.NotifyItemUpdated(assignment.volunteerId);
        Helpers.VolunteerManager.Observers.NotifyListUpdated();

        //Helpers.AssignmentManager.Observers.NotifyListUpdated();
        //Helpers.AssignmentManager.Observers.NotifyItemUpdated(assignmentId);
    }
    public void CancelCall(int volunteerID, int assignmentId)//cancel call from pl
    {
        AdminManager.ThrowOnSimulatorIsRunning();

        CancelCallFromBl(volunteerID, assignmentId);
        
    }


    public void CompleteCallFromBl(int volunteerID,int assignmentId)//complete call direct (for simulator)
    {
        DO.Assignment assignment;

        DateTime dalClock;
        lock (AdminManager.BlMutex) //stage 7
            dalClock = _dal.Config.Clock;
        try
        {
            lock (AdminManager.BlMutex) //stage 7
                assignment = _dal.Assignment.Read(assignmentId);
        }
        catch (Exception ex)
        {
            throw new BO.BlDoesNotExistException("Assignment not found", ex);
        }

        // Vérification que le demandeur est bien le volontaire assigné
        if (assignment.volunteerId != volunteerID)
        {
            throw new BO.BlAuthorizationException("Unauthorized to complete this assignment");
        }

        // Vérification que l'affectation est encore ouverte
        if (assignment.finishTreatment != null && assignment.finishType != null)
        {
            throw new BO.LogicErrorException("Assignment already completed or cancelled");
        }

        // Mise à jour de l'affectation
        var doAssignment = new DO.Assignment
        {
            id = assignmentId,
            callId = assignment.callId,
            volunteerId = volunteerID,
            startTreatment = assignment.startTreatment,
            finishTreatment = dalClock, // Mise à jour de l'heure de fin selon l'horloge système
            finishType = DO.FinishType.Treated, // Type de fin de traitement "Treated"
        };


        // Tentative de mise à jour de l'affectation dans la couche de données
        try
        {
            lock (AdminManager.BlMutex) //stage 7
                _dal.Assignment.Update(doAssignment);
        }
        catch (Exception ex)
        {
            throw new BO.BlDoesNotExistException($"Assignment with ID={assignmentId} not found", ex);
        }


        Helpers.CallManager.Observers.NotifyListUpdated();
        Helpers.CallManager.Observers.NotifyItemUpdated(doAssignment.callId);

        Helpers.VolunteerManager.Observers.NotifyItemUpdated(volunteerID);
        Helpers.VolunteerManager.Observers.NotifyListUpdated();

        //Helpers.AssignmentManager.Observers.NotifyListUpdated();
        //Helpers.AssignmentManager.Observers.NotifyItemUpdated(assignmentId);
    }
    public void CompleteCall(int volunteerID, int assignmentId)//complete call from pl
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        // Récupération de l'affectation depuis la couche de données

        CompleteCallFromBl(volunteerID, assignmentId);
        
    }

    public void CreateCall(BO.Call call)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        // Vérification de la validité de l'objet BO.Call
        try
        {
            Helpers.CallManager.isValidBoCall(call);
        }
        catch (Exception ex)
        {
            throw new BO.InputErrorExeption("Data not valid", ex);
        }

        // Vérification de la validité logique de l'objet BO.Call 
        try
        {
            Helpers.CallManager.isLogicBoCall(call);
        }
        catch (Exception ex)
        {
            throw new BO.LogicErrorException("Data not valid", ex);
        }

        (double? x, double? y) = Helpers.VolunteerManager.GetCoordinates(call.Address);//pas optimal 
        // Création de l'objet DO.Call à partir de l'objet BO.Call
        var doCall = new DO.Call
        {
            callType = (DO.CallType)call.CallType,
            address = call.Address,
            latitude = x ?? 0.0, // pas normale que dans BO il est nullable et pas dans DO
            longitude = y ?? 0.0, // pas normale que dans BO il est nullable et pas dans DO
            startTime = call.StartTime,
            Description = call.Description,
            maxTime = call.MaxTime,
        };

        try
        {
            lock (AdminManager.BlMutex)
            { //stage 7
                _dal.Call.Create(doCall);
                Helpers.CallManager.NotifyNewCallAvailable(doCall);
            }
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Call with ID={doCall.id} already exists", ex);
        }

        Helpers.CallManager.Observers.NotifyListUpdated();
    }

    public void DeleteCall(int callId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        // check if we can delete the call
        CallManager.isValidDel(callId);

        try
        {
            lock (AdminManager.BlMutex) //stage 7
                _dal.Call.Delete(callId);
        }
        catch (DO.DalDeletionImpossibleExeption ex)
        {
            throw new BO.BlDeletionImpossibleExeption($"Call with ID={callId} not found", ex);
        }
        Helpers.CallManager.Observers.NotifyListUpdated();


        Helpers.CallManager.Observers.NotifyListUpdated();
        Helpers.CallManager.Observers.NotifyItemUpdated(callId);
    }

    public IEnumerable<BO.CallInList>? listOfCall(BO.CallInListData? dataToWhere, object? data, BO.CallInListData? dataToSortBy)
    {
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> assignments;
        IEnumerable<DO.Volunteer> volunteers;
        DateTime dalClock; //stage 7
            
        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = _dal.Call.ReadAll();
            assignments = _dal.Assignment.ReadAll();
            dalClock = _dal.Config.Clock;
            volunteers = _dal.Volunteer.ReadAll();
            }
        //var assignments = _dal.Assignment.ReadAll().OrderBy(assignemt => assignemt.id);

        var callInLists = from call in calls
                          let assignment = assignments.LastOrDefault(a => a.callId == call.id)
                          let assigmentId = assignment?.id ?? 0
                          let volunteerId = assignment?.volunteerId ?? 0
                          let BOCall = ReadCall(call.id)

                          select new BO.CallInList
                          {
                              Id = assigmentId,
                              CallId = call.id,
                              CallType = (BO.CallType)call.callType,
                              StartTime = call.startTime,
                              RemainingTime = (BOCall.Status == BO.Status.Closed || BOCall.Status == BO.Status.Expired) ? null : call.maxTime - dalClock,
                              LastVolunteer = volunteers.FirstOrDefault(x=>x.id==volunteerId)?.fullName ?? null, //________________________________________________________________
                              CallDuration = (BOCall.Status == BO.Status.Closed) ? (assignment.finishTreatment - call.startTime) : null,
                              Status = BOCall.Status,
                              SumAssignment = assignments.Count(assignment => assignment.callId == call.id)
                          }; 

        if (dataToWhere.HasValue && data != null && dataToWhere != BO.CallInListData.None)
        {
            callInLists = dataToWhere switch
            {
                //BO.CallInListData.Id => callInLists.Where(x => x.Id == Convert.ToInt32(data)),
                BO.CallInListData.CallId => callInLists.Where(x => x.CallId == Convert.ToInt32(data)),
                BO.CallInListData.CallType => callInLists.Where(x => x.CallType == (BO.CallType)Enum.Parse(typeof(BO.CallType), data.ToString()!)),
                //BO.CallInListData.StartTime => callInLists.Where(x => x.StartTime == Convert.ToDateTime(data)),
                BO.CallInListData.RemainingTime => callInLists.Where(x => x.RemainingTime == TimeSpan.Parse(data.ToString()!)),
                BO.CallInListData.LastVolunteer => callInLists.Where(x => x.LastVolunteer == data.ToString()),
                BO.CallInListData.CallDuration => callInLists.Where(x => x.CallDuration == TimeSpan.Parse(data.ToString()!)),
                BO.CallInListData.Status => callInLists.Where(x => x.Status == (BO.Status)Enum.Parse(typeof(BO.Status), data.ToString()!)),
                BO.CallInListData.SumAssignment => callInLists.Where(x => x.SumAssignment == Convert.ToInt32(data)),
                _ => callInLists
            };
        }

        if (dataToSortBy.HasValue && dataToSortBy != BO.CallInListData.None)
        {
            callInLists = dataToSortBy switch
            {
                //BO.CallInListData.Id => callInLists.OrderBy(x => x.Id),
                BO.CallInListData.CallId => callInLists.OrderBy(x => x.CallId),
                BO.CallInListData.CallType => callInLists.OrderBy(x => x.CallType),
                //BO.CallInListData.StartTime => callInLists.OrderBy(x => x.StartTime),
                BO.CallInListData.RemainingTime => callInLists.OrderBy(x => x.RemainingTime),
                BO.CallInListData.LastVolunteer => callInLists.OrderBy(x => x.LastVolunteer),
                BO.CallInListData.CallDuration => callInLists.OrderBy(x => x.CallDuration),
                BO.CallInListData.Status => callInLists.OrderBy(x => x.Status),
                BO.CallInListData.SumAssignment => callInLists.OrderBy(x => x.SumAssignment),
                _ => callInLists
            };
        }
        else
        {
            callInLists = callInLists.OrderBy(x => x.CallId);
        }
        return callInLists;
    }

    public int[] numberOfCallByStatus()
    {
        IEnumerable<DO.Call> calls;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
            calls = _dal.Call.ReadAll();

        // Calculer le statut de chaque appel et les grouper par statut
        var groupedByStatus = calls
            .GroupBy(call => CallManager.CalculateCallStatus(call))
            .ToDictionary(group => group.Key, group => group.Count());

        // Initialiser le tableau des résultats avec la taille du nombre de statuts
        int[] statusCounts = new int[Enum.GetValues(typeof(BO.Status)).Length];

        // Remplir le tableau avec les comptes de chaque statut
        foreach (var status in groupedByStatus)
        {
            statusCounts[(int)status.Key] = status.Value;
        }

        return statusCounts;
    }

    public BO.Call ReadCall(int callId)
    {
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> allAssignments;
        IEnumerable<DO.Volunteer> volunteers;
        DO.Call callData;

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = _dal.Call.ReadAll();
            allAssignments = _dal.Assignment.ReadAll();
            volunteers = _dal.Volunteer.ReadAll();
            callData = _dal.Call.Read(callId);
        }

        try
        {
            // Lire les détails de l'appel depuis la couche de données
            if (callData == null)
            {
                throw new Exception($"Call with ID {callId} not found in the data layer.");
            }

            // Lire les affectations de l'appel depuis la couche de données
            
            var assignments = allAssignments.Where(assignment => assignment.callId == callId).ToList();

            // Créer une liste d'objets BO.CallAssignInList à partir des affectations
            var callAssignInList = assignments.Select(a => new BO.CallAssignInList
            {
                VolunteerId = a.volunteerId,
                VolunteerName = volunteers.FirstOrDefault(x=>x.id==a.volunteerId)?.fullName??null,
                FinishTime = a.finishTreatment,
                AssignTime = a.startTreatment,
                FinishType = a.finishType.HasValue ? (BO.FinishType)a.finishType.Value : null//default(BO.FinishType)
            }).ToList();

            // Créer l'objet BO.Call avec les détails de l'appel et la liste des affectations
            var call = new BO.Call
            {
                Id = callData.id,
                CallType = (BO.CallType)callData.callType,
                Description = callData.Description,
                Address = callData.address,
                Latitude = callData.latitude,
                Longitude = callData.longitude,
                StartTime = callData.startTime,
                MaxTime = callData.maxTime,
                Status = CallManager.CalculateCallStatus(callData),
                AssignInList = callAssignInList
            };
            return call;
        }
        catch (Exception ex)
        {
            // Attraper l'exception de la couche de données et lancer une nouvelle exception appropriée
            throw new Exception($"An error occurred while reading the call with ID {callId}: {ex.Message}", ex);
        }
    }

    public void UpdateCall(BO.Call call)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        // Vérification de la validité de l'objet BO.Call
        try
        {
            Helpers.CallManager.isValidBoCall(call);
        }
        catch (Exception ex)
        {
            throw new BO.InputErrorExeption("Data not valid", ex);
        }

        // Vérification de la validité logique de l'objet BO.Call 
        try
        {
            Helpers.CallManager.isLogicBoCall(call);
        }
        catch (Exception ex)
        {
            throw new BO.LogicErrorException("not logic", ex);
        }


        (double? x, double? y)= Helpers.VolunteerManager.GetCoordinates(call.Address);//pas optimal 
        // Création de l'objet DO.Call à partir de l'objet BO.Call
        var doCall = new DO.Call
        {
            id = call.Id,
            callType = (DO.CallType)call.CallType,
            address = call.Address,
            latitude = x ?? 0.0, // pas normale que dans BO il est nullable et pas dans DO
            longitude = y ?? 0.0, // pas normale que dans BO il est nullable et pas dans DO
            startTime = call.StartTime,
            Description = call.Description,
            maxTime = call.MaxTime,
        };

        try
        {
            // Tentative de mise à jour de l'appel dans la couche de données
            lock (AdminManager.BlMutex) //stage 7
                _dal.Call.Update(doCall);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with ID={doCall.id} not found", ex);
        }
        Helpers.CallManager.Observers.NotifyListUpdated();
        Helpers.CallManager.Observers.NotifyItemUpdated(doCall.id);
    }

    public IEnumerable<BO.OpenCallInList>? OpenCallInListsByVolunteer(int volunteerId, BO.CallType? dataForWhere, BO.OpenCallInListData? dataForSort)
    {
        // Récupérer toutes les appels ouverts
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> assignments;
        IEnumerable<DO.Volunteer> volunteers;
        DateTime dalClock; //stage 7

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = _dal.Call.ReadAll();
            assignments = _dal.Assignment.ReadAll();
            dalClock = _dal.Config.Clock;
            volunteers = _dal.Volunteer.ReadAll();
        }

        DO.Volunteer? volunteer = volunteers.FirstOrDefault(x=>x.id==volunteerId);
        if (volunteer == null)
            throw new BO.BlDoesNotExistException($"Volunteer with ID={volunteerId} not found");


        var openCalls = calls
                                    .Where(call => (call.maxTime == null || call.maxTime > dalClock))

                                    .Where(call =>
                                    {
                                        //a => a.callId == callId && (a.finishType == null || a.finishType == DO.FinishType.Treated || a.finishType == DO.FinishType.expired));
                                        var assignment = assignments.FirstOrDefault(assignment => assignment.callId == call.id
                                                    && (assignment.finishType == DO.FinishType.Treated || assignment.finishType == null));//si deja faite par un volunteer ou en cours 
                                        return assignment == null; //pas encore faite
                                    })

                                    //pas trop loin
                                    .Where(call =>
                                    (Helpers.Tools.CalculateDistanceByType(call, volunteer, volunteer.typeOfDistance) < volunteer.maximumDistanceToReceiveCall))

                                    .Where(call =>
                                    dataForWhere switch
                                    {
                                        BO.CallType.Medical_Transportation => call.callType == (DO.CallType)BO.CallType.Medical_Transportation,
                                        BO.CallType.Urgent_Medical_Assistance => call.callType == (DO.CallType)BO.CallType.Urgent_Medical_Assistance,
                                        BO.CallType.Accompaniment_To_Medical_Appointments => call.callType == (DO.CallType)BO.CallType.Accompaniment_To_Medical_Appointments,
                                        BO.CallType.Essential_Shopping_Assistance => call.callType == (DO.CallType)BO.CallType.Essential_Shopping_Assistance,
                                        BO.CallType.Help_With_Medical_Paperwork => call.callType == (DO.CallType)BO.CallType.Help_With_Medical_Paperwork,
                                        BO.CallType.Psychological_Support => call.callType == (DO.CallType)BO.CallType.Psychological_Support,
                                        BO.CallType.Need_For_Medication => call.callType == (DO.CallType)BO.CallType.Need_For_Medication,
                                        BO.CallType.Training_And_Prevention => call.callType == (DO.CallType)BO.CallType.Training_And_Prevention,
                                        _ => true,
                                    })

                                    .OrderBy<DO.Call, object?>(call =>
                                    dataForSort switch
                                    {
                                        BO.OpenCallInListData.Id => call.id,
                                        BO.OpenCallInListData.CallType => call.callType,
                                        BO.OpenCallInListData.Address => call.address,
                                        BO.OpenCallInListData.StartTime => call.startTime,
                                        BO.OpenCallInListData.StartTreatment => assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.startTreatment,//si null ????
                                        BO.OpenCallInListData.FinishTreatment => assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.finishTreatment,
                                        BO.OpenCallInListData.FinishType => assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.finishType,
                                        _ => call.id,
                                    })

                                    .Select(call => new BO.OpenCallInList
                                    {
                                        Id = call.id,
                                        CallType = (BO.CallType)call.callType,
                                        Description = call.Description,
                                        Address = call.address,
                                        StartTime = call.startTime,
                                        MaxTime = call.maxTime,
                                        DistanceCallVolunteer = Helpers.Tools.CalculateDistanceByType(call, volunteer, volunteer.typeOfDistance)
                                    });
        return openCalls;
    }

    public IEnumerable<BO.ClosedCallInList>? ClosedCallInListsByVolunteer(int volunteerId, BO.CallType? dataForWhere, BO.ClosedCallInListData? dataForSort)
    {
        IEnumerable<DO.Call> calls;
        IEnumerable<DO.Assignment> assignments;
        IEnumerable<DO.Volunteer> volunteers;
        DateTime dalClock; //stage 7

        // Charger toutes les appels depuis le DAL
        lock (AdminManager.BlMutex)//stage 7
        {
            calls = _dal.Call.ReadAll();
            assignments = _dal.Assignment.ReadAll();
            dalClock = _dal.Config.Clock;
            volunteers = _dal.Volunteer.ReadAll();
        }

        // Récupérer toutes les appels ouverts
        DO.Volunteer? volunteer = volunteers.FirstOrDefault(x => x.id == volunteerId);
        if (volunteer == null)
            throw new BO.BlDoesNotExistException($"Volunteer with ID={volunteerId} not found");

        var closedCalls = calls
                                          .Where(call =>
                                          {
                                              var assignment = assignments.FirstOrDefault(assignment => ((assignment.callId == call.id)
                                                                                        && (assignment.volunteerId == volunteerId) && (assignment.finishType != null)));
                                              return (assignment != null);
                                          })
                                          .Where(call =>
                                           dataForWhere switch
                                           {
                                               BO.CallType.Medical_Transportation => call.callType == (DO.CallType)BO.CallType.Medical_Transportation,
                                               BO.CallType.Urgent_Medical_Assistance => call.callType == (DO.CallType)BO.CallType.Urgent_Medical_Assistance,
                                               BO.CallType.Accompaniment_To_Medical_Appointments => call.callType == (DO.CallType)BO.CallType.Accompaniment_To_Medical_Appointments,
                                               BO.CallType.Essential_Shopping_Assistance => call.callType == (DO.CallType)BO.CallType.Essential_Shopping_Assistance,
                                               BO.CallType.Help_With_Medical_Paperwork => call.callType == (DO.CallType)BO.CallType.Help_With_Medical_Paperwork,
                                               BO.CallType.Psychological_Support => call.callType == (DO.CallType)BO.CallType.Psychological_Support,
                                               BO.CallType.Need_For_Medication => call.callType == (DO.CallType)BO.CallType.Need_For_Medication,
                                               BO.CallType.Training_And_Prevention => call.callType == (DO.CallType)BO.CallType.Training_And_Prevention,
                                               _ => true,
                                           })
                                           .OrderBy<DO.Call, object?>(call =>
                                           dataForSort switch
                                           {
                                               BO.ClosedCallInListData.Id => call.id,
                                               BO.ClosedCallInListData.CallType => call.callType,
                                               BO.ClosedCallInListData.Address => call.address,
                                               BO.ClosedCallInListData.StartTime => call.startTime,
                                               BO.ClosedCallInListData.StartTreatment => assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.startTreatment, ///si null ???
                                               BO.ClosedCallInListData.FinishTreatment => assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.finishTreatment,
                                               BO.ClosedCallInListData.FinishType => assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.finishType,
                                               _ => call.id,
                                           })
                                           .Select(call => new BO.ClosedCallInList
                                           {
                                               Id = call.id,
                                               CallType = (BO.CallType)call.callType,
                                               Address = call.address,
                                               StartTime = call.startTime,
                                               StartTreatment = assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.startTreatment ?? DateTime.MinValue,
                                               FinishTreatment = assignments.FirstOrDefault(assignment => assignment.callId == call.id)?.finishTreatment,
                                               FinishType = (BO.FinishType?)((assignments.FirstOrDefault(assignment => assignment.callId == call.id && assignment.finishType == DO.FinishType.Treated) != null) ? DO.FinishType.Treated :
                                                                                (assignments.FirstOrDefault(assignment => assignment.callId == call.id).finishType))
                                           });
        return closedCalls;
    }
}

