using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class AgendaEventoViewModel : BaseViewModel
{
    private readonly AgendaApiService _agenda;
    private AgendaItem? _item;

    public AgendaEventoViewModel(AgendaApiService agenda) => _agenda = agenda;

    public string Titulo => string.IsNullOrWhiteSpace(_item?.DisciplinaNome) ? "Encontro" : _item!.DisciplinaNome!;

    public string Curso => string.IsNullOrWhiteSpace(_item?.CursoNome) ? "—" : _item!.CursoNome!;

    public string Turma => string.IsNullOrWhiteSpace(_item?.TurmaCodigo) ? "—" : _item!.TurmaCodigo!;

    public string Instrutor => string.IsNullOrWhiteSpace(_item?.InstrutorNome) ? "—" : _item!.InstrutorNome!;

    public string Ambiente => string.IsNullOrWhiteSpace(_item?.AmbienteNome) ? "—" : _item!.AmbienteNome!;

    public string DataFormatada => _item?.DataFormatada ?? "—";

    public string HorarioFormatado => _item?.HorarioFormatado ?? "—";

    public string DuracaoTexto => _item is null ? "—" : $"{_item.DuracaoMinutos} min";

    public string SituacaoDescricao => _item?.SituacaoDescricao ?? "—";

    public Color CorSituacao => AgendaEventoItem.SituacaoCor(_item?.Situacao ?? 0);

    public void Iniciar(AgendaItem item)
    {
        _item = item;
        NotificarDetalhes();
    }

    public async Task<ProgramacaoItem?> PrepararProgramacaoAsync()
    {
        if (_item is null)
        {
            return null;
        }

        var programacao = await ExecutarComResultadoAsync(
            () => _agenda.ObterProgramacaoAsync(_item.ProgramacaoId));

        if (programacao is null)
        {
            return null;
        }

        return new ProgramacaoItem
        {
            Programacao = programacao,
            DisciplinaNome = string.IsNullOrWhiteSpace(_item.DisciplinaNome)
                ? $"Disciplina #{programacao.DisciplinaId}"
                : _item.DisciplinaNome!,
            TurmaCodigo = string.IsNullOrWhiteSpace(_item.TurmaCodigo)
                ? $"#{programacao.TurmaId}"
                : _item.TurmaCodigo!,
            InstrutorNome = string.IsNullOrWhiteSpace(_item.InstrutorNome)
                ? programacao.InstrutorId is int instrutorId ? $"#{instrutorId}" : "—"
                : _item.InstrutorNome!
        };
    }

    private void NotificarDetalhes()
    {
        OnPropertyChanged(nameof(Titulo));
        OnPropertyChanged(nameof(Curso));
        OnPropertyChanged(nameof(Turma));
        OnPropertyChanged(nameof(Instrutor));
        OnPropertyChanged(nameof(Ambiente));
        OnPropertyChanged(nameof(DataFormatada));
        OnPropertyChanged(nameof(HorarioFormatado));
        OnPropertyChanged(nameof(DuracaoTexto));
        OnPropertyChanged(nameof(SituacaoDescricao));
        OnPropertyChanged(nameof(CorSituacao));
    }
}
