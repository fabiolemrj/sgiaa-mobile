using SGIAA.Mobile.Services;
using SGIAA.Mobile.Views;

namespace SGIAA.Mobile;

public partial class AppShell : Shell
{
    private readonly AuthService _auth;

    public AppShell(
        HomePage homePage,
        AgendaPage agendaPage,
        ProgramacoesPage programacoesPage,
        InstrutoresPage instrutoresPage,
        TurmasPage turmasPage,
        SobrePage sobrePage,
        AuthService auth)
    {
        InitializeComponent();
        _auth = auth;

        HomeContent.Content = homePage;
        AgendaContent.Content = agendaPage;
        ProgramacoesContent.Content = programacoesPage;
        InstrutoresContent.Content = instrutoresPage;
        TurmasContent.Content = turmasPage;
        SobreContent.Content = sobrePage;
    }

    private async void OnSairClicked(object? sender, EventArgs e)
    {
        await _auth.LogoutAsync();
        App.MostrarLogin();
    }
}
