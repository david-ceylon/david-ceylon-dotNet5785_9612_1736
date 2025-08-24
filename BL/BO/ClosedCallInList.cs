/// <summary>
/// Contains details for a "call open in list" logical data entity
/// </summary>
/// <param name="Id"> Found by search in DO.Assignment </param>
/// <param name="CallType"> The specific system type </param>
/// <param name="Address"> Full and real address in correct format, of the reading location. </param>
/// <param name="StartTime"> Time (date and time) when the call was opened by the manager. </param>
/// <param name="StartTreatment"> Time (date and time) by which the reading should be closed. </param>
/// <param name="finishTreatment"> Time (date and time) when the current volunteer finished handling the current call. </param>
/// <param name="finishType"> The manner in which the treatment of the current reading was completed by the current volunteer. </param>

using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;


public class ClosedCallInList
{
    public int Id { get; init; }
    public CallType CallType { get; set; }
    public string Address { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime StartTreatment { get; set; }
    public DateTime? FinishTreatment { get; set; } = null;
    public FinishType? FinishType { get; set; } = null;
    public override string ToString()
    {
        return $"Id: {Id}, CallType: {CallType}, Address: {Address}, StartTime: {StartTime}, StartTreatment: {StartTreatment}, " +
               $"FinishTreatment: {FinishTreatment}, FinishType: {FinishType}";
    }
}

