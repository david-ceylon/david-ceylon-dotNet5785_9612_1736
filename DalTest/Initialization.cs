namespace DalTest;
using DalApi;
using DO;
using System.Net;
using System.Runtime.CompilerServices;
using static DalTest.Initialization;

public static class Initialization
{
    private static IDal? s_dal;//satge 2

    public class Adresse
    {
        
        public string address;
        public double latitude;
        public double longitude;
        //public Adresse(string inputAdresse, double inputLatitude, double inputLongitude)
        //{
        //    adresse=inputAdresse;
        //    latitude=inputLatitude;
        //    longitude=inputLongitude;
        //}
    };
    private static List<Adresse> addresses = new List<Adresse> {
            new Adresse { address = "1 Rothschild Blvd, Tel Aviv", latitude = 32.0631703, longitude = 34.768982 },
            new Adresse { address ="2 Herzl St, Tel Aviv",latitude = 32.0633922,longitude = 34.7697593 },
            new Adresse { address ="3 Dizengoff St, Tel Aviv",latitude = 32.0734225,longitude = 34.7814586 },
            new Adresse { address ="4 Ibn Gabirol St, Tel Aviv",latitude = 32.0717615,longitude = 34.7820896 },
            new Adresse { address ="5 Allenby St, Tel Aviv",latitude = 32.0735939,longitude = 34.76603619999999 },
            new Adresse { address ="6 King George St, Tel Aviv",latitude = 32.0704183,longitude = 34.7718028 },
            new Adresse { address ="7 Bialik St, Tel Aviv",latitude = 32.0715423,longitude = 34.7703603 },
            new Adresse { address ="8 Arlozorov St, Tel Aviv",latitude = 32.0873984,longitude = 34.7723687 },
            new Adresse { address ="9 Weizmann St, Tel Aviv",latitude = 32.0802249,longitude = 34.7883626 },
            new Adresse { address ="10 Ben Yehuda St, Tel Aviv",latitude = 32.0739258,longitude = 34.7682914 },
            new Adresse { address ="11 Jabotinsky St, Tel Aviv",latitude = 32.0830401,longitude = 34.80409 },
            new Adresse { address ="12 Frishman St, Tel Aviv",latitude = 32.0798398,longitude = 34.7690116 },
            new Adresse { address ="13 Gordon St, Tel Aviv",latitude = 32.0825388,longitude = 34.7703981 },
            new Adresse { address ="14 Bugrashov St, Tel Aviv",latitude = 32.0772699,longitude = 34.7689816 },
            new Adresse { address ="15 Nordau Blvd, Tel Aviv",latitude = 32.0927534,longitude = 34.7744044 },
            new Adresse { address ="16 Yehuda Halevi St, Tel Aviv",latitude = 32.0613787,longitude = 34.7694713 },
            new Adresse { address ="17 HaYarkon St, Tel Aviv",latitude = 32.0698224,longitude = 34.7646106 },
            new Adresse { address ="18 Basel St, Tel Aviv",latitude = 32.0899969,longitude = 34.7771691 },
            new Adresse { address ="19 Dizengoff Square, Tel Aviv",latitude = 32.0741198,longitude = 34.7785973 },
            new Adresse { address ="20 Rabin Square, Tel Aviv",latitude = 32.0804846,longitude = 34.7806198 },
            new Adresse { address ="21 H    aShalom Rd, Tel Aviv",latitude = 32.0706793,longitude = 34.8007315 },
            new Adresse { address ="22 Begin Rd, Tel Aviv",latitude = 32.0608593,longitude = 34.7773972 },
            new Adresse { address ="23 Kaplan St, Tel Aviv",latitude = 32.0740448,longitude = 34.7867818 },
            new Adresse { address ="24 Menachem Begin Blvd, Tel Aviv",latitude = 32.027603,longitude = 34.85516399999999 },
            new Adresse { address ="25 HaMasger St, Tel Aviv",latitude = 32.0638324,longitude = 34.7854526 },
            new Adresse { address ="26 HaRakevet St, Tel Aviv",latitude = 32.0627503,longitude = 34.7795619 },
            new Adresse { address ="27 HaArba'a St, Tel Aviv",latitude = 32.0703327,longitude = 34.7878041 },
            new Adresse { address ="28 Yigal Alon St, Tel Aviv",latitude = 32.0554939,longitude = 34.7918615 },
            new Adresse { address ="29 HaShalom St, Tel Aviv",latitude = 32.1428306,longitude = 34.8296602 },
            new Adresse { address ="30 HaYarkon Park, Tel Aviv",latitude = 32.0713978,longitude = 34.765375 },
            new Adresse { address ="31 HaTayasim Blvd, Tel Aviv",latitude = 32.0574535,longitude = 34.8046178 },
            new Adresse { address ="32 HaAliya St, Tel Aviv",latitude = 32.0583248,longitude = 34.7732513 },
            new Adresse { address ="33 HaMered St, Tel Aviv",latitude = 32.0649855,longitude = 34.7642143 },
            new Adresse { address ="34 HaKovshim St, Tel Aviv",latitude = 32.0698847,longitude = 34.7663401 },
            new Adresse { address ="35 HaRav Kook St, Tel Aviv",latitude = 32.0708017,longitude = 34.7682634 },
            new Adresse { address ="36 HaYarkon St, Tel Aviv",latitude = 32.0718045,longitude = 34.7655703 },
            new Adresse { address ="37 HaNevi'im St, Jerusalem",latitude = 31.7836055,longitude = 35.2213712 },
            new Adresse { address ="38 Jaffa St, Jerusalem",latitude = 31.7817121,longitude = 35.220315 },
            new Adresse { address ="39 King David St, Jerusalem",latitude = 31.772694,longitude = 35.2227556 },
            new Adresse { address ="40 Ben Yehuda St, Jerusalem",latitude = 31.78094919999999,longitude = 35.2145696 },
            new Adresse { address ="41 Agron St, Jerusalem",latitude = 31.7776993,longitude = 35.2217815 },
            new Adresse { address ="42 Emek Refaim St, Jerusalem",latitude = 31.7629603,longitude = 35.2185665 },
            new Adresse { address ="43 HaPalmach St, Jerusalem",latitude = 31.7656465,longitude = 35.2086855 },
            new Adresse { address ="44 HaNasi St, Jerusalem",latitude = 31.7706183,longitude = 35.2147285 },
            new Adresse { address ="45 HaRav Kook St, Jerusalem",latitude = 31.7835879,longitude = 35.2208052 },
            new Adresse { address ="46 HaNevi'im St, Jerusalem",latitude = 31.7837638,longitude = 35.2220547 },
            new Adresse { address ="47 HaTayasim Blvd, Jerusalem",latitude = 31.7641631,longitude = 35.206771 },
            new Adresse { address ="48 HaAliya St, Jerusalem",latitude = 31.7839299,longitude = 35.2036208 },
            new Adresse { address ="49 HaMered St, Jerusalem",latitude = 31.78601939999999,longitude = 35.2045653 },
            new Adresse { address ="50 HaKovshim St, Jerusalem",latitude = 31.768319,longitude = 35.21371 },
            new Adresse { address = "51 HaYarkon St, Tel Aviv", latitude = 32.0746384, longitude = 34.7660942 },
            new Adresse { address = "52 Dizengoff St, Tel Aviv", latitude = 32.0754293, longitude = 34.7753744 },
            new Adresse { address = "53 Ibn Gabirol St, Tel Aviv", latitude = 32.0773467, longitude = 34.7811465 },
            new Adresse { address = "54 Allenby St, Tel Aviv", latitude = 32.0707348, longitude = 34.7697016 },
            new Adresse { address = "55 King George St, Tel Aviv", latitude = 32.0745908, longitude = 34.7755957 },
            new Adresse { address = "56 Bialik St, Tel Aviv", latitude = 32.073279, longitude = 34.770982 },
            new Adresse { address = "57 Arlozorov St, Tel Aviv", latitude = 32.086102, longitude = 34.7785929 },
            new Adresse { address = "58 Weizmann St, Tel Aviv", latitude = 32.0897469, longitude = 34.7906355 },
            new Adresse { address = "59 Ben Yehuda St, Tel Aviv", latitude = 32.0794608, longitude = 34.7691162 },
            new Adresse { address = "60 Jabotinsky St, Tel Aviv", latitude = 32.0914046, longitude = 34.8285685 },
            new Adresse { address = "61 Frishman St, Tel Aviv", latitude = 32.0797505, longitude = 34.7769235 },
            new Adresse { address = "62 Gordon St, Tel Aviv", latitude = 32.0811979, longitude = 34.7764554 },
            new Adresse { address = "63 Bugrashov St, Tel Aviv", latitude = 32.075427, longitude = 34.7730205 },
            new Adresse { address = "64 Nordau Blvd, Tel Aviv", latitude = 32.0919741, longitude = 34.7791487 },
            new Adresse { address = "65 Yehuda Halevi St, Tel Aviv", latitude = 32.0636049, longitude = 34.7757823 },
            new Adresse { address = "66 HaYarkon St, Tel Aviv", latitude = 32.0757219, longitude = 34.7668008 },
        };
    private static List<int> idNumbers = new List<int>
{
    234567893, 234567894, 234567895, 234567896, 234567897, 234567898, 234567899, 234567900, 234567901, 234567902,
    234567903, 234567904, 234567905, 234567906, 234567907, 234567908, 234567909, 234567910, 234567911, 234567912,
    234567913, 234567914, 234567915, 234567916, 234567917, 234567918, 234567919, 234567920, 234567921, 234567922,
    234567923, 234567924, 234567925, 234567926, 234567927, 234567928, 234567929, 234567930, 234567931, 234567932,
    234567933, 234567934, 234567935, 234567936, 234567937, 234567938, 234567939, 234567940, 234567941, 234567942,
    345678904, 345678905, 345678906, 345678907, 345678908, 345678909, 345678910, 345678911, 345678912, 345678913,
    345678914, 345678915, 345678916, 345678917, 345678918, 345678919, 345678920, 345678921, 345678922, 345678923,
    345678924, 345678925, 345678926, 345678927, 345678928, 345678929, 345678930, 345678931, 345678932, 345678933,
    345678934, 345678935, 345678936, 345678937, 345678938, 345678939, 345678940, 345678941, 345678942, 345678943,
    456789015, 456789016, 456789017, 456789018, 456789019, 456789020, 456789021, 456789022, 456789023, 456789024
};//verifier la validite 
    private static List<string> names = new List<string>
        {
            "David Cohen",
            "Yael Levy",
            "Moshe Mizrahi",
            "Avraham Peretz",
            "Noa Ben-David",
            "Elior Shmuel",
            "Tamar Azulai",
            "Itay Harari",
            "Rivka Malka",
            "Yonatan Goldberg",
            "Sara Gabbay",
            "Eitan Dayan",
            "Hila Sasson",
            "Shira Elbaz",
            "Oren Amir",
            "Nadav Halevi"
        };
    private static List<string> phoneNumbers = new List<string>
{
    "0581234567", "0582345678", "0583456789", "0584567890", "0585678901", "0586789012", "0587890123", "0588901234", "0589012345", "0580123456",
"0581123456", "0582123456", "0583123456", "0584123456", "0585123456", "0586123456", "0587123456", "0588123456", "0589123456", "0580223456",
"0581223456", "0582223456", "0583223456", "0584223456", "0585223456", "0586223456", "0587223456", "0588223456", "0589223456", "0580323456",
"0581323456", "0582323456", "0583323456", "0584323456", "0585323456", "0586323456", "0587323456", "0588323456", "0589323456", "0580423456",
"0581423456", "0582423456", "0583423456", "0584423456", "0585423456", "0586423456", "0587423456", "0588423456", "0589423456", "0580523456",
"0581523456", "0582523456", "0583523456", "0584523456", "0585523456", "0586523456", "0587523456", "0588523456", "0589523456", "0580623456",
"0581623456", "0582623456", "0583623456", "0584623456", "0585623456", "0586623456", "0587623456", "0588623456", "0589623456", "0580723456",
"0581723456", "0582723456", "0583723456", "0584723456", "0585723456", "0586723456", "0587723456", "0588723456", "0589723456", "0580823456",
"0581823456", "0582823456", "0583823456", "0584823456", "0585823456", "0586823456", "0587823456", "0588823456", "0589823456", "0580923456",
"0581923456", "0582923456", "0583923456", "0584923456", "0585923456", "0586923456", "0587923456", "0588923456", "0589923456", "0581023456"

};


