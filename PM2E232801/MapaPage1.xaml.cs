
using global::PM2E232801.Models;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace PM2E232801;

public partial class MapaPage : ContentPage
{
    public MapaPage(Sitios sitio) // Recibimos el sitio seleccionado
    {
        InitializeComponent();

       
        var location = new Location(sitio.Latitud, sitio.Longitud);
        var pin = new Pin
        {
            Label = sitio.Descripcion,
            Location = location
        };

        mapaSitio.Pins.Add(pin);
        mapaSitio.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromKilometers(1)));
    }
}