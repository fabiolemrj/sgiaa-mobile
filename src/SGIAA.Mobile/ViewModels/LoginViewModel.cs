using System.Windows.Input;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    private string _email = string.Empty;
    private string _senha = string.Empty;

    public LoginViewModel(AuthService auth)
    {
        _auth = auth;
        EntrarCommand = new Command(async () => await EntrarAsync(), () => NaoEstaOcupado);
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email == value)
            {
                return;
            }

            _email = value;
            OnPropertyChanged();
        }
    }

    public string Senha
    {
        get => _senha;
        set
        {
            if (_senha == value)
            {
                return;
            }

            _senha = value;
            OnPropertyChanged();
        }
    }

    public ICommand EntrarCommand { get; }

    public async Task InitializeAsync()
    {
        var autenticado = await ExecutarComResultadoAsync(() => _auth.TentarRestaurarSessaoAsync());

        if (autenticado)
        {
            App.MostrarApp();
        }
    }

    public async Task EntrarAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
        {
            Erro = "Informe e-mail e senha.";
            return;
        }

        await ExecutarAsync(() => _auth.LoginAsync(Email, Senha));

        if (_auth.Autenticado)
        {
            Senha = string.Empty;
            App.MostrarApp();
        }
    }
}
