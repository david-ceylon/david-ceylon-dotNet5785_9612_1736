using DO;
using DalApi;
using Dal;
using System.Runtime.CompilerServices;//we add all using to the code (there is no written what to do about this)
namespace DalTest;
//TO DO : les try et catch sont attrape mais peut etre pas de la meilleur maniere 
//TO DO : verifier les input (mail, tel ...)
//TO DO : quelle fonctions doivent etre public et lesquels private ?
//TO DO : comment creer un assignment (comme c'est le cas actuellement ou en choisissant un call et un volunteer deja existant)
//TO DO : adresse / Latitude / longitude 


internal class Program
{
    static void Main(string[] args)
    {
        Program.MainMenu();
    }

    //private static IDal s_dal = new DalList();//stage 2 
    //static readonly IDal s_dal = new DalXml();//stage 3
    static readonly IDal s_dal = Factory.Get;//stage 4


    //private static ICall? s_dalCall = new CallImplementation(); //stage 1
    //private static IVolunteer? s_dalVolunteer = new VolunteerImplementation();//stage 1
    //private static IAssignment? s_dalAssignment = new AssignmentImplementation();//stage 1
    //private static IConfig? s_dalConfig = new ConfigImplementation();//stage 1

    public static void MainMenu() //The Main menu step 1 
    {
        Console.WriteLine("Welcome to the Emergency Call System");
        Console.WriteLine("Please select an option:");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Volunteer Menu");
        Console.WriteLine("2. Call Menu");
        Console.WriteLine("3. Assignment Menu");
        Console.WriteLine("4. Initialization");
        Console.WriteLine("5. Read all data");
        Console.WriteLine("6. Config Menu");
        Console.WriteLine("7. Reinitialization of the data");
        Console.WriteLine("Please enter your choice:");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice)
        {
            case 0:
                Exit();
                break;
            case 1:
                VolunteerMenu();
                break;
            case 2:
                CallMenu();
                break;
            case 3:
                AssignmentMenu();
                break;
            case 4:
                //Initialization.DO(s_dal);//stage 2 
                Initialization.DO();
                MainMenu();
                break;
            case 5:
                ReadAllData();
                break;
            case 6:
                ConfigMenu();
                break;
            case 7:
                Reinitialization();
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                MainMenu();
                break;
        }
    }

    public static void VolunteerMenu()//The Volunteer menu step 1
    {
        Console.WriteLine("Welcome to the volunteer menu");
        Console.WriteLine("Please select an option");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Create a new volunteer");
        Console.WriteLine("2. Read a volunteer by ID");
        Console.WriteLine("3. Read all volunteers");
        Console.WriteLine("4. Update a volunteer");
        Console.WriteLine("5. Delete a volunteer by ID");
        Console.WriteLine("6. Delete all volunteers");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice)
        {
            case 0:
                MainMenu();
                break;
            case 1:
                CreateVolunteer();
                break;
            case 2:
                ReadVolunteer();
                break;
            case 3:
                ReadAllVolunteers();
                break;
            case 4:
                UpdateVolunteer();
                break;
            case 5:
                DeleteVolunteer();
                break;
            case 6:
                DeleteAllVolunteers();
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                VolunteerMenu();
                break;

        }
    }

    public static void CallMenu()//The Call menu step 1
    {
        Console.WriteLine("Welcome to the call menu");
        Console.WriteLine("Please select an option");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Create a new call");
        Console.WriteLine("2. Read a call by ID");
        Console.WriteLine("3. Read all calls");
        Console.WriteLine("4. Update a call");
        Console.WriteLine("5. Delete a call by ID");
        Console.WriteLine("6. Delete all calls");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice)
        {
            case 0:
                MainMenu();
                break;
            case 1:
                CreateCall();
                break;
            case 2:
                ReadCall();
                break;
            case 3:
                ReadAllCalls();
                break;
            case 4:
                UpdateCall();
                break;
            case 5:
                DeleteCall();
                break;
            case 6:
                DeleteAllCalls();
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                CallMenu();
                break;

        }
    }

    public static void AssignmentMenu()//The Assignment menu step 1
    {
        Console.WriteLine("Welcome to the assignment menu");
        Console.WriteLine("Please select an option");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Create a new assignment");
        Console.WriteLine("2. Read an assignment by ID");
        Console.WriteLine("3. Read all assignments");
        Console.WriteLine("4. Update an assignment");
        Console.WriteLine("5. Delete an assignment by ID");
        Console.WriteLine("6. Delete all assignments");
        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice)) { Console.WriteLine("Invalid choice,Do again"); choice = 99; }
        switch (choice)
        {
            case 0:
                MainMenu();
                break;
            case 1:
                CreateAssignment();
                break;
            case 2:
                ReadAssignment();
                break;
            case 3:
                ReadAllAssignment();
                break;
            case 4:
                UpdateAssignment();
                break;
            case 5:
                DeleteAssignment();
                break;
            case 6:
                DeleteAllAssignments();
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                AssignmentMenu();
                break;

        }
    }
    
    public static void ConfigMenu() // The Config menu step 1
    {
        Console.WriteLine("Welcome to the configuration menu");
        Console.WriteLine("Please select an option");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Advance system clock per minute");
        Console.WriteLine("2. Advance system clock by an hour");
        Console.WriteLine("3. Advance system clock by a day");
        Console.WriteLine("4. Display current value of system clock");
        Console.WriteLine("5. Display current value of Risk Range");
        Console.WriteLine("6. Set a new value to system clock");
        Console.WriteLine("7. Set a new value to Risk Range");
        Console.WriteLine("8. Reset values for all configuration variables");

        int choice;
        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Invalid choice, please try again.");
            choice = 99;
        }

        switch (choice)
        {
            case 0:
                MainMenu();
                break;
            case 1:
                s_dal.Config.Clock = s_dal.Config.Clock.AddMinutes(1);
                Console.WriteLine(s_dal.Config.Clock);
                ConfigMenu();
                break;
            case 2:
                s_dal.Config.Clock = s_dal.Config.Clock.AddHours(1);
                Console.WriteLine(s_dal.Config.Clock);
                ConfigMenu();
                break;
            case 3:
                s_dal.Config.Clock = s_dal.Config.Clock.AddDays(1);
                Console.WriteLine(s_dal.Config.Clock);
                ConfigMenu();
                break;
            case 4:
                Console.WriteLine(s_dal.Config.Clock);
                ConfigMenu();
                break;
            case 5:
                Console.WriteLine(s_dal.Config.RiskRange);
                ConfigMenu();
                break;
            case 6:
                SetClock();
                ConfigMenu();
                break;
            case 7:
                SetRiskRange();
                ConfigMenu();
                break;
            case 8:
                s_dal.Config.Reset();
                ConfigMenu();
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                ConfigMenu();
                break;
        }
    }

    private static void SetClock()
    {
        while (true)
        {
            Console.WriteLine("Enter the date and time in the form -> \"year-month-day hour:minute\"");
            string time = Console.ReadLine();

            try
            {
                s_dal.Config.Clock = DateTime.Parse(time);
                Console.WriteLine("Clock updated to: " + s_dal.Config.Clock);
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid format. Please enter the date and time in the correct format.");
            }
        }
    }

    private static void SetRiskRange()
    {
        while (true)
        {
            Console.WriteLine("Enter Time range in the form -> day.hour:minute:second");
            string risk = Console.ReadLine();

            try
            {
                s_dal.Config.RiskRange = TimeSpan.Parse(risk);
                Console.WriteLine("Risk Range updated to: " + s_dal.Config.RiskRange);
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid format. Please enter the time range in the correct format.");
            }
        }
    }

    public static void Exit() //finish the program
    {
        Console.WriteLine("Goodbye!");
        Environment.Exit(0);
    }

    public static void CreateVolunteer()//create a new volunteer and implement it in the data
    {
        try { 
            Volunteer tempVolunteer = inputVolunteer();         //create a temp volunteer
            s_dal.Volunteer.Create(tempVolunteer);               //try to put him in the date 
            Console.WriteLine("Volunteer created successfully!");  
            Console.WriteLine(s_dal.Volunteer.Read(tempVolunteer.id));//print the new volunteer
        } 
        catch (DalAlreadyExistsException ex) 
        { 
            Console.WriteLine($"DalAlreadyExistsException : {ex.Message}");
        }

        VolunteerMenu();//back to volunteer menu
    }

    private static Volunteer inputVolunteer()//secondary fonction to take input for create/update a volunteer
    {
        //ask the user for input for a new volunteer
        //in case of incorrect input, ask again
        try
        {
            
            Console.WriteLine("Please enter the volunteer's ID:");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the volunteer's name:");
            string name = Console.ReadLine();

            Console.WriteLine("Please enter the volunteer's phone number:");
            string phoneNumber = Console.ReadLine();

            Console.WriteLine("Please enter the volunteer's email:");
            string email = Console.ReadLine();

            Console.WriteLine("Please enter the volunteer's role (0 for volunteer, 1 for manager):");
            Role role = (Role)int.Parse(Console.ReadLine());

            Console.WriteLine("Is the volunteer active? (true/false):");
            bool active = bool.Parse(Console.ReadLine());

            Console.WriteLine("Do you want to enter a password? (true/false):");
            bool passwordBool = bool.Parse(Console.ReadLine());
            string? password;
            if (passwordBool == true)
            {
                Console.WriteLine("Please enter the volunteer's password:");
                password = Console.ReadLine();
            }
            else
            {
                password = null;
            }

            Console.WriteLine("Do you want to enter your adress ? (true/false):");
            bool adressBool = bool.Parse(Console.ReadLine());
            string? address;
            double? latitude;
            double? longitude;
            if (adressBool == true)
            {
                Console.WriteLine("Please enter the volunteer's address:");
                address = Console.ReadLine(); Console.WriteLine("Please enter the volunteer's latitude:");
                latitude = double.Parse(Console.ReadLine());
                Console.WriteLine("Please enter the volunteer's longitude:");
                longitude = double.Parse(Console.ReadLine());
            }
            else
            {
                address = null;
                latitude = null;
                longitude = null;
            }

            Console.WriteLine("Do you want to fixe a maximum distance to receive a call ? (true/false):");
            bool maximumDistanceBool = bool.Parse(Console.ReadLine());
            double? maximumDistanceToReceiveCall;
            TypeOfDistance typeOfDistance;
            if (maximumDistanceBool == true)
            {
                Console.WriteLine("Please enter the volunteer's maximum distance to receive a call:");
                maximumDistanceToReceiveCall = double.Parse(Console.ReadLine());

                Console.WriteLine("Please enter the type of distance (0 for Aerial, 1 for walking, 2 for driving):");
                typeOfDistance = (TypeOfDistance)int.Parse(Console.ReadLine());
            }
            else
            {
                maximumDistanceToReceiveCall = null;
                typeOfDistance = 0;// Aerial
            }


            return new Volunteer(id, name, phoneNumber, email, role, active, password, address, latitude, longitude, maximumDistanceToReceiveCall, typeOfDistance);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Input format is incorrect: {ex.Message},Please do it again");
            return inputVolunteer();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message},Please do it again");
            return inputVolunteer();
        }
    }

    public static void ReadVolunteer()//done
    {

        int id;
        while (true)//to verify corectness of the input
        {
            Console.WriteLine("Please enter the volunteer's ID:");
            if (int.TryParse(Console.ReadLine(), out id))         //check if the input is corect 
            {//on peut ici rajouter des conditions pour verifier que l'id est au bon format
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer ID.");
            }
        }
        
        Volunteer? volunteer = s_dal.Volunteer.Read(id);
        if (volunteer is not null)
        {
            Console.WriteLine(volunteer);
        }
        else
        {
            Console.WriteLine("Volunteer not found.");
        }
        VolunteerMenu();
    }

    public static void ReadAllVolunteers()//print all data from volunteer
    {
        {
            IEnumerable<Volunteer> volunteers = s_dal.Volunteer.ReadAll();
            foreach (var volunteer in volunteers)
            {
                Console.WriteLine(volunteer);
            }
            VolunteerMenu();
        }
    }

    public static void UpdateVolunteer()//update a old volunteer
    {
        //this function create a new temp volunteer by the fonction inputVolunteer 
        //and if this temp has same id that a volunteer the 'new' volunteer
        //remplace the old one 
        //if there is no one with same id the error message is outputed
        
        try 
        {
            s_dal.Volunteer.Update(inputVolunteer()); 
        }
        catch (DalDoesNotExistException ex)
        {
            Console.WriteLine($"DalDoesNotExistException : {ex.Message}");
        }

        VolunteerMenu();//back to volunteer menu
    }

    public static void DeleteVolunteer()//delete a volunteer
    {
        int id;
        while (true)
        {
            Console.WriteLine("Please enter the volunteer's ID:");
            if (int.TryParse(Console.ReadLine(), out id))//check validity of the input
            {//on peut ici rajouter des conditions pour verifier que l'id est au bon format
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer ID.");
                //return to take a new input
            }
        }
        try { s_dal.Volunteer.Delete(id);//trying to delete the volunteer
            Console.WriteLine("volunteer deleted successfully!");
        }
        catch (DalDoesNotExistException ex) //there is no one with the same id
        {
            Console.WriteLine($"DalDoesNotExistException : {ex.Message}");
        }
        VolunteerMenu();
    }

    public static void DeleteAllVolunteers()//delete all volunteer
    {
        s_dal.Volunteer.DeleteAll(); 
        Console.WriteLine("All volunteers deleted successfully!");
        VolunteerMenu();
    }

    public static void CreateCall()//create a new Call and implement it in the data
    {
        Call tempCall = inputCall();                    //create a temp call by fonction inputCall
        s_dal.Call.Create(tempCall);                     //cette etape n'est pas cense envoyer d'erreur
        Console.WriteLine("Call created successfully!");
        Console.WriteLine(s_dal.Call.Read(tempCall.id));
        CallMenu();
    }

    private static Call inputCall()//secondary founction to take input for create/update a volunteer
    {
        //ask the user for input for a new call
        //in case of incorrect input, ask again
        try
        {
            Console.WriteLine("Please enter the call's ID: (if this a new volunteer enter 0 the code will give you a new id)");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the call's type (0 for Preparing, 1 for Transporting):");
            CallType callType = (CallType)int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the call's address:");
            string address = Console.ReadLine();

            Console.WriteLine("Please enter the call's latitude:");
            double latitude = double.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the call's longitude:");
            double longitude = double.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the call's start time in the form -> \"year-month-day hour:minute\":");
            DateTime startTime = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Do you want to enter a description? (true/false):");
            bool descriptionBool = bool.Parse(Console.ReadLine());
            string? description;
            if (descriptionBool == true)
            {
                Console.WriteLine("Please enter the call's description:");
                description = Console.ReadLine();
            }
            else { description = null; }

            Console.WriteLine("Do you want to enter a max time? (true/false):");
            bool maxTimeBool = bool.Parse(Console.ReadLine());
            DateTime? maxTime;
            if (maxTimeBool == true)
            {
                Console.WriteLine("Please enter the call's max time:");
                maxTime = DateTime.Parse(Console.ReadLine());
            }
            else { maxTime = null; }

            return new Call(id, callType, address, latitude, longitude, startTime, description, maxTime);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Input format is incorrect : {ex.Message},Please do it again");
            return inputCall();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message},Please do it again");
            return inputCall();
        }
    }

    public static void ReadCall()//output a call by his id
    {
        while(true) {//verify the input 
            Console.WriteLine("Please enter the call's ID:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Call? call = s_dal.Call.Read(id);
                if (call is not null)
                {
                    Console.WriteLine(call);
                }
                else
                {
                    Console.WriteLine("Call not found.");
                }
                CallMenu();
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer ID.");
            }
        }
    }

    public static void ReadAllCalls()//read all call
    {
        IEnumerable<Call> calls = s_dal.Call.ReadAll(); 
        foreach (var call in calls)
        {
            Console.WriteLine(call);
        }
        CallMenu();
    }

    public static void UpdateCall()//update a call by create a new temp call and replace the old one
    {
        try
        {
            Call tempCall = inputCall();
            s_dal.Call.Update(tempCall);
            Console.WriteLine("Call updated successfully!");
            Console.WriteLine(s_dal.Call.Read(tempCall.id));
        } 
        catch (DalDoesNotExistException ex)  //no call was found with this id
        {
            Console.WriteLine($"DalDoesNotExistException : {ex.Message}"); 
        }

        CallMenu();
    }

    public static void DeleteCall()//delete a call by his id
    {
        while (true) {//verify the input
            Console.WriteLine("Please enter the call's ID:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    s_dal.Call.Delete(id);
                    Console.WriteLine("Call deleted successfully!");
                }
                catch (DalDoesNotExistException ex) //no call was found with this id
                { 
                    Console.WriteLine($"DalDoesNotExistException : {ex.Message}"); 
                }
                CallMenu();
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer ID.");
            }
        }
    }

    public static void DeleteAllCalls()//delete all call
    {
        s_dal.Call.DeleteAll(); //n'est pas cense buger
        Console.WriteLine("All calls deleted successfully!");
        CallMenu();
    }

    public static void CreateAssignment()//create a new assignment and implement it in the data
    {
        Assignment tempAssignment = inputAssignment();
        s_dal.Assignment.Create(tempAssignment);
        Console.WriteLine("Assignment created successfully!");
        Console.WriteLine(s_dal.Assignment.Read(tempAssignment.id));
        AssignmentMenu();
    }

    private static Assignment inputAssignment()//secondary fonction to take input for create/update a volunteer
    {
        //ask the user for input for a new assignment
        //in case of incorrect input,ask again
        try
        {
            Console.WriteLine("Please enter the assignment's ID: (if this a new assignment please enter 0 and the code give you a new id");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the assignment's call ID:");
            int callId = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the assignment's volunteer ID:");
            int volunteerId = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter the assignment's start treatment in the form -> \"year-month-day hour:minute\":");
            DateTime startTreatment = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Do you want to enter a time to finish treatment? (true/false):");
            bool finishTreatmentBool = bool.Parse(Console.ReadLine());
            DateTime? finishTreatment;
            if (finishTreatmentBool == true)
            {
                Console.WriteLine("Please enter the assignment's finish treatment:");
                finishTreatment = DateTime.Parse(Console.ReadLine());
            }
            else { finishTreatment = null; }

            Console.WriteLine("Do you want to enter a finish type? (true/false):");
            bool finishTypeBool = bool.Parse(Console.ReadLine());
            FinishType? finishType;
            if (finishTypeBool == true)
            {
                Console.WriteLine("Please choice the new finishType (0 to Treated, 1 to selfCancellation, 2 to managerCancellation, 3 to expired)");
                finishType = (FinishType)int.Parse(Console.ReadLine());
            }
            else { finishType = null; }
            return new Assignment(id, callId, volunteerId, startTreatment, finishTreatment, finishType);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Input format is incorrect: {ex.Message},Please do it again");
            return inputAssignment();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message},Please do it again");
            return inputAssignment();
        }
    }

    public static void ReadAssignment()//read a assignment by his id
    {
        while (true) {//verify the input
            Console.WriteLine("Please enter the assignment's ID:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Assignment? assignment = s_dal.Assignment.Read(id);
                if (assignment is not null)
                {
                    Console.WriteLine(assignment);
                }
                else
                {
                    Console.WriteLine("Assignment not found.");
                }
                AssignmentMenu();
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer ID.");
            }
        }
    }

    public static void ReadAllAssignment()//read all assignment
    {
        IEnumerable<Assignment> assignments = s_dal.Assignment.ReadAll(); 
        foreach (var assignement in assignments)
        {
            Console.WriteLine(assignement);
        }
        AssignmentMenu();

    }

    public static void UpdateAssignment()//update a assignment by create a new temp assignment and replace the old one
    {
            Assignment tempAssignment = inputAssignment();
        try
        {
            s_dal.Assignment.Update(tempAssignment);
            Console.WriteLine("Assignment updated successfully!");
            Console.WriteLine(s_dal.Assignment.Read(tempAssignment.id));
        }
        catch (DalDoesNotExistException ex) //no assignment was found with this id
        {
            Console.WriteLine($"DalDoesNotExistException : {ex.Message}");
        } 
        AssignmentMenu();
    }

    public static void DeleteAssignment()//delete a assignment by his id
    {
        while (true)//verify the input
        {
            Console.WriteLine("Please enter the assignment's ID:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    s_dal.Assignment.Delete(id);
                    Console.WriteLine("Assignment deleted successfully!");
                }
                catch (DalDoesNotExistException ex) //no assignment was found with this id
                { 
                    Console.WriteLine($"DalDoesNotExistException : {ex.Message}"); 
                }
                AssignmentMenu();
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer ID.");
            }
        }
    }

    public static void DeleteAllAssignments()//delete all assignment
    {
        s_dal.Assignment.DeleteAll(); 
        Console.WriteLine("All assignments deleted successfully!");
        AssignmentMenu();
    }

    public static void ReadAllData()//read all data from all the data
    {
        //on ne peut pas apeler readall de chacun car ca renverait au mauvais menu a la fin
        Console.WriteLine("Volunteers:");
        IEnumerable<Volunteer> volunteers = s_dal.Volunteer.ReadAll();
        foreach (var volunteer in volunteers)
        {
            Console.WriteLine(volunteer);
        }

        Console.WriteLine("Calls:");
        IEnumerable<Call> calls = s_dal.Call.ReadAll();
        foreach (var call in calls)
        {
            Console.WriteLine(call);
        }

        Console.WriteLine("Assignments:");
        IEnumerable<Assignment> assignments = s_dal.Assignment.ReadAll();
        foreach (var assignment in assignments)
        {
            Console.WriteLine(assignment);
        }

        MainMenu();
    }

    public static void Reinitialization()//delete all data
    {
        s_dal.ResetDB();
        //s_dal.Volunteer.DeleteAll();//satge 1
        //s_dal.Call.DeleteAll();//stage 1 
        //s_dal.Assignment.DeleteAll();//stage 1
        //s_dal.Config.Reset(); //stage 1
        MainMenu();
    }

}


