/// <summary>
/// Contains details for logical data entity "Volunteer Call"
/// </summary>
/// <param name="Id"> Found by search in DO.Assignment </param>
/// <param name="CallId"> Represents a number that identifies the call that the volunteer chose to handle </param>
/// <param name="CallType"> The specific system type </param>
/// <param name="Description"> Detailed details of the call</param>
/// <param name="Address"> Full and real address in correct format, of the reading location. </param>
/// <param name="StartTime"> Time (date and time) when the call was opened by the manager. </param>
/// <param name="MaxTime"> Time (date and time) by which the reading should be closed. </param>
/// <param name="StartTreatment"> Time (date and time) by which the call was taken by this volunteer </param>
/// <param name="DistanceCallVolunteer"> distance between the volunteer and the call </param>
/// <param name="Statut"> the statut of the call . </param>
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class CallInProgress
{
    public int Id { get; set; }//init block dans BO.Volunteer ReadVolunteerAndHisCall
    public int CallId { get; set; }//init block dans BO.Volunteer ReadVolunteerAndHisCall
    public CallType CallType { get; set; }
    public string? Description { get; set; } = null;
    public string Address { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? MaxTime { get; set; } = null;
    public DateTime StartTreatment { get; set; } 
    public double? DistanceCallVolunteer { get; set; } //dans l'enonce c'est pas cense etre nullable mais vu que volunteer n'est pas oblige 
    //d'avoir d'adresse ...
    public StatusInProgress Statut { get; set; }
    public override string ToString() {
    return $"Id: {Id}, CallId: {CallId}, CallType: {CallType}, Description: {Description}, Address: {Address}, " +
              $"StartTime: {StartTime}, MaxTime: {MaxTime}, StartTreatment: {StartTreatment}, DistanceCallVolunteer: {DistanceCallVolunteer}, " +
                $"Statut: {Statut}";
    }
}


