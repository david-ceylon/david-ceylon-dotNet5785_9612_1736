///<summary>
///contains details for volunteer just for the manager
///</summary>
///<param name="Id">personal unique id</param>
///<param name="Name">first name and last name</param>
///<param name="active"> Is the volunteer active or inactive? </param>
///<param name="sumCallDone">number of calls done by the volunteer</param>
///<param name="sumCallAnnulated">number of calls annulated by the volunteer</param>
///<param name="sumCallFailed">number of calls failed by the volunteer</param>
///<param name="callInProgress">call in progress by the volunteer</param>

using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;

public class VolunteerInList
{
    public int Id { get; set; }//peut etre init 
    public string Name { get; set; }
    public bool active { get; set; }
    public int sumCallDone { get; set; }
    public int sumCallAnnulated { get; set; }
    public int sumCallFailed { get; set; }
    public int? idCallInProgress { get; set; }
    public CallType CallTypeInProgress { get; set; }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, active: {active}, sumCallDone: {sumCallDone}, sumCallAnnulated: {sumCallAnnulated}" +
            $", sumCallFailed: {sumCallFailed}, idCallInProgress: {idCallInProgress}, CallTypeInProgress: {CallTypeInProgress}";

    }
}