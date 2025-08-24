using BlApi;
using BO;
using System;
using System.Runtime.CompilerServices;

namespace BlTest;

internal class Program
{

    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    static void Main(string[] args)
    {

        try
        {
            Program.MainMenu();
        }
        catch(Exception ms)
        {
            Console.WriteLine(ms.Message);
        }
    }

    public static void MainMenu() //The Main menu step 1 
    {
        Console.WriteLine("Welcome to the Emergency Call System");
        Console.WriteLine("Please select an option:");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. CallsMenu");
        Console.WriteLine("2. VolunteersMenu");
        Console.WriteLine("3. AdminMenu");
        //Console.WriteLine("4. IBIMebu");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice)
        {
            case 0:
                Console.WriteLine("Goodbye");
                break;
            case 1:
                CallsMenu();
                break;
            case 2:
                VolunteersMenu();
                break;
            case 3:
                AdminMenu();
                break;
            default:
                Console.WriteLine("Invalid choice,Do again");
                MainMenu();
                break;
        }
    }
    private static object? ParseData(string dataInput)
    {
        if (Enum.TryParse(typeof(Status), dataInput, out var statusResult))
        {
            return (Status)statusResult;
        }
        if (Enum.TryParse(typeof(CallType), dataInput, out var callTypeResult))
        {
            return (CallType)callTypeResult;
        }
        if (int.TryParse(dataInput, out var intResult))
        {
            return intResult;
        }
        if (DateTime.TryParse(dataInput, out var dateTimeResult))
        {
            return dateTimeResult;
        }
        if (TimeSpan.TryParse(dataInput, out var timeSpanResult))
        {
            return timeSpanResult;
        }

        return null;
    }

