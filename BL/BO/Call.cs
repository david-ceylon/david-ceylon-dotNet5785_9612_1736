///<summary>
///contains details for Call    
///</summary>
///<param name="Id"> Represents a number that uniquely identifies the call </param>
///<param name="CallType"> Represent the type of the call</param>
///<param name="Description"> Detailed details of the call</param>
///<param name="Address"> Full and real address in correct format, of the reading location. </param>
///<param name="Latitude"> the latitude of the address </param>
///<param name="Longitude"> the longitude of the address </param>
///<param name="StartTime"> Time (date and time) when the call was opened </param>
///<param name="MaxTime"> Time (date and time) by which the call should be closed. </param>
///<param name="Status"> Represent the statut of the call</param>
///<param name="AssignInList"> Represent the list of the volunteers that are assigned to the call</param>"

using DalApi;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;
public class Call
{
    public int Id { get; set; }
    public CallType CallType { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? MaxTime { get; set; }
    public Status Status { get; set; }
    public List<BO.CallAssignInList>? AssignInList { get; set; }
    public override string ToString()
    {
        return $"Id: {Id}, CallType: {CallType}, Description: {Description}, Address: {Address}, " +
               $"Latitude: {Latitude}, Longitude: {Longitude}, StartTime: {StartTime}, MaxTime: {MaxTime}, " +
               $"Status: {Status}, AssignInList: {AssignInList}";
    }

    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    public Call()
    {        
        Id = 0;
        CallType = CallType.None;
        Description = null;
        Address = null;
        Latitude = null;
        Longitude = null;
        StartTime = _dal.Config.Clock;
        MaxTime = null;
        Status = Status.Open;
        AssignInList = new List<BO.CallAssignInList>();
    }

}

