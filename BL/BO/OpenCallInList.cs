/// <summary>
/// Contains details for a "call open in list" logical data entity
/// </summary>
/// <param name="Id"> Found by search in DO.Assignment </param>
/// <param name="CallType"> The specific system type </param>
/// <param name="Description"> Detailed details of the call</param>
/// <param name="Address"> Full and real address in correct format, of the reading location. </param>
/// <param name="StartTime"> Time (date and time) when the call was opened by the manager. </param>
/// <param name="MaxTime"> Time (date and time) by which the reading should be closed. </param>
/// <param name="DistanceCallVolunteer"> Time (date and time) by which the reading should be closed. </param>

using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;


public class OpenCallInList
{
    public int Id { get; init; }
    public CallType CallType { get; set; }
    public string? Description { get; set; } = null;
    public string Address { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? MaxTime { get; set; } = null;
    public double DistanceCallVolunteer { get; set; }
    public override string ToString()
    {
        return $"Id: {Id}, CallType: {CallType}, Description: {Description}, Address: {Address}, StartTime: {StartTime}, " +
               $"MaxTime: {MaxTime}, DistanceCallVolunteer: {DistanceCallVolunteer}";
    }
}

