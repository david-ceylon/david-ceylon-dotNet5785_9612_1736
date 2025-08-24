///<summary>
///contains details for manager and volunteer logical layer
///</summary>
///<param name="id">personal unique id</param>  
///<param name="name">first name and last name</param>
///<param name="phoneNumber">phone number with 10 digits and begin with "0"</param>
///<param name="email">email address</param>
///<param name="passWord">access code</param>
///<param name="address">full current address</param>"
///<param name="latitude">a number indicating how far a point on Earth is south or north of the equator</param>
///<param name="longitude">a number indicating how far a point on Earth is east or west of the equator</param>
///<param name="role">what is the role of the volunteer</param>"
/// <param name="active"> Is the volunteer active or inactive? </param>
/// <param name="maximumDistanceToReceiveCall"> Each volunteer will define through the display the maximum distance for receiving a call. will be able to choose a reading from among all the readings that are within this distance range.</param>
/// <param name="typeOfDistance">Aerial distance, walking distance, driving distance </param>
/// <param name="sumCallDone">number of calls done by the volunteer</param>
/// <param name="sumCallAnnulated">number of calls annulated by the volunteer</param>
/// <param name="sumCallFailed">number of calls failed by the volunteer</param>
/// <param name="callInProgress">call in progress by the volunteer</param>




using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO;
public class Volunteer
{
    public int Id { get; set; }///init block dans BO.Volunteer ReadVolunteerAndHisCall/init block dans BO.Volunteer ReadVolunteerAndHisCall
    public string Name { get; set; }
    public string phoneNumber { get; set; }//pourtant phone est un int en Dal 
    public string email { get; set; }
    public string? passWord { get; set; }
    public string? address { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
    public Role role { get; set; }
    public bool active { get; set; }
    public double? maximumDistanceToReceiveCall { get; set; }
    public TypeOfDistance typeOfDistance { get; set; }
    public int sumCallDone { get; set; }
    public int sumCallAnnulated { get; set; }
    public int sumCallFailed { get; set; }
    public BO.CallInProgress? callInProgress { get; set; }
    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, phoneNumber: {phoneNumber}, email: {email}, passWord: {passWord}, address: {address}, " +
               $"longitude: {longitude}, latitude: {latitude}, role: {role}, active: {active}, maximumDistanceToReceiveCall: {maximumDistanceToReceiveCall}, " +
               $"typeOfDistance: {typeOfDistance}, sumCallDone: {sumCallDone}, sumCallAnnulated: {sumCallAnnulated}, sumCallFailed: {sumCallFailed}, " +
               $"callInProgress: {callInProgress}";

    }
}
