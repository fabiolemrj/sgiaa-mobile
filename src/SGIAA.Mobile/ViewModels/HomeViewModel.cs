using System.Globalization;
using System.Windows.Input;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    public HomeViewModel(AuthService auth)
    {
        _auth = auth;
        NavegarCommand = new Command<string>(async rota => await NavegarAsync(rota));
    }

    public ICommand NavegarCommand { get; }

    public string NomeUsuario => string.IsNullOrWhiteSpace(_auth.NomeUsuario) ? "Usuário" : _auth.NomeUsuario!;

    public string EmailUsuario => _auth.EmailUsuario ?? string.Empty;

    public bool TemEmail => !string.IsNullOrWhiteSpace(EmailUsuario);

    public string Saudacao => $"Olá, {NomeUsuario}";

    public string DataAtual
    {
        get
        {
            var cultura = CultureInfo.GetCultureInfo("pt-BR");
            var texto = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", cultura);
            return char.ToUpper(texto[0], cultura) + texto[1..];
        }
    }

    public void Atualizar()
    {
        OnPropertyChanged(nameof(NomeUsuario));
        OnPropertyChanged(nameof(EmailUsuario));
        OnPropertyChanged(nameof(TemEmail));
        OnPropertyChanged(nameof(Saudacao));
        OnPropertyChanged(nameof(DataAtual));
    }

    private static async Task NavegarAsync(string rota)
    {
        if (string.IsNullOrWhiteSpace(rota))
        {
            return;
        }

        await Shell.Current.GoToAsync($"//{rota}");
    }
}
