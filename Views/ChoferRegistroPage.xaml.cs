using UmverSchoolApp.Models;
using UmverSchoolApp.Services;

namespace UmverSchoolApp.Views;

public partial class ChoferRegistroPage : ContentPage
{
    private readonly ApiService _api;
    public ChoferRegistroPage(ApiService api) { InitializeComponent(); _api = api; }

    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        var ok = await _api.RegistrarChoferAsync(new RegistroChoferRequest
        {
            Usuario = EntryUsuario.Text,
            Email = EntryEmail.Text,
            Password = EntryPassword.Text,
            Nombre = EntryNombre.Text,
            NumeroLicencia = EntryLicencia.Text,
            PlacaUnidad = EntryPlaca.Text
        });

        LabelEstado.Text = ok
            ? "Registro enviado. Espera la validación del administrador."
            : "No se pudo registrar (usuario/licencia duplicados o sin conexión).";
    }
}