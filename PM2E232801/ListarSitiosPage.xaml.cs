
using global::PM2E232801.Controllers;
using global::PM2E232801.Models;
using PM2E232801.Controllers;
using PM2E232801.Models;

namespace PM2E232801;

public partial class ListarSitiosPage : ContentPage
{
    public ListarSitiosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var db = new DatabaseServices();
        var lista = await db.ObtenerSitios();
        listaSitios.ItemsSource = lista;
    }

    void OnSelectionChanged(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            var sitio = (Sitios)e.SelectedItem;
            // Navegar al mapa pasando el objeto sitio
            Navigation.PushAsync(new MapaPage(sitio));

            
            ((ListView)sender).SelectedItem = null;
        }
    }
}