    //// static
    //private static IConfig? s_dalConfig;//stage 1
    //private static IVolunteer? s_dalVolunteer;//stage 1
    //private static ICall? s_dalCall;//stage 1
    //private static IAssignment? s_dalAssignment;//stage 1

    //the data was generate by chatbot
    private static void createVolunteers()
    {
        Random random = new Random();
        List<Volunteer> volunteersList = new List<Volunteer>();
        for (int i = 0; i < 16; i++) // Add 16 volunteers
        {
            int id = idNumbers[i];
            string fullName = names[i];
            string phoneNumber = phoneNumbers[i];
            string email = $"volunteer{id}@gmail.com";
            Role role=new Role();
            if (i == 0)
                role = Role.manager;
            else
                role = Role.volunteer;
            bool active = true;
            string? passWord = $"Password{id}";
            string? address = addresses[i].address;
            double? latitude = addresses[i].latitude;
            double? longitude = addresses[i].longitude;
            double? maximumDistanceToReceiveCall = random.NextDouble()*40+10; // Random distance
            TypeOfDistance typeOfDistance = TypeOfDistance.Aerial; // Random TypeOfDistance
           
            Volunteer volunteer = new Volunteer(
                id,
                fullName,
                phoneNumber,
                email,
                role,
                active,
                passWord,
                address,
                latitude,
                longitude,
                maximumDistanceToReceiveCall,
                typeOfDistance 
            );

            volunteersList.Add(volunteer);
        }

        // Assuming s_dalVolunteer is initialized and has a Create method
        if (s_dal != null)
        {
            foreach (var volunteer in volunteersList)
            {
                s_dal.Volunteer.Create(volunteer);
            }
        }
    }

