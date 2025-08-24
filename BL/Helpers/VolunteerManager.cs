///<summary>
///contains methods  help for volunteer
///</summary>
///
using System.Text.RegularExpressions;
using System.Text.Json;
using BO;


namespace Helpers;

internal static class VolunteerManager
{

    internal static ObserverManager Observers = new(); //stage 5

    static readonly BlApi.IBl s_bl = BlApi.Factory.Get(); //stage 4

    private static int s_periodicCounter = 0;
    public static void SimulateVolunteerCallHandling()//stage 7 
    {
        System.Threading.Thread.CurrentThread.Name = $"Simulator{++s_periodicCounter}";


        Random random = new Random();
        List<BO.VolunteerInList> volunteers; //stage 7 
        lock (AdminManager.BlMutex)//stage 7
            volunteers = s_bl.Volunteer.ReadVolunteers(true, null).ToList();

        foreach (var volunteer in volunteers)
        {
            //if there is no call
            if (volunteer.idCallInProgress == 0 || volunteer.idCallInProgress == null)//pas sur duquel marche 
            {
                //read all disponible call for him
                List<OpenCallInList> listOfCall;
                lock (AdminManager.BlMutex)
                    listOfCall = s_bl.Call.OpenCallInListsByVolunteer(volunteer.Id, null, null).ToList();

                // if there is at leat one call for him
                if (listOfCall.Count > 0)
                {
                    //the volunteer is active ?
                    if (volunteer.active)
                    {
                        //in 1/10 prob we assign randomaly call 
                        if (random.Next(1, 101) <= 10)
                        {
                            OpenCallInList selectedCall;
                            selectedCall = listOfCall[random.Next(0, listOfCall.Count())];
                            lock (AdminManager.BlMutex)
                                s_bl.Call.AssignCallFromBl(volunteer.Id, selectedCall.Id);

                            Helpers.CallManager.Observers.NotifyListUpdated();
                            Helpers.CallManager.Observers.NotifyItemUpdated(selectedCall.Id);

                            Helpers.VolunteerManager.Observers.NotifyItemUpdated(volunteer.Id);
                            Helpers.VolunteerManager.Observers.NotifyListUpdated();
                        }
                    }
                }

            }
            //if the volunteer have a current call in treatment 
            else
            {
                //read him and his call and the clock 
                BO.Volunteer boVolunteer;
                DateTime dalClock;
                lock (AdminManager.BlMutex)
                {
                    boVolunteer = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteer.Id);
                    dalClock = s_bl.Admin.GetClock();
                }
                //if there are 2 hours since the assignment we finish the call 
                if (boVolunteer.callInProgress.StartTreatment.AddMinutes(120) < dalClock)
                {
                    lock (AdminManager.BlMutex)
                        s_bl.Call.CompleteCallFromBl(boVolunteer.Id, boVolunteer.callInProgress.Id);

                    Helpers.CallManager.Observers.NotifyListUpdated();
                    Helpers.CallManager.Observers.NotifyItemUpdated(boVolunteer.callInProgress.CallId);

                    Helpers.VolunteerManager.Observers.NotifyItemUpdated(boVolunteer.Id);
                    Helpers.VolunteerManager.Observers.NotifyListUpdated();
                }

                // if there are less than 2 hours
                else
                {
                    //1/10 prob to cancel the call
                    if (random.Next(1, 101) <= 10)
                    {
                        lock (AdminManager.BlMutex)
                            s_bl.Call.CancelCallFromBl(boVolunteer.Id, boVolunteer.callInProgress.Id);

                        Helpers.CallManager.Observers.NotifyListUpdated();
                        Helpers.CallManager.Observers.NotifyItemUpdated(boVolunteer.callInProgress.CallId);

                        Helpers.VolunteerManager.Observers.NotifyItemUpdated(boVolunteer.Id);
                        Helpers.VolunteerManager.Observers.NotifyListUpdated();
                    }
                }

            }
        }
    }
    
    

    /// <summary>
    /// Validates if the given ID is a valid Israeli ID.
    /// </summary>
    /// <param name="id">The ID to validate.</param>
    /// <returns>True if the ID is valid, otherwise false.</returns>
    public static bool IsValidIsraeliID(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        // Check that the ID contains exactly 9 digits
        if (!System.Text.RegularExpressions.Regex.IsMatch(id, @"^\d{9}$"))
            return false;

        int sum = 0;

        for (int i = 0; i < id.Length; i++)
        {
            int digit = int.Parse(id[i].ToString());

            // Multiply odd-position digits by 1, even-position digits by 2
            int factor = (i % 2 == 0) ? 1 : 2;
            int product = digit * factor;

            // If the product has two digits, add the digits
            sum += (product > 9) ? product - 9 : product;
        }

        // The sum must be divisible by 10
        return sum % 10 == 0;
    }

    /// <summary>
    /// Validates if the given full name is valid.
    /// </summary>
    /// <param name="input">The name to validate</param>
    /// <returns>True if the name is valid, otherwise false.</returns>
    public static bool IsValidFullName(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Regular expression for a first name followed by a space and then a last name
        string pattern = @"^[A-Za-zÀ-ÖØ-öø-ÿ]+ [A-Za-zÀ-ÖØ-öø-ÿ]+$";

        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    /// Validates if the given phone number is valid.
    /// </summary>
    /// <param name="input">The phone number to validate</param>
    /// <returns>True if the phone number is valid, otherwise false.</returns>
    public static bool IsPhoneNumber(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Regular expression to validate a phone number starting with 0 and containing 10 digits
        string pattern1 = @"^0\d{9}$";
        string pattern2 = @"^\d{9}$";

        return ((Regex.IsMatch(input, pattern1))|| (Regex.IsMatch(input, pattern2)));
    }

    /// <summary>
    /// Validates if the given email is valid.
    /// </summary>
    /// <param name="email">The email to validate</param>
    /// <returns>True if the email is valid, otherwise false.</returns>
    public static bool isvalidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        // Regular expression to validate the email
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        return Regex.IsMatch(email, pattern);
    }

    /// <summary>
    /// Evaluates the strength of the given password.
    /// </summary>
    /// <param name="password">The password to evaluate</param>
    /// <returns>The strength score of the password</returns>
    public static int EvaluatePasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return 0;

        int score = 0;

        // Criterion 1: Minimum length of 8 characters
        if (password.Length >= 8)
            score++;

        // Criterion 2: Contains at least one uppercase letter, one lowercase letter, and one digit
        if (System.Text.RegularExpressions.Regex.IsMatch(password, @"(?=.*[a-z])(?=.*[A-Z])(?=.*\d)"))
            score++;

        return score;
    }

    private static readonly HttpClient client = new HttpClient();

    /// <summary>
    /// Gets the coordinates (latitude and longitude) of the given address.
    /// </summary>
    /// <param name="address">The address to get coordinates for</param>
    /// <returns>A tuple containing the latitude and longitude</returns>
    //public static (double? Latitude, double? Longitude) GetCoordinates(string address)
    //{
    //    if (string.IsNullOrWhiteSpace(address))
    //        return (null, null);

    //    try
    //    {
    //        // API URL with the key and encoded address
    //        string apiKey = "6751e9ebe445b336643922yna67868b";
    //        string url = $"https://geocode.maps.co/search?q={Uri.EscapeDataString(address)}&api_key={apiKey}";

    //        // Send the GET request
    //        HttpResponseMessage response = client.GetAsync(url).Result;
    //        response.EnsureSuccessStatusCode();

    //        // Read the response
    //        string responseBody = response.Content.ReadAsStringAsync().Result;

    //        // Deserialize the JSON response
    //        var results = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, object>>>(responseBody);

    //        // Check if there are results and get the coordinates
    //        if (results != null && results.Count > 0)
    //        {
    //            double latitude = double.Parse(results[0]["lat"].ToString());
    //            double longitude = double.Parse(results[0]["lon"].ToString());
    //            return (latitude, longitude);
    //        }

    //        return (null, null); // No match found
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine($"Error validating address: {ex.Message}");
    //        return (null, null);
    //    }
    //} 
    public static (double? Latitude, double? Longitude) GetCoordinates(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return (null, null);
        string apiKey = "YOUR_API_KEY";

        try
        {
            // API URL with the key and encoded address

            string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={address}&key={apiKey}";

            // Send the GET request
            HttpResponseMessage response = client.GetAsync(url).Result;
            response.EnsureSuccessStatusCode();

            // Read the response
            string responseBody = response.Content.ReadAsStringAsync().Result;

            // Deserialize the JSON response
            var jsonResponse = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(responseBody);


            // Check if there are results and get the coordinates
            if (jsonResponse != null && jsonResponse.ContainsKey("status") && jsonResponse["status"].ToString() == "OK"
    && jsonResponse.ContainsKey("results"))
            {
                var results = jsonResponse["results"] as JsonElement?;

                if (results != null && results.Value.GetArrayLength() > 0)
                {
                    var firstResult = results.Value[0];
                    var geometry = firstResult.GetProperty("geometry");
                    var location = geometry.GetProperty("location");

                    double latitude = location.GetProperty("lat").GetDouble();
                    double longitude = location.GetProperty("lng").GetDouble();

                    return (latitude, longitude);
                }
            }
            return (null, null); // No match found
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error validating address: {ex.Message}");
            return (null, null);
        }
    }


    /// <summary>
    /// Validates if the given address is valid.
    /// </summary>
    /// <param name="address">The address to validate</param>
    /// <returns>True if the address is valid, otherwise false.</returns>
    public static bool isValidAddress(string address)
    {
        return (GetCoordinates(address) != (null, null));
    }

    /// <summary>
    /// Validates if the given role is valid.
    /// </summary>
    /// <param name="role">The role to validate</param>
    /// <returns>True if the role is valid, otherwise false.</returns>
    public static bool isValidRole(BO.Role role)
    {
        return (role == BO.Role.manager || role == BO.Role.volunteer);
    }

    /// <summary>
    /// Validates if the given type of distance is valid.
    /// </summary>
    /// <param name="typeOfDistance">The type of distance to validate</param>
    /// <returns>True if the type of distance is valid, otherwise false.</returns>
    public static bool isValidTypeOfDistance(BO.TypeOfDistance typeOfDistance)
    {
        return (typeOfDistance == BO.TypeOfDistance.Aerial || typeOfDistance == BO.TypeOfDistance.walking || typeOfDistance == BO.TypeOfDistance.driving);
    }

    /// <summary>
    /// Validates if the given sum of calls done is valid.
    /// </summary>
    /// <param name="sumCallDone">The sum of calls done to validate</param>
    /// <returns>True if the sum of calls done is valid, otherwise false.</returns>
    public static bool isValidSumCallDone(int sumCallDone)
    {
        return (sumCallDone >= 0);
    }

    /// <summary>
    /// Validates if the given sum of calls annulled is valid.
    /// </summary>
    /// <param name="sumCallAnnulated">The sum of calls annulled to validate</param>
    /// <returns>True if the sum of calls annulled is valid, otherwise false.</returns>
    public static bool isValidSumCallAnnulated(int sumCallAnnulated)
    {
        return (sumCallAnnulated >= 0);
    }

    /// <summary>
    /// Validates if the given sum of calls failed is valid.
    /// </summary>
    /// <param name="sumCallFailed">The sum of calls failed to validate</param>
    /// <returns>True if the sum of calls failed is valid, otherwise false.</returns>
    public static bool isValidSumCallFailed(int sumCallFailed)
    {
        return (sumCallFailed >= 0);
    }

    /// <summary>
    /// Validates if the given volunteer object is valid.
    /// </summary>
    /// <param name="volunteer">The volunteer object to validate</param>
    public static void isValidBoVolunteer(BO.Volunteer volunteer)
    {
        var errors = new List<string>();

        if (Helpers.VolunteerManager.IsValidFullName(volunteer.Name) == false)
            errors.Add($"name {volunteer.Name} is not valid");
        //throw new BO.BlInvalidNameException($"name {volunteer.Name} is not valid");

        if (Helpers.VolunteerManager.IsPhoneNumber(volunteer.phoneNumber) == false)
            errors.Add($"phone number {volunteer.phoneNumber} is not valid");
        //throw new BO.BlInvalidPhoneNumberException($"phone number {volunteer.phoneNumber} is not valid");

        if (Helpers.VolunteerManager.isvalidEmail(volunteer.email) == false)
            errors.Add($"email {volunteer.email} is not valid");
        //throw new BO.BlInvalidEmailException($"email {volunteer.email} is not valid");

        if (volunteer.passWord != null)
        {
            int strong = Helpers.VolunteerManager.EvaluatePasswordStrength(volunteer.passWord);
            if (strong == 0)
                errors.Add($"password {volunteer.passWord} is verybad\n" +
                    $"Please choose password with minimum 8 charachters and  at least one uppercase letter, one lowercase letter, and one digit");
        if (strong == 1)
                errors.Add($"password {volunteer.passWord} is bad. \n" +
                    $"Please choose password with minimum 8 charachters and  at least one uppercase letter, one lowercase letter, and one digit");
        }
        //throw new BO.BlInvalidPasswordException($"password {volunteer.passWord} is not valid");

        if (Helpers.VolunteerManager.isValidAddress(volunteer.address) == false)
            errors.Add($"address {volunteer.address} is not valid");
        //throw new BO.BlInvalidAddressException($"address {volunteer.address} is not valid");

        if (Helpers.VolunteerManager.isValidRole(volunteer.role) == false)
            errors.Add($"role {volunteer.role} is not valid");
        //throw new BO.BlInvalidRoleException($"role {volunteer.role} is not valid");

        if (Helpers.VolunteerManager.isValidTypeOfDistance((volunteer.typeOfDistance)) == false)
            errors.Add($"type of distance {volunteer.typeOfDistance} is not valid");
        //throw new BO.BlInvalidTypeOfDistanceException($"type of distance {volunteer.typeOfDistance} is not valid");

        if (Helpers.VolunteerManager.isValidSumCallDone(volunteer.sumCallDone) == false)
            errors.Add($"sum call done {volunteer.sumCallDone} is not valid");
        //throw new BO.BlInvalidSumCallDoneException($"sum call done {volunteer.sumCallDone} is not valid");

        if (Helpers.VolunteerManager.isValidSumCallAnnulated(volunteer.sumCallAnnulated) == false)
            errors.Add($"sum call annulated {volunteer.sumCallAnnulated} is not valid");
        //throw new BO.BlInvalidSumCallAnnulatedException($"sum call annulated {volunteer.sumCallAnnulated} is not valid");

        if (Helpers.VolunteerManager.isValidSumCallFailed(volunteer.sumCallFailed) == false)
            errors.Add($"sum call failed {volunteer.sumCallFailed} is not valid");
        //throw new BO.BlInvalidSumCallFailedException($"sum call failed {volunteer.sumCallFailed} is not valid");

        if (errors.Count > 0)
            throw new BO.BlInvalidDataException("Data no valid" ,errors);
    }


}

