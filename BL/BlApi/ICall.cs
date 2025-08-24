///<summary>
///interface for the call
/// </summary>
///
///

using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace BlApi;

public interface ICall : IObservable //stage 5 
{
    public int[] numberOfCallByStatus(); // ok

    IEnumerable<BO.CallInList>? listOfCall(BO.CallInListData? dataToWhere, object? data, BO.CallInListData? dataToSortBy); // 
    
    BO.Call ReadCall(int callId); // ok

    void UpdateCall(BO.Call call); // ok

    void DeleteCall(int callId); // ok

    void CreateCall(BO.Call call); // ok

    IEnumerable<BO.ClosedCallInList>? ClosedCallInListsByVolunteer(int volunteerID, BO.CallType? dataForWhere, BO.ClosedCallInListData? dataForSort); //

    IEnumerable<BO.OpenCallInList>? OpenCallInListsByVolunteer(int volunteerID, BO.CallType? dataForWhere, BO.OpenCallInListData? dataForSort); //

    void CompleteCall(int volunteerID, int assignmentId); // ok

    void CancelCall(int volunteerID, int assignmentId); // ok

    void AssignCall(int volunteerID, int callId); // 

    void CompleteCallFromBl(int volunteerID, int assignmentId); // ok

    void CancelCallFromBl(int volunteerID, int assignmentId); // ok

    void AssignCallFromBl(int volunteerID, int callId); // 
}