    private static void createCalls()
    {
        Random random = new Random();
        List<Call> callsList = new List<Call>();

        for (int i = 0; i < 50; i++) // Add 50 calls
        {
            int id = 0;//this id will be changed by Create founction in ImplementationCall
            CallType callType = (CallType)random.Next(1, 9); // Random CallType
            string address = addresses[i+16].address;
            double latitude = addresses[i + 16].latitude;
            double longitude = addresses[i + 16].longitude;
            DateTime startTime = s_dal.Config.Clock.AddMinutes(-random.Next(5000, 10000)); // Random start time in the past
            string? description = $"I need medocs";
            DateTime? maxTime = new ();
            if (i <= 15)
                maxTime = s_dal.Config.Clock.AddMinutes(-random.Next(1000,3000)); 
            else
                maxTime = s_dal.Config.Clock.AddMinutes(random.Next(5000, 10000));
            
            Call call = new Call(
                id,
                callType,
                address,
                latitude,
                longitude,
                startTime,
                description,
                maxTime
            );

            callsList.Add(call);
        }

        // Assuming s_dalCall is initialized and has a Create method
        if (s_dal != null)
        {
            foreach (var call in callsList)
            {
                s_dal.Call.Create(call);
            }
        }

    }
    public static void createAssignments()
    {
        List<Call> allCallsList = s_dal.Call.ReadAll().ToList();
        List<Volunteer> allVolunteersList = s_dal.Volunteer.ReadAll().ToList();
       Random random = new Random();
        List<Assignment> assignmentsList = new List<Assignment>();

        for (int i = 0; i < 50; i++) // Add 50 assignments
        {
            int id = 0;//this id will be changed by Create founction in ImplementationAssignment
            int callId , volunteerId;
            DateTime startTreatment;
            DateTime? finishTreatment;
            FinishType? finishType;

            if (i <= 13) //[0-13]
            {
                callId = allCallsList[i].id; //[0-13] those call are been taken by vol=unteers and canceled by manager or volunteer
                volunteerId = allVolunteersList[i].id;//[0-13]
                startTreatment = allCallsList[i].startTime.AddMinutes(random.Next(100, 500));//clock -4500mn au plus tard 
                finishTreatment = startTreatment.AddMinutes(random.Next(100, 500));//clock -4000 mn au plus tard
                if (i % 2 == 0)
                    finishType = FinishType.managerCancellation;
                else
                    finishType = FinishType.selfCancellation;
            }
            else if (i <= 23) //[14-23]
            {
                callId = allCallsList[i-12].id; //[2-11] those call are been taken by volunteers and expired
                volunteerId = allVolunteersList[i-14].id; //[0-9]
                startTreatment = s_dal.Config.Clock.AddMinutes(-random.Next(3300,3600)); //[-3.6,-3.3]
                finishTreatment = allCallsList[i-12].maxTime;
                finishType = FinishType.expired; //ces call expire en clock -1000mn 
            }
            else if (i <= 27) //[24-27]
            {
                callId = allCallsList[i+22].id; //[46-49]
                volunteerId = allVolunteersList[i-14].id;//[10-13]
                startTreatment = s_dal.Config.Clock.AddMinutes(-random.Next(3300, 3600)); //[-3.6,-3.3]
                finishTreatment = startTreatment.AddMinutes(random.Next(100, 500));//[-3.2,-2.8]
                finishType = FinishType.Treated;
            }
            else if (i<= 41) //[28-41]
            {
                callId = allCallsList[i - 12].id; //[16-29]
                volunteerId = allVolunteersList[i - 28].id;//[0-13]
                startTreatment = s_dal.Config.Clock.AddMinutes(-random.Next(400,500)); //[-0.5,-0.4]
                finishTreatment = startTreatment.AddMinutes(random.Next(100, 200));//[-0.3,-0.2]
                finishType = FinishType.Treated;
            }
            else //[42-49]
            {
                callId = allCallsList[i - 10].id; //[32-39]
                volunteerId = allVolunteersList[i - 41].id;//[0-7]
                startTreatment = s_dal.Config.Clock.AddMinutes(-random.Next(50,100)); //[-0.1,-0.05]
                finishTreatment = null;
                finishType = null;
            }

            Assignment assignment = new Assignment(
                id,
                callId,
                volunteerId,
                startTreatment,
                finishTreatment,
                finishType
            );

            assignmentsList.Add(assignment);
        }

        // Assuming s_dalAssignment is initialized and has a Create method
        if (s_dal != null)
        {
            foreach (var assignment in assignmentsList)
            {
                s_dal.Assignment.Create(assignment);
            }
        }
    }

