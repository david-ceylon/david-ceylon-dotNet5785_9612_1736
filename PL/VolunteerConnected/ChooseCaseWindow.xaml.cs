using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Web.WebView2.Core;
using System.Collections.Generic;
using System.IO;
using BO;
using System.Windows.Threading;
//using System.Windows;

namespace PL.VolunteerConnected
{
    /// <summary>
    /// Interaction logic for ChooseCaseWindow.xaml
    /// </summary>
    public partial class ChooseCaseWindow : Window
    {
        // Reference to the business logic layer
        private readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        int volunteerId; // Stores the volunteer ID

        // Constructor that initializes the window and fetches data
        public ChooseCaseWindow(int ID)
        {
            dataToFilter = null; // Initialize filter criteria
            dataToSort = null; // Initialize sorting criteria
            AvailableCalls = s_bl.Call.OpenCallInListsByVolunteer(ID, dataToFilter, dataToSort); // Fetch available calls for the volunteer
            volunteerId = ID;
            //LoadMap(); // Map loading logic (currently commented out)
            InitializeComponent();
        }


        private volatile DispatcherOperation? _observerOperation = null; //stage 7
        private void CallListObserver2()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
                _observerOperation = Dispatcher.BeginInvoke(() =>
                {
                    queryCallList();
                });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Call.AddObserver(CallListObserver2);
            s_bl.Volunteer.AddObserver(volunteerId,CallListObserver2);
            s_bl.Admin.AddClockObserver(CallListObserver2);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(CallListObserver2);
            s_bl.Volunteer.RemoveObserver(volunteerId, CallListObserver2);
            s_bl.Admin.RemoveClockObserver(CallListObserver2);
        }

        private void queryCallList()
        {
            if (AvailableCalls == null)
                try
                {
                    AvailableCalls = s_bl.Call.OpenCallInListsByVolunteer(volunteerId, null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            try
            {
                AvailableCalls = s_bl.Call.OpenCallInListsByVolunteer(volunteerId, dataToFilter, dataToSort);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Dependency property for the list of available calls
        public IEnumerable<BO.OpenCallInList> AvailableCalls
        {
            get { return (IEnumerable<BO.OpenCallInList>)GetValue(AvailableCallsProperty); }
            set { SetValue(AvailableCallsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for HistoryCall.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AvailableCallsProperty =
            DependencyProperty.Register("AvailableCalls", typeof(IEnumerable<BO.OpenCallInList>), typeof(ChooseCaseWindow));

        // Dependency property for the currently selected call
        public BO.OpenCallInList selectedCall
        {
            get { return (BO.OpenCallInList)GetValue(selectedCallProperty); }
            set { SetValue(selectedCallProperty, value); }
        }

        // Using a DependencyProperty as the backing store for selectedCall.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty selectedCallProperty =
            DependencyProperty.Register("selectedCall", typeof(BO.OpenCallInList), typeof(ChooseCaseWindow));

        // Dependency property for the filter criteria
        public BO.CallType? dataToFilter
        {
            get { return (BO.CallType?)GetValue(dataToFilterProperty); }
            set { SetValue(dataToFilterProperty, value); }
        }

        // Using a DependencyProperty as the backing store for dataToFilter.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty dataToFilterProperty =
            DependencyProperty.Register("dataToFilter", typeof(BO.CallType?), typeof(ChooseCaseWindow));//, new PropertyMetadata(0));


        // Dependency property for sorting criteria
        public BO.OpenCallInListData? dataToSort
        {
            get { return (BO.OpenCallInListData?)GetValue(dataToSortProperty); }
            set { SetValue(dataToSortProperty, value); }
        }

        // Using a DependencyProperty as the backing store for dataToSort.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty dataToSortProperty =
            DependencyProperty.Register("dataToSort", typeof(BO.OpenCallInListData?), typeof(ChooseCaseWindow));//, new PropertyMetadata(0));


        // Event handler for applying filter and sorting criteria
        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Refresh the list of available calls based on the filter and sorting criteria
                AvailableCalls = s_bl.Call.OpenCallInListsByVolunteer(volunteerId, dataToFilter, dataToSort);
            }
            catch (Exception ex)
            {
                // Show error message in case of an exception
                MessageBox.Show(ex.Message);
            }
        }


        // Event handler for when a call is selected in the DataGrid
        private void Call_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (selectedCall != null)
                MessageBox.Show("Description of the Call :" + selectedCall.Description);
            else
                MessageBox.Show("No Description");
        }

        // Event handler for editing volunteer information
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            // Open a new window for editing volunteer details
            new PL.Volunteer.VolunteerWindow(volunteerId).ShowDialog();
            // Refresh the list of available calls after editing
            //AvailableCalls = s_bl.Call.OpenCallInListsByVolunteer(volunteerId, null, null);
        }


        // Event handler for choosing a call
        private void ChooseCall_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Assign the selected call to the volunteer
                s_bl.Call.AssignCall(volunteerId, selectedCall.Id);
                MessageBox.Show("Call chosen successfully"); // Show success message
                this.Close(); // Close the current window
            }
            catch (Exception ex)
            {
                // Show error message in case of an exception
                MessageBox.Show(ex.Message);
            }
        }

        // Event handler for when the mouse enters the "Choose" button
        private void ChooseButton_MouseEnter(object sender, MouseEventArgs e)
        {
            var button = sender as Button;
            var dataGrid = FindParent<DataGrid>(button);
            if (dataGrid != null)
            {
                // Temporarily disable selection change handling
                dataGrid.SelectionChanged -= Call_SelectionChanged;
            }
        }

        // Event handler for when the mouse leaves the "Choose" button
        private void ChooseButton_MouseLeave(object sender, MouseEventArgs e)
        {
            var button = sender as Button;
            var dataGrid = FindParent<DataGrid>(button);
            if (dataGrid != null)
            {
                // Re-enable selection change handling
                dataGrid.SelectionChanged += Call_SelectionChanged;
            }
        }

        // Utility method to find a parent of a specific type in the visual tree
        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            while (parent != null && !(parent is T))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as T;
        }



