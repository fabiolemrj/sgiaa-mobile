using System.Runtime.CompilerServices;
using Microsoft.Maui.ApplicationModel;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class SobreViewModel : BaseViewModel
{
    private const string LicencaResumoPadrao =
        "Software livre: permite usar, estudar, modificar e distribuir o sistema nos termos da AGPL-3.0, exigindo a disponibilização do código-fonte correspondente a usuários que interajam com a versão modificada por rede.";

    private readonly SistemaApiService _sistemaApi;

    private string _licencaNome = "GNU Affero General Public License v3.0";
    private string _licencaIdentificador = "AGPL-3.0";
    private string _licencaUrl = "https://www.gnu.org/licenses/agpl-3.0.html";
    private string _licencaResumo = LicencaResumoPadrao;
    private string _direitosTitular = "Fabio Leite";
    private string _direitosTexto =
        "Copyright © 2026 Fabio Leite. Licenciado sob a GNU Affero General Public License v3.0.";
    private int? _direitosAno = 2026;
    private string? _repositorioUrl;

    public SobreViewModel(SistemaApiService sistemaApi)
    {
        _sistemaApi = sistemaApi;
    }

    public string Nome => "SGIAA";

    public string Descricao => "Sistema de Gestão de Instrutores e Agenda Acadêmica";

    public string VersaoApp { get; } = ObterVersaoApp();

    public string LicencaArquivo => "license-agpl-3.0.txt";

    public string LicencaNome
    {
        get => _licencaNome;
        private set => Definir(ref _licencaNome, value);
    }

    public string LicencaIdentificador
    {
        get => _licencaIdentificador;
        private set => Definir(ref _licencaIdentificador, value);
    }

    public string LicencaUrl
    {
        get => _licencaUrl;
        private set => Definir(ref _licencaUrl, value);
    }

    public string LicencaResumo
    {
        get => _licencaResumo;
        private set => Definir(ref _licencaResumo, value);
    }

    public string DireitosTitular
    {
        get => _direitosTitular;
        private set => Definir(ref _direitosTitular, value);
    }

    public string DireitosTexto
    {
        get => _direitosTexto;
        private set => Definir(ref _direitosTexto, value);
    }

    public int? DireitosAno
    {
        get => _direitosAno;
        private set
        {
            if (_direitosAno == value)
            {
                return;
            }

            _direitosAno = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TemAnoDireitos));
            OnPropertyChanged(nameof(DireitosAnoTexto));
        }
    }

    public bool TemAnoDireitos => DireitosAno.HasValue;

    public string DireitosAnoTexto => DireitosAno?.ToString() ?? string.Empty;

    public string? RepositorioUrl
    {
        get => _repositorioUrl;
        private set
        {
            if (_repositorioUrl == value)
            {
                return;
            }

            _repositorioUrl = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TemRepositorio));
            OnPropertyChanged(nameof(SemRepositorio));
        }
    }

    public bool TemRepositorio => !string.IsNullOrWhiteSpace(RepositorioUrl);

    public bool SemRepositorio => !TemRepositorio;

    public async Task CarregarAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            var dados = await _sistemaApi.ObterInformacoesAsync();
            LicencaNome = dados.Licenca.Nome;
            LicencaIdentificador = dados.Licenca.Identificador;
            LicencaUrl = dados.Licenca.Url;
            LicencaResumo = dados.Licenca.Resumo;
            DireitosTitular = dados.DireitosAutorais.Titular;
            DireitosAno = dados.DireitosAutorais.Ano;
            DireitosTexto = dados.DireitosAutorais.Texto;
            RepositorioUrl = string.IsNullOrWhiteSpace(dados.RepositorioUrl)
                ? null
                : dados.RepositorioUrl.Trim();
        }
        catch (SessaoExpiradaException)
        {
            // O ApiClient já trata a expiração da sessão.
        }
        catch (Exception)
        {
            // Mantém os dados locais de licença e direitos como fallback.
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Definir<T>(ref T campo, T valor, [CallerMemberName] string? propriedade = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor))
        {
            return;
        }

        campo = valor;
        OnPropertyChanged(propriedade);
    }

    private static string ObterVersaoApp()
    {
        try
        {
            return AppInfo.Current.VersionString;
        }
        catch (Exception)
        {
            return "1.0.0";
        }
    }
}