    private static void CallsMenu()
    {
        Console.WriteLine("Welcome to the Calls Menu");
        Console.WriteLine("Please select an option:");
        Console.WriteLine("0. Back to Main Menu");
        Console.WriteLine("1. Number Of Call By Status");
        Console.WriteLine("2. List of Calls");
        Console.WriteLine("3. Read Call");
        Console.WriteLine("4. Update Call");
        Console.WriteLine("5. Delete Call");
        Console.WriteLine("6. Create Call");
        Console.WriteLine("7. Closed Call In Lists By Volunteer");
        Console.WriteLine("8. Open Call In Lists By Volunteer");
        Console.WriteLine("9. Complete Call");
        Console.WriteLine("10. Cancel Call");
        Console.WriteLine("11. Assign Call");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice) 
        {
            case 0: // ok 
                MainMenu();
                break;
            case 1: // ok
                var statuses = s_bl.Call.numberOfCallByStatus();
                Console.WriteLine("Number of Calls by Status:");
                foreach (Status status in Enum.GetValues(typeof(Status)))
                {
                    Console.WriteLine($"{status}: {statuses[(int)status]}");
                }
                CallsMenu();
                break;
            case 2: // ok 
                // Ask for data to filter by
                Console.WriteLine("Select data to filter by (or press Enter to skip):");
                foreach (var value in Enum.GetValues(typeof(BO.CallInListData)))
                {
                    Console.WriteLine($"{(int)value}. {value}");
                }
                BO.CallInListData? dataToWhere = null;
                if (int.TryParse(Console.ReadLine(), out int whereChoice) && Enum.IsDefined(typeof(BO.CallInListData), whereChoice))
                {
                    dataToWhere = (BO.CallInListData)whereChoice;
                }

                // Ask for additional data
                Console.Write("Enter additional data (data): ");
                var dataInput = Console.ReadLine();
                object? data = ParseData(dataInput);

                // Ask for data to sort by
                Console.WriteLine("Select data to sort by (or press Enter to skip):");
                foreach (var value in Enum.GetValues(typeof(BO.CallInListData)))
                {
                    Console.WriteLine($"{(int)value}. {value}");
                }
                BO.CallInListData? dataToSortBy = null;
                if (int.TryParse(Console.ReadLine(), out int sortByChoice) && Enum.IsDefined(typeof(BO.CallInListData), sortByChoice))
                {
                    dataToSortBy = (BO.CallInListData)sortByChoice;
                }


                var calls = s_bl.Call.listOfCall(dataToWhere, data, dataToSortBy);
                foreach (var calll in calls)
                {
                    Console.WriteLine(calll);
                }
                CallsMenu();
                break;
            case 3: // ok
                Console.WriteLine("Enter Call Id:");
                int callId = int.Parse(Console.ReadLine());
                var call = s_bl.Call.ReadCall(callId);
                Console.WriteLine(call);
                CallsMenu();
                break;
            case 4: // ok
                BO.Call callToUpdate = inputBoCall(); // Populate this object with necessary data
                s_bl.Call.UpdateCall(callToUpdate);
                CallsMenu();
                break;
            case 5: // ok
                Console.WriteLine("Enter Call Id to delete:");
                int deleteCallId = int.Parse(Console.ReadLine());
                s_bl.Call.DeleteCall(deleteCallId);
                CallsMenu();
                break;
            case 6: // ok
                BO.Call callToCreate = inputBoCall(); // Populate this object with necessary data
                s_bl.Call.CreateCall(callToCreate);
                CallsMenu();
                break;
            case 7: // ok
                // Ask for Volunteer ID
                Console.WriteLine("Enter Volunteer ID:");
                if (!int.TryParse(Console.ReadLine(), out int volunteerID))
                {
                    Console.WriteLine("Invalid Volunteer ID.");
                    break;
                }

                // Ask for Call Type
                Console.WriteLine("Select Call Type to filter by (optional):");
                foreach (var value in Enum.GetValues(typeof(BO.CallType)))
                {
                    Console.WriteLine($"{(int)value}: {value}");
                }
                BO.CallType? dataForWhere = null;
                string callTypeInput = Console.ReadLine();
                if (int.TryParse(callTypeInput, out int callTypeValue) && Enum.IsDefined(typeof(BO.CallType), callTypeValue))
                {
                    dataForWhere = (BO.CallType)callTypeValue;
                }

                // Ask for Closed Call In List Data to sort by
                Console.WriteLine("Select Closed Call In List Data to sort by (optional):");
                foreach (var value in Enum.GetValues(typeof(BO.ClosedCallInListData)))
                {
                    Console.WriteLine($"{(int)value}: {value}");
                }
                BO.ClosedCallInListData? dataForSort = null;
                string sortDataInput = Console.ReadLine();
                if (int.TryParse(sortDataInput, out int sortDataValue) && Enum.IsDefined(typeof(BO.ClosedCallInListData), sortDataValue))
                {
                    dataForSort = (BO.ClosedCallInListData)sortDataValue;
                }

                var closedCallInLists = s_bl.Call.ClosedCallInListsByVolunteer(volunteerID, dataForWhere, dataForSort);
                if (closedCallInLists != null)
                {
                    foreach (var closedCall in closedCallInLists)
                    {
                        Console.WriteLine(closedCall);
                    }
                }
                else
                {
                    Console.WriteLine("No closed calls found for the specified criteria.");
                }
                CallsMenu();
                break;
            case 8: // ok
                // Ask for Volunteer ID
                Console.WriteLine("Enter Volunteer ID:");
                if (!int.TryParse(Console.ReadLine(), out int volunteerID2))
                {
                    Console.WriteLine("Invalid Volunteer ID.");
                    break;
                }

                // Ask for Call Type
                Console.WriteLine("Select Call Type to filter by (optional):");
                foreach (var value in Enum.GetValues(typeof(BO.CallType)))
                {
                    Console.WriteLine($"{(int)value}: {value}");
                }
                BO.CallType? dataForWhere2 = null;
                string callTypeInput2 = Console.ReadLine();
                if (int.TryParse(callTypeInput2, out int callTypeValue2) && Enum.IsDefined(typeof(BO.CallType), callTypeValue2))
                {
                    dataForWhere = (BO.CallType)callTypeValue2;
                }

                // Ask for Open Call In List Data to sort by
                Console.WriteLine("Select Open Call In List Data to sort by (optional):");
                foreach (var value in Enum.GetValues(typeof(BO.OpenCallInListData)))
                {
                    Console.WriteLine($"{(int)value}: {value}");
                }
                BO.OpenCallInListData? dataForSort2 = null;
                string sortDataInput2 = Console.ReadLine();
                if (int.TryParse(sortDataInput2, out int sortDataValue2) && Enum.IsDefined(typeof(BO.OpenCallInListData), sortDataValue2))
                {
                    dataForSort = (ClosedCallInListData?)(BO.OpenCallInListData)sortDataValue2;
                }

                var openCallInLists = s_bl.Call.OpenCallInListsByVolunteer(volunteerID2, dataForWhere2, dataForSort2);
                if (openCallInLists != null)
                {
                    foreach (var openCall in openCallInLists)
                    {
                        Console.WriteLine(openCall);
                    }
                }
                else
                {
                    Console.WriteLine("No open calls found for the specified criteria.");
                }
                CallsMenu();
                break;
            case 9: // ok
                Console.WriteLine("Enter Volunteer Id:");
                int completeVolunteerId = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Assignment Id:");
                int assignmentId = int.Parse(Console.ReadLine());
                s_bl.Call.CompleteCall(completeVolunteerId, assignmentId);
                break;
            case 10: // ok
                Console.WriteLine("Enter Volunteer Id:");
                int cancelVolunteerId = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Assignment Id:");
                int cancelAssignmentId = int.Parse(Console.ReadLine());
                s_bl.Call.CancelCall(cancelVolunteerId, cancelAssignmentId);
                break;
            case 11: // ok
                Console.WriteLine("Enter Volunteer Id:");
                int assignVolunteerId = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Call Id:");
                int assignCallId = int.Parse(Console.ReadLine());
                s_bl.Call.AssignCall(assignVolunteerId, assignCallId);
                break;
        }
    }
    private static BO.Call inputBoCall() // Revoir
    {
        int callId;
        while (true)
        {
            Console.WriteLine("Enter Call Id");
            if (int.TryParse(Console.ReadLine(), out callId)) break;
            Console.WriteLine("Invalid input. Please enter a valid Volunteer Id.");
        }

        int callType;
        while (true)
        {
            Console.WriteLine("Enter Call Type (0: Preparing, 1: Transporting, 2: Falafel, 3: Couscous, 4: None):");
            if (int.TryParse(Console.ReadLine(), out callType) && Enum.IsDefined(typeof(CallType), callType)) break;
            Console.WriteLine("Invalid input. Please enter a valid Call Type.");
        }

        Console.WriteLine("Enter Description:");
        string description = Console.ReadLine();

        Console.WriteLine("Enter Address:");
        string address = Console.ReadLine();

        //double latitude;
        //while (true)
        //{
        //    Console.WriteLine("Enter Latitude:");
        //    if (double.TryParse(Console.ReadLine(), out latitude)) break;
        //    Console.WriteLine("Invalid input. Please enter a valid Latitude.");
        //}

        //double longitude;
        //while (true)
        //{
        //    Console.WriteLine("Enter Longitude:");
        //    if (double.TryParse(Console.ReadLine(), out longitude)) break;
        //    Console.WriteLine("Invalid input. Please enter a valid Longitude.");
        //}

        DateTime startTime;
        while (true)
        {
            Console.WriteLine("Enter Start Time (yyyy-MM-dd HH:mm:ss):");
            if (DateTime.TryParse(Console.ReadLine(), out startTime)) break;
            Console.WriteLine("Invalid input. Please enter a valid Start Time.");
        }

        DateTime? maxTime = null;
        Console.WriteLine("Enter Max Time (yyyy-MM-dd HH:mm:ss) (optional, press Enter to skip):");
        string maxTimeInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(maxTimeInput))
        {
            if (DateTime.TryParse(maxTimeInput, out DateTime parsedMaxTime))
            {
                maxTime = parsedMaxTime;
            }
            else
            {
                Console.WriteLine("Invalid input. Skipping Max Time.");
            }
        }

        int status;
        while (true)
        {
            Console.WriteLine("Enter Status (0: New, 1: InProgress, 2: Completed):");
            if (int.TryParse(Console.ReadLine(), out status) && Enum.IsDefined(typeof(Status), status)) break;
            Console.WriteLine("Invalid input. Please enter a valid Status.");
        }

        return new BO.Call
        {
            Id = callId,
            CallType = (CallType)callType,
            Description = description,
            Address = address,
            //Latitude = latitude,
            //Longitude = longitude,
            StartTime = startTime,
            MaxTime = maxTime


        };
    }


    private static void VolunteersMenu()
    {
        Console.WriteLine("Welcome to the Volunteers Menu");
        Console.WriteLine("Please select an option:");
        Console.WriteLine("0. Back to Main Menu");
        Console.WriteLine("1. Read Role");
        Console.WriteLine("2. Read Volunteers");
        Console.WriteLine("3. Read Volunteer And His Call");
        Console.WriteLine("4. Update Volunteer");
        Console.WriteLine("5. Delete Volunteer");
        Console.WriteLine("6. Create Volunteer");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice)
        {
            case 0:
                MainMenu();
                break;
            case 1:
                Console.WriteLine("Enter Volunteer Name");
                string volunteerName = Console.ReadLine();
                Console.WriteLine("Enter Password");
                string password = Console.ReadLine();
                Console.WriteLine(s_bl.Volunteer.ReadRole(volunteerName, password));
                VolunteersMenu();
                break;
            case 2:
                //je verifie pas les input 

                Console.WriteLine("Do you want to see active volunteers? (y/n) , for both press enter ");
                string? active = Console.ReadLine();
                bool? boolActive = (active == "y" ? true : active == "n" ? false : null);

                Console.WriteLine("Do you want to sort by? (0 for id, 1 for Name, 2 for sumCallDone, 3 for sumCallAnnulated, 4 for sumCallFailed, 5 for CallTypeInProgress) ," +
                    " for sort by id press enter");
                int? dataToSort;
                BO.VolunteerInListData? volunteerInListData = new();
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    volunteerInListData = (BO.VolunteerInListData)result;
                }
                else
                {
                    volunteerInListData = null;
                }
                List<BO.VolunteerInList>? volunteers = s_bl.Volunteer.ReadVolunteers(boolActive, volunteerInListData).ToList();
                foreach (var volunteer in volunteers)
                {
                    Console.WriteLine(volunteer);
                }
                VolunteersMenu();
                break;
            case 3:
                Console.WriteLine("Enter Volunteer Id");
                int volunteerId = int.Parse(Console.ReadLine());
                Console.WriteLine(s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId));
                VolunteersMenu();
                break;
            case 4:
                BO.Volunteer volunteerToUpdate = inputBoVolunteer();
                s_bl.Volunteer.UpdateVolunteer(volunteerToUpdate, volunteerToUpdate.Id);
                VolunteersMenu();
                break;
            case 5:
                Console.WriteLine("Enter id of volunteer to delete");
                int volunteerToDeleteId = int.Parse(Console.ReadLine());
                s_bl.Volunteer.DeleteVolunteer(volunteerToDeleteId);
                VolunteersMenu();
                break;
            case 6:
                BO.Volunteer volunteerToCreate = inputBoVolunteer();
                s_bl.Volunteer.CreateVolunteer(volunteerToCreate);
                VolunteersMenu();
                break;
            default:
                Console.WriteLine("Invalid choice,Do again");
                VolunteersMenu();
                break;
        }
    }

    private static BO.Volunteer inputBoVolunteer()
    {
        int volunteerId;
        while (true)
        {
            Console.WriteLine("Enter Volunteer Id");
            if (int.TryParse(Console.ReadLine(), out volunteerId)) break;
            Console.WriteLine("Invalid input. Please enter a valid Volunteer Id.");
        }

        string volunteerName;
        while (true)
        {
            Console.WriteLine("Enter Volunteer Name");
            volunteerName = Console.ReadLine();
            if (!string.IsNullOrEmpty(volunteerName)) break;
            Console.WriteLine("Invalid input. Please enter a valid Name.");
        }
        
        string phoneNumber;
        while (true)
        {
            Console.WriteLine("Enter Phone Number");
            phoneNumber = Console.ReadLine();
            if (!string.IsNullOrEmpty(phoneNumber)) break;
            Console.WriteLine("Invalid input. Please enter a valid Phone Number.");
        }

        string email;
        while (true)
        {
            Console.WriteLine("Enter Email");
            email = Console.ReadLine();
            if (!string.IsNullOrEmpty(email)) break;
            Console.WriteLine("Invalid input. Please enter a valid Email.");
        }

        Console.WriteLine("Enter Password");
        string password = Console.ReadLine();

        Console.WriteLine("Enter Address");
        string address = Console.ReadLine();

        int role;
        BO.Role roleBo = new();
        while (true)
        {
            Console.WriteLine("Enter Role : 0 to volunteer, 1 to manager");
            if (int.TryParse(Console.ReadLine(), out role))
            {
                if (role == 0)
                {
                    roleBo = BO.Role.volunteer;
                    break;
                }
                if (role == 1)
                {
                    roleBo = BO.Role.manager;
                    break;
                }
                else
                    Console.WriteLine("Invalid input. Please enter a valid Role.");
            }
            Console.WriteLine("Invalid input. Please enter a valid Role.");
        }

        bool active;
        while (true)
        {
            Console.WriteLine("Enter Active (true/false)");
            if (bool.TryParse(Console.ReadLine(), out active)) break;
            Console.WriteLine("Invalid input. Please enter true or false.");
        }

        double maximumDistanceToReceiveCall;
        while (true)
        {
            Console.WriteLine("Enter Maximum Distance To Receive Call");
            if (double.TryParse(Console.ReadLine(), out maximumDistanceToReceiveCall)) break;
            Console.WriteLine("Invalid input. Please enter a valid distance.");
        }

        int typeOfDistance;
        BO.TypeOfDistance typeOfDistanceBo = new();
        while (true)
        {
            Console.WriteLine("Enter Type Of Distance: 0 for Aerial, 1 for Walking, 2 for Driving");
            if (int.TryParse(Console.ReadLine(), out typeOfDistance))
            {
                if (typeOfDistance == 0)
                {
                    typeOfDistanceBo = BO.TypeOfDistance.Aerial;
                    break;
                }
                if (typeOfDistance == 1)
                {
                    typeOfDistanceBo = BO.TypeOfDistance.walking;
                    break;
                }
                if (typeOfDistance == 2)
                {
                    typeOfDistanceBo = BO.TypeOfDistance.driving;
                    break;
                }
                else
                    Console.WriteLine("Invalid input. Please enter a valid Type Of Distance.");
            }
                Console.WriteLine("Invalid input. Please enter a valid Type Of Distance.");
        }

        return new BO.Volunteer()
        {
            Id = volunteerId,
            Name = volunteerName,
            phoneNumber = phoneNumber,
            email = email,
            passWord = password,
            address = address,
            role = roleBo,
            active = active,
            maximumDistanceToReceiveCall = maximumDistanceToReceiveCall,
            typeOfDistance = typeOfDistanceBo
        };
    }

    private static void AdminMenu()
    {
        Console.WriteLine("Welcome to the Admin Menu");
        Console.WriteLine("Please select an option:");
        Console.WriteLine("0. Back to Main Menu");
        Console.WriteLine("1. Get Risk Range");
        Console.WriteLine("2. Set Risk Range");
        Console.WriteLine("3. Initialize DB");
        Console.WriteLine("4. Reset DB");
        Console.WriteLine("5. Get Clock");
        Console.WriteLine("6. Forward Clock");
        int choice;
        while (true)
        {
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                choice = 99;
            }
            switch (choice)
            {
                case 0:
                    MainMenu();
                    return;
                case 1:
                    Console.WriteLine(s_bl.Admin.GetRiskRange());
                    AdminMenu();
                    break;
                case 2:
                    Console.WriteLine("Enter Risk Range");
                    TimeSpan riskRange;
                    while (!TimeSpan.TryParse(Console.ReadLine(), out riskRange))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid TimeSpan.");
                    }
                    s_bl.Admin.SetRiskRange(riskRange);
                    AdminMenu();
                    break;
                case 3:
                    s_bl.Admin.InitializeDB();
                    AdminMenu();
                    break;
                case 4:
                    s_bl.Admin.ResetDB();
                    AdminMenu();
                    break;
                case 5:
                    Console.WriteLine(s_bl.Admin.GetClock());
                    AdminMenu();
                    break;
                case 6:
                    Console.WriteLine("Enter TimeUnit: 0 for Second, 1 for Minute, 2 for Hour, 3 for Day");
                    int unit;
                    while (!int.TryParse(Console.ReadLine(), out unit) || unit < 0 || unit > 3)
                    {
                        Console.WriteLine("Invalid input. Please enter a valid TimeUnit.");
                    }
                    s_bl.Admin.ForwardClock((BO.TimeUnit)unit);
                    AdminMenu();
                    break;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    AdminMenu();
                    break;
            }
            break;
        }
    }
}
//TimeSpan GetRiskRange();
//    void SetRiskRange(TimeSpan riskRange);
//    void InitializeDB();
//    void ResetDB();
//    DateTime GetClock();
//    void ForwardClock(BO.TimeUnit unit);



    //    public int Id { get; set; }///init block dans BO.Volunteer ReadVolunteerAndHisCall/init block dans BO.Volunteer ReadVolunteerAndHisCall
    //public string Name { get; set; }
    //public string phoneNumber { get; set; }//pourtant phone est un int en Dal 
    //public string email { get; set; }
    //public string? passWord { get; set; }
    //public string? address { get; set; }
    //public double? longitude { get; set; }
    //public double? latitude { get; set; }
    //public Role role { get; set; }
    //public bool active { get; set; }
    //public double? maximumDistanceToReceiveCall { get; set; }
    //public TypeOfDistance typeOfDistance { get; set; }
    //public int sumCallDone { get; set; }
    //public int sumCallAnnulated { get; set; }
    //public int sumCallFailed { get; set; }
    //public BO.CallInProgress? callInProgress { get; set; }



//BO.Role ReadRole(string volunteerName, string password);
//IEnumerable<BO.VolunteerInList>? ReadVolunteers(bool? active, BO.VolunteerInListData? dataToSort);
//BO.Volunteer ReadVolunteerAndHisCall(int volunteerId);
//void UpdateVolunteer(BO.Volunteer volunteer, int volunteerId);
//void DeleteVolunteer(int volunteerId);
//void CreateVolunteer(BO.Volunteer volunteer);

