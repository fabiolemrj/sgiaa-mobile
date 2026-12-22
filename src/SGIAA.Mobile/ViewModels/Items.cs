using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.ViewModels;

public sealed class ProgramacaoItem
{
    public required Programacao Programacao { get; init; }
    public required string DisciplinaNome { get; init; }
    public required string TurmaCodigo { get; init; }
    public required string InstrutorNome { get; init; }

    public string Titulo => $"{DisciplinaNome} — Turma {TurmaCodigo}";

    public string Periodo =>
        $"{FormatarData(Programacao.DataInicial)} a {FormatarData(Programacao.DataFinal)}";

    public string Dias => string.Join(
        ", ",
        Programacao.DiasSemana.Select(d => DiaSemanaRotulo(d)));

    public string Horario =>
        $"{CortarHora(Programacao.HoraInicio)} - {CortarHora(Programacao.HoraFim)}";

    private static string FormatarData(string valor)
        => DateTime.TryParse(valor, out var data) ? data.ToString("dd/MM/yyyy") : valor;

    private static string CortarHora(string valor) => valor[..Math.Min(5, valor.Length)];

    private static string DiaSemanaRotulo(int dia) => dia switch
    {
        1 => "Seg",
        2 => "Ter",
        3 => "Qua",
        4 => "Qui",
        5 => "Sex",
        6 => "Sáb",
        7 => "Dom",
        _ => dia.ToString()
    };
}

public sealed class InstrutorItem
{
    public required Instrutor Instrutor { get; init; }
    public required IReadOnlyList<int> DisciplinasAptas { get; init; }
    public required string HabilitacoesResumo { get; init; }

    public string NomeCompleto => Instrutor.NomeCompleto;
    public string ContatoResumo => Instrutor.ContatoResumo;
    public string? Escolaridade => Instrutor.Escolaridade;
    public string SituacaoDescricao => Instrutor.SituacaoDescricao;
}

public sealed class TurmaItem
{
    public required string Codigo { get; init; }
    public required int CursoId { get; init; }
    public required string CursoNome { get; init; }
    public required string Periodo { get; init; }
    public required string AlunosTexto { get; init; }
    public required int Situacao { get; init; }
    public required string SituacaoDescricao { get; init; }

    public string Titulo => $"{Codigo} — {CursoNome}";
}
