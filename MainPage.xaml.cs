using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;

namespace LocationTrackerApp;

public partial class MainPage : ContentPage
{
    DatabaseService _dbService;

    public MainPage()
    {
        InitializeComponent();
        _dbService = new DatabaseService();
        CheckPermissions();
    }

    // 1. Ask user for GPS permission on startup
    private async void CheckPermissions()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
        {
            await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }
    }

    // 2. Button: Get current spot and save to DB
    private async void OnTrackLocationClicked(object sender, EventArgs e)
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Best);
            var location = await Geolocation.GetLocationAsync(request);

            if (location != null)
            {
                // Save to Database
                await _dbService.AddLocationAsync(location.Latitude, location.Longitude);

                // Move map to that spot
                MyMap.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromMeters(500)));

                await DisplayAlert("Success", "Location Saved!", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to get location: {ex.Message}", "OK");
        }
    }

    // 3. Button: Load DB data and draw "Heat" circles
    private async void OnShowHeatmapClicked(object sender, EventArgs e)
    {
        var savedLocations = await _dbService.GetLocationsAsync();

        // Clear existing drawing
        MyMap.MapElements.Clear();

        foreach (var item in savedLocations)
        {
            // Create a semi-transparent red circle to simulate heat
            var heatCircle = new Circle
            {
                Center = new Location(item.Latitude, item.Longitude),
                Radius = Distance.FromMeters(50), // Size of the heat blob
                StrokeColor = Colors.Transparent,
                FillColor = Color.FromRgba(255, 0, 0, 100) // Red with transparency
            };

            MyMap.MapElements.Add(heatCircle);
        }

        await DisplayAlert("Heatmap", $"Visualizing {savedLocations.Count} points.", "OK");
    }
}