    //pas compris a quoi sert cette founction et ce qu'elle recoit en parametre ?
    //public static void DO (IDal dal)//stage 2 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static void DO()//stage 4
    {
        ////on verifie que les parametres ne sont pas null (je pense)
        ///
        //s_dal = dal ?? throw new NullReferenceException("DAL object can not be null!"); //stage 2
        s_dal = DalApi.Factory.Get;

        //s_dalConfig = dalconfig ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1
        //s_dalVolunteer = dalvolunteer ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1
        //s_dalCall = dalcall ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1
        //s_dalAssignment = dalassignment ?? throw new NullReferenceException("DAL object can not be null!"); //stage 1

        

        ////on reinitialise les valeurs de configuration et les listes
        
        s_dal.ResetDB();//stage 2

        //Console.WriteLine("Reset Configuration values and List values...");
        //s_dalConfig.Reset();//stage 1
        //s_dalVolunteer.DeleteAll();//stage 1
        //s_dalCall.DeleteAll();//stage 1 
        //s_dalAssignment.DeleteAll();//stage 1

        //on initialise les listes (avec des donnees aleatoires ???)
        Console.WriteLine("Initializing Volunteer list ...");
        createVolunteers();
        createCalls();
        createAssignments();
    }

}
//les 15 premiers call sont expirer dans le temps 
//de 0 a 13 les call sont pris par des volontaires et annuler par le manager ou le volontaire
//de 2 a 12 les call sont pris par des volontaires et expire
//de 46 a 49 les call sont pris par des volontaires et traiter
//de 16 a 29 les call sont pris par des volontaires et traiter
//de 32 a 39 les call sont pris par des volontaires et en cours de traitement


//REsume :
//les call de 1 a 14 sont annuler puis expirer
//de 15 a 16 expiree et jamais pris 
//de 17 a 30 sont pris et traites
//31 - 32 est libre 
//33 a 40 sont pris et en cours de traitement
//41 a 46 sont libres
//47 a 50 sont pris et traites
