using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Media;
using Microsoft.Maui.ApplicationModel;
using PM2E232801.Controllers;
using PM2E232801.Models;
using System.IO;

namespace PM2E232801;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        ObtenerUbicacion();
    }

    async void ObtenerUbicacion()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("Error", "Permiso de ubicación denegado", "OK");
                return;
            }

            var location = await Geolocation.Default.GetLocationAsync();

            if (location != null)
            {
                txtLatitud.Text = location.Latitude.ToString();
                txtLongitud.Text = location.Longitude.ToString();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    async void OnAgregarClicked(object sender, EventArgs e)
    {
        try
        {
            // PEDIR PERMISO DE CÁMARA
            var status = await Permissions.RequestAsync<Permissions.Camera>();

            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("Error", "Permiso de cámara denegado", "OK");
                return;
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo == null)
                return;

            using var stream = await photo.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            byte[] imageBytes = memoryStream.ToArray();
            string base64Image = Convert.ToBase64String(imageBytes);

            var nuevoSitio = new Sitios
            {
                Descripcion = txtDescripcion.Text,
                Latitud = double.Parse(txtLatitud.Text),
                Longitud = double.Parse(txtLongitud.Text),
                FotoBase64 = base64Image
            };

            var db = new DatabaseServices();
            await db.InsertarSitio(nuevoSitio);

            await DisplayAlert("Éxito", "Sitio guardado correctamente", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    async void OnListaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListarSitiosPage());
    }
}