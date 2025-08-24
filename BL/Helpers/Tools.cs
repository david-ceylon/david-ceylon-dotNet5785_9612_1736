///<summary>
///contains tools methods for the bl layer
/// </summary>


using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DalTest.Initialization;
using System.Net.NetworkInformation;

namespace Helpers;
internal static class Tools
{
    public static string ToStringProperty<T>(this T t)
    {
        StringBuilder sb = new StringBuilder();
        foreach (var prop in typeof(T).GetProperties())
        {
            sb.Append($"{prop.Name}: {prop.GetValue(t)}\n");
        }
        return sb.ToString();
    }
    public static string ToStringProperties<T>(this IEnumerable<T> list)
    {
        StringBuilder sb = new StringBuilder();
        foreach (var item in list)
        {
            sb.AppendLine(item.ToStringProperty());
            sb.AppendLine(); // Add an extra line break between items for readability
        }
        return sb.ToString();
    }



    ///<summary>
    ///Calculates the distance in kilometers between two points given their latitude and longitude.
    ///</summary>
    ///<param name="lat1">Latitude of the first point.</param>
    ///<param name="lon1">Longitude of the first point.</param>
    ///<param name="lat2">Latitude of the second point.</param>
    ///<param name="lon2">Longitude of the second point.</param>
    ///<returns>Distance in kilometers between the two points.</returns>
    

    public static double CalculateDistance(double? lat1, double? lon1, double? lat2, double? lon2)
    {
        if (lat1 == null || lon1 == null || lat2 == null || lon2 == null)
            return 0;

        const double R = 6371; // Rayon de la Terre en kilomètres
        double lat1Rad = DegreesToRadians(lat1.Value);
        double lon1Rad = DegreesToRadians(lon1.Value);
        double lat2Rad = DegreesToRadians(lat2.Value);
        double lon2Rad = DegreesToRadians(lon2.Value);

        double dlat = lat2Rad - lat1Rad;
        double dlon = lon2Rad - lon1Rad;

        double a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Sin(dlon / 2) * Math.Sin(dlon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }

    private const string BaseUrl = "https://maps.googleapis.com/maps/api/distancematrix/json";
    private const string apiKey = "YOUR_API_KEY";
    public static double CalculateDistanceByType(DO.Call doCall,DO.Volunteer doVolunteer,DO.TypeOfDistance typeOfDistance)
    {
        if (doVolunteer.latitude == null || doVolunteer.longitude == null)
            return 0;
        if (typeOfDistance==DO.TypeOfDistance.Aerial) 
            return CalculateDistance((double?)doCall.latitude, (double?)doCall.longitude, (double?)doVolunteer.latitude, (double?)doVolunteer.longitude);
        else {

        string travelMode = typeOfDistance.ToString().ToLower(); // "walking" ou "driving"
        string requestUrl = $"{BaseUrl}?origins={Uri.EscapeDataString(doVolunteer.address)}&destinations={Uri.EscapeDataString(doCall.address)}&mode={travelMode}&key={apiKey}";

        using HttpClient client = new();
        HttpResponseMessage response = client.GetAsync(requestUrl).Result;

        if (!response.IsSuccessStatusCode)
            throw new Exception("Erreur lors de l'appel à l'API Google Distance Matrix");

        string responseBody = response.Content.ReadAsStringAsync().Result;
            using JsonDocument json = JsonDocument.Parse(responseBody);

            // Vérification des résultats
            if (json.RootElement.GetProperty("status").GetString() != "OK")
            {
                string errorMessage = json.RootElement.TryGetProperty("error_message", out JsonElement errorElement)
                    ? errorElement.GetString()
                    : "Erreur inconnue";
                throw new Exception("Erreur dans la réponse de l'API : " + errorMessage);
            }

            // Extraction de la distance en mètres
            var distanceInMeters = json.RootElement
                .GetProperty("rows")[0]
                .GetProperty("elements")[0]
                .GetProperty("distance")
                .GetProperty("value")
                .GetDouble();

            return distanceInMeters / 1000.0; // Conversion en kilomètres
        }
    }

    ///<summary>
    ///Converts degrees to radians.
    ///</summary>
    ///<param name="degrees">Value in degrees to be converted.</param>
    ///<returns>Value in radians.</returns>
    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