/*
 
example of running
 
Welcome to the Emergency Call System
Please select an option:
0. Exit
1. Volunteer Menu
2. Call Menu
3. Assignment Menu
4. Initialization
5. Read all data
6. Config Menu
7. Reinitialization of the data
Please enter your choice:
1
Welcome to the volunteer menu
Please select an option
0. Exit
1. Create a new volunteer
2. Read a volunteer by ID
3. Read all volunteers
4. Update a volunteer
5. Delete a volunteer by ID
6. Delete all volunteers
1
Please enter the volunteer's ID:
329969612
Please enter the volunteer's name:
aviel oiknine
Please enter the volunteer's phone number:
0587868726
Please enter the volunteer's email:
moi@gmail.com
Please enter the volunteer's role (0 for volunteer, 1 for manager):
0
Is the volunteer active? (true/false):
true
Do you want to enter a password? (true/false):
false
Do you want to enter your adress ? (true/false):
false
Do you want to fixe a maximum distance to receive a call ? (true/false):
false
Volunteer created successfully!
Volunteer { id = 329969612, fullName = aviel oiknine, phoneNumber = 587868726, email = moi@gmail.com, role = volunteer, active = True, passWord = , address = , latitude = , longitude = , maximumDistanceToReceiveCall = , typeOfDistance = Aerial }
Welcome to the volunteer menu
Please select an option
0. Exit
1. Create a new volunteer
2. Read a volunteer by ID
3. Read all volunteers
4. Update a volunteer
5. Delete a volunteer by ID
6. Delete all volunteers
0
Welcome to the Emergency Call System
Please select an option:
0. Exit
1. Volunteer Menu
2. Call Menu
3. Assignment Menu
4. Initialization
5. Read all data
6. Config Menu
7. Reinitialization of the data
Please enter your choice:
6
Welcome to the configuration menu
Please select an option
0. Exit
1. Advance system clock per minute
2. Advance system clock by an hour
3. Advance system clock by a day
4. Display current value of system clock
5. Set a new value to system clock
6. Set a new value to Risk Range
7. Display current value of Risk Range
8. Reset values for all configuration variables
5
Enter the date and time in the form -> year-month-day hour:minute
2000 - 01 - 10 08:10
10/01/2000 08:10:00
Welcome to the configuration menu
Please select an option
0. Exit
1. Advance system clock per minute
2. Advance system clock by an hour
3. Advance system clock by a day
4. Display current value of system clock
5. Set a new value to system clock
6. Set a new value to Risk Range
7. Display current value of Risk Range
8. Reset values for all configuration variables
3
11/01/2000 08:10:00
Welcome to the configuration menu
Please select an option
0. Exit
1. Advance system clock per minute
2. Advance system clock by an hour
3. Advance system clock by a day
4. Display current value of system clock
5. Set a new value to system clock
6. Set a new value to Risk Range
7. Display current value of Risk Range
8. Reset values for all configuration variables
2
11/01/2000 09:10:00
Welcome to the configuration menu
Please select an option
0. Exit
1. Advance system clock per minute
2. Advance system clock by an hour
3. Advance system clock by a day
4. Display current value of system clock
5. Set a new value to system clock
6. Set a new value to Risk Range
7. Display current value of Risk Range
8. Reset values for all configuration variables
3
12/01/2000 09:10:00
Welcome to the configuration menu
Please select an option
0. Exit
1. Advance system clock per minute
2. Advance system clock by an hour
3. Advance system clock by a day
4. Display current value of system clock
5. Set a new value to system clock
6. Set a new value to Risk Range
7. Display current value of Risk Range
8. Reset values for all configuration variables
1
12/01/2000 09:11:00
Welcome to the configuration menu
Please select an option
0. Exit
1. Advance system clock per minute
2. Advance system clock by an hour
3. Advance system clock by a day
4. Display current value of system clock
5. Set a new value to system clock
6. Set a new value to Risk Range
7. Display current value of Risk Range
8. Reset values for all configuration variables
0
Welcome to the Emergency Call System
Please select an option:
0. Exit
1. Volunteer Menu
2. Call Menu
3. Assignment Menu
4. Initialization
5. Read all data
6. Config Menu
7. Reinitialization of the data
Please enter your choice:
0
Goodbye!

C:\Users\aviel\source\repos\dotNet5785_9612_1736\bin\DalTest.exe (process 46272) exited with code 0 (0x0).
To automatically close the console when debugging stops, enable Tools->Options->Debugging->Automatically close the console when debugging stops.
Press any key to close this window . . .

 */