        //TRY OF MAP

        //        private async void LoadMap()
        //        {
        //            string? volunteerAddress = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId)?.address;
        //            if (volunteerAddress == null)
        //            {
        //                MessageBox.Show("Volunteer address not found.");
        //                return;
        //            }

        //            var addresses = new List<string>();
        //            foreach (var call in AvailableCalls)
        //            {
        //                addresses.Add(call.Address);
        //            }

        //            BO.TypeOfDistance mode = s_bl.Volunteer.ReadVolunteerAndHisCall(volunteerId).typeOfDistance;

        //            string googleApiKey = "YOUR_API_KEY";

        //            string mapHtml = GenerateMapHtml(volunteerAddress, addresses, mode, googleApiKey);
        //            string tempFilePath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "VolunteerMap.html");
        //            File.WriteAllText(tempFilePath, mapHtml);

        //            await Mapx.EnsureCoreWebView2Async();
        //            Mapx.Source = new System.Uri(tempFilePath);
        //        }

        //        public static string GenerateMapHtml(string volunteerAddress, List<string> addresses, BO.TypeOfDistance mode, string googleApiKey)
        //        {
        //            // Convertir les adresses en JavaScript
        //            var jsAddresses = string.Join(", ", addresses.Select((address, index) =>
        //                $"{{ id: {index + 1}, address: '{address}' }}"));

        //            // Déterminer le mode de transport pour les itinéraires
        //            string googleTravelMode = mode switch
        //            {
        //                BO.TypeOfDistance.walking => "WALKING",
        //                BO.TypeOfDistance.driving => "DRIVING",
        //                _ => null
        //            };

        //            // Générer le HTML
        //            return $@"
        //<!DOCTYPE html>
        //<html>
        //<head>
        //    <title>Volunteer Map</title>
        //    <script src=""https://maps.googleapis.com/maps/api/js?key={googleApiKey}&libraries=geometry""></script>
        //    <script>
        //        function initMap() {{
        //            var map = new google.maps.Map(document.getElementById('map'), {{
        //                zoom: 10,
        //                center: {{ lat: 0, lng: 0 }},
        //            }});

        //            var geocoder = new google.maps.Geocoder();
        //            var volunteerLocation = null;

        //            // Géocoder l'adresse du volontaire
        //            geocoder.geocode({{ address: '{volunteerAddress}' }}, function(results, status) {{
        //                if (status === 'OK') {{
        //                    volunteerLocation = results[0].geometry.location;
        //                    var volunteerMarker = new google.maps.Marker({{
        //                        map: map,
        //                        position: volunteerLocation,
        //                        label: 'V'
        //                    }});

        //                    // Centrer la carte sur le volontaire
        //                    map.setCenter(volunteerLocation);

        //                    // Ajouter les autres adresses
        //                    var addresses = [{jsAddresses}];
        //                    addresses.forEach(function(addr) {{
        //                        geocoder.geocode({{ address: addr.address }}, function(res, stat) {{
        //                            if (stat === 'OK') {{
        //                                var marker = new google.maps.Marker({{
        //                                    map: map,
        //                                    position: res[0].geometry.location,
        //                                    label: addr.id.toString()
        //                                }});

        //                                // Lignes aériennes
        //                                if ('{mode}' === 'Aerial') {{
        //                                    var line = new google.maps.Polyline({{
        //                                        path: [volunteerLocation, res[0].geometry.location],
        //                                        geodesic: true,
        //                                        strokeColor: '#FF0000',
        //                                        strokeOpacity: 1.0,
        //                                        strokeWeight: 2
        //                                    }});
        //                                    line.setMap(map);
        //                                }}

        //                                // Itinéraires
        //                                if ('{googleTravelMode}') {{
        //                                    var directionsService = new google.maps.DirectionsService();
        //                                    var directionsRenderer = new google.maps.DirectionsRenderer({{
        //                                        map: map,
        //                                        suppressMarkers: true
        //                                    }});

        //                                    directionsService.route({{
        //                                        origin: volunteerLocation,
        //                                        destination: res[0].geometry.location,
        //                                        travelMode: '{googleTravelMode}'
        //                                    }}, function(result, status) {{
        //                                        if (status === 'OK') {{
        //                                            directionsRenderer.setDirections(result);
        //                                        }}
        //                                    }});
        //                                }}
        //                            }}
        //                        }});
        //                    }});
        //                }}
        //            }});
        //        }}
        //    </script>
        //    <style>
        //        #map {{
        //            height: 100%;
        //            width: 100%;
        //        }}
        //        body, html {{
        //            margin: 0;
        //            padding: 0;
        //            height: 100%;
        //        }}
        //    </style>
        //</head>
        //<body onload=""initMap()"">
        //    <div id=""map""></div>
        //</body>
        //</html>";
        //        }
        //    }
    }
}
