using System.Collections.ObjectModel;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class ProgramacaoDetalhesViewModel : BaseViewModel
{
    private const string PermissaoReorganizar = "CALENDARIO_REORGANIZAR_PERIODOS";

    private readonly AgendaApiService _agenda;
    private readonly AuthService _auth;

    private ProgramacaoItem? _item;

    public ProgramacaoDetalhesViewModel(AgendaApiService agenda, AuthService auth)
    {
        _agenda = agenda;
        _auth = auth;
    }

    public ObservableCollection<Encontro> Encontros { get; } = [];

    public ProgramacaoItem? Item
    {
        get => _item;
        private set
        {
            _item = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Titulo));
            OnPropertyChanged(nameof(Periodo));
            OnPropertyChanged(nameof(Dias));
            OnPropertyChanged(nameof(Horario));
        }
    }

    public string Titulo => Item?.Titulo ?? "Programação";
    public string Periodo => Item?.Periodo ?? string.Empty;
    public string Dias => Item is null ? string.Empty : $"Dias: {Item.Dias}";
    public string Horario => Item is null ? string.Empty : $"Horário: {Item.Horario}";

    public bool PodeReorganizar =>
        Item is not null && _auth.PossuiPermissao(PermissaoReorganizar);

    public async Task CarregarAsync(ProgramacaoItem item)
    {
        Item = item;
        OnPropertyChanged(nameof(PodeReorganizar));

        await ExecutarAsync(async () =>
        {
            var encontros = await _agenda.ListarEncontrosAsync(item.Programacao.Id);
            AtualizarEncontros(encontros);
        });
    }

    public Task<PreviaReorganizacao?> GerarPreviaAsync()
    {
        if (Item is null)
        {
            return Task.FromResult<PreviaReorganizacao?>(null);
        }

        return ExecutarComResultadoAsync(() => _agenda.GerarPreviaReorganizacaoAsync(Item.Programacao.Id));
    }

    public async Task<ConfirmacaoReorganizacao?> ConfirmarReorganizacaoAsync()
    {
        if (Item is null)
        {
            return null;
        }

        var resultado = await ExecutarComResultadoAsync(
            () => _agenda.ConfirmarReorganizacaoAsync(Item.Programacao.Id));

        if (resultado is null)
        {
            return null;
        }

        await ExecutarAsync(async () =>
        {
            var encontros = await _agenda.ListarEncontrosAsync(Item.Programacao.Id);
            AtualizarEncontros(encontros);
        });

        return resultado;
    }

    private void AtualizarEncontros(IEnumerable<Encontro> encontros)
    {
        Encontros.Clear();
        foreach (var encontro in encontros.OrderBy(e => e.Data).ThenBy(e => e.HoraInicio))
        {
            Encontros.Add(encontro);
        }
    }
}
