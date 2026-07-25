using UmverSchoolApp.Models;
using UmverSchoolApp.Services;

namespace UmverSchoolApp.Views;

public partial class AlumnoRegistroPage : ContentPage
{
    private readonly ApiService _api;
    public AlumnoRegistroPage(ApiService api) { InitializeComponent(); _api = api; }

    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        var ok = await _api.RegistrarAlumnoAsync(new RegistroAlumnoRequest
        {
            Usuario = EntryUsuario.Text,
            Email = EntryEmail.Text,
            Password = EntryPassword.Text,
            Nombre = EntryNombre.Text,
            Matricula = EntryMatricula.Text,
            NombreTutor = EntryNombreTutor.Text
        });

        LabelEstado.Text = ok
            ? "Registro enviado. Espera la validación del administrador."
            : "No se pudo registrar (usuario/matrícula duplicados o sin conexión).";
    }
}