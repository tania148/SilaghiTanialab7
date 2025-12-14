namespace SilaghiTanialab7;

using Plugin.LocalNotification;
using SilaghiTanialab7.Models;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        try
        {
            double lat = 46.7712;
            double longit = 23.6236;
            //string label = "Magazinul Meu";

            var formatInfo = System.Globalization.CultureInfo.InvariantCulture;
            string latString = lat.ToString(formatInfo);
            string longitString = longit.ToString(formatInfo);

            string url = $"https://www.google.com/maps/search/?api=1&query={latString},{longitString}";

            await Launcher.Default.OpenAsync(url);

            //string uriScheme = $"geo:{lat},{longit}?q={lat},{longit}({label})";

            //bool supportsUri = await Launcher.Default.CanOpenAsync(uriScheme);

            //if (supportsUri)
            //{
            //    await Launcher.Default.OpenAsync(uriScheme);
            //}
            //else
            //{
                //await Launcher.Default.OpenAsync(browserUrl);
            //}
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Eroare", $"Nu am putut deschide harta: {ex.Message}", "OK");
        }
        //var shop = (Shop)BindingContext;
        //var address = shop.Adress;
        //var locations = await Geocoding.GetLocationsAsync(address);

        //var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
        //var shoplocation = locations?.FirstOrDefault();
        ////var shoplocation= new Location(46.7492379, 23.5745597);//pentru Windows Machine 

        //var myLocation = await Geolocation.GetLocationAsync();
        ///* var myLocation = new Location(46.7731796289, 23.6213886738);
        ////pentru Windows Machine */
        //var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);
        //if (distance < 5)
        //{
        //    var request = new NotificationRequest
        //    {
        //        Title = "Ai de facut cumparaturi in apropiere!",
        //        Description = address,
        //        Schedule = new NotificationRequestSchedule
        //        {
        //            NotifyTime = DateTime.Now.AddSeconds(1)
        //        }
        //    };
        //    LocalNotificationCenter.Current.Show(request);
        //}
        //await Map.OpenAsync(shoplocation, options);
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        bool answer = await DisplayAlert("Confirmare", "Sigur ștergi magazinul?", "Da", "Nu");

        if (answer)
        {
            await App.Database.DeleteShopAsync(shop);
            await DisplayAlert("Succes", "Magazin șters din baza de date.", "OK");
            await Navigation.PopAsync();
        }
    }
}
