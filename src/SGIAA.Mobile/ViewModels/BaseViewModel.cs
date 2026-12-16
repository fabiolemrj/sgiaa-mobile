using System.ComponentModel;
using System.Runtime.CompilerServices;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isBusy;
    private string? _erro;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value)
            {
                return;
            }

            _isBusy = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(NaoEstaOcupado));
        }
    }

    public bool NaoEstaOcupado => !IsBusy;

    public string? Erro
    {
        get => _erro;
        set
        {
            if (_erro == value)
            {
                return;
            }

            _erro = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TemErro));
        }
    }

    public bool TemErro => !string.IsNullOrWhiteSpace(Erro);

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? nome = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));

    protected async Task ExecutarAsync(Func<Task> acao)
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        Erro = null;

        try
        {
            await acao();
        }
        catch (SessaoExpiradaException)
        {
            // O ApiClient já limpou a sessão e solicita o retorno ao login.
        }
        catch (ApiException ex)
        {
            Erro = ex.Message;
        }
        catch (TaskCanceledException)
        {
            Erro = "Tempo limite excedido ao comunicar com a API.";
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar ao servidor. Verifique a rede.";
        }
        catch (Exception ex)
        {
            Erro = $"Erro inesperado: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected async Task<T?> ExecutarComResultadoAsync<T>(Func<Task<T>> acao)
    {
        if (IsBusy)
        {
            return default;
        }

        IsBusy = true;
        Erro = null;

        try
        {
            return await acao();
        }
        catch (SessaoExpiradaException)
        {
            return default;
        }
        catch (ApiException ex)
        {
            Erro = ex.Message;
            return default;
        }
        catch (TaskCanceledException)
        {
            Erro = "Tempo limite excedido ao comunicar com a API.";
            return default;
        }
        catch (HttpRequestException)
        {
            Erro = "Não foi possível conectar ao servidor. Verifique a rede.";
            return default;
        }
        catch (Exception ex)
        {
            Erro = $"Erro inesperado: {ex.Message}";
            return default;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
