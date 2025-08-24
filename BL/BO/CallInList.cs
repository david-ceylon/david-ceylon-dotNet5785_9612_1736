/// <summary>
/// contains details for the call in the list
/// </summary>
/// <param name="Id"> id of the (current ?) assignment </param>
/// <param name="CallId"> id of the call </param>
/// <param name="CallType"> type of the call </param>
/// <param name="StartTime"> time when the call was opened </param>
/// <param name="RemainingTime"> time remaining for the call </param>
/// <param name="LastVolunteer"> the last volunteer that handled the call </param>
/// <param name="CallDuration"> the total duration of the call </param>
/// <param name="Status"> the status of the call </param>
/// <param name="SumAssignment"> the number of assignments for the call </param>


using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class CallInList
{
    public int Id { get; set; }
    public int CallId { get; set; }
    public CallType CallType { get; set; }
    public DateTime StartTime { get; set; }
    public TimeSpan? RemainingTime { get; set; }
    public string? LastVolunteer { get; set; }
    public TimeSpan? CallDuration { get; set; }
    public Status Status { get; set; }
    public int SumAssignment { get; set; }
    public override string ToString()
    {
        return $"Id: {Id}, CallId: {CallId}, CallType: {CallType}, StartTime: {StartTime}, " +
               $"RemainingTime: {RemainingTime}, LastVolunteer: {LastVolunteer}, CallDuration: {CallDuration}, " +
               $"Status: {Status}, SumAssignment: {SumAssignment}";
    }

}
