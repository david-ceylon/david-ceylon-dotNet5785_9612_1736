///<summary>
///contains a history of a call handled by a volunteer
///</summary>
///<param name="VolunteerId">id of the volunteer</param>
///<param name="VolunteerName">name of the volunteer</param>
///<param name="AssignTime">time when the call was assigned to the volunteer</param>
///<param name="FinishTime">time when the call was finished/abondoned by the volunteer</param>
///<param name="FinishType">type of finish of the call</param>

using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class CallAssignInList
{
    public int? VolunteerId { get; set; }
    public string? VolunteerName { get; set; }
    public DateTime AssignTime { get; set; }
    public DateTime? FinishTime { get; set; }
    public FinishType? FinishType { get; set; }
    public override string ToString() => this.ToStringProperty();

}
