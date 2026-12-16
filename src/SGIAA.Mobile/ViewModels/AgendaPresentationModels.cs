using Microsoft.Maui.Graphics;
using SGIAA.Mobile.Models;

namespace SGIAA.Mobile.ViewModels;

public enum ModoCalendario
{
    Mes,
    Semana,
    Dia
}

public sealed class OpcaoFiltro
{
    public OpcaoFiltro(int? id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public int? Id { get; }

    public string Nome { get; }

    public override string ToString() => Nome;
}

public sealed class CalendarioDiaCelula
{
    public required DateOnly Data { get; init; }

    public bool NoMesAtual { get; init; } = true;

    public bool Hoje { get; init; }

    public bool Selecionado { get; init; }

    public int QuantidadeEventos { get; init; }

    public int Dia => Data.Day;

    public bool TemEventos => QuantidadeEventos > 0;

    public string Indicador => QuantidadeEventos > 9 ? "9+" : QuantidadeEventos.ToString();

    public string DiaSemana => Data.DayOfWeek switch
    {
        DayOfWeek.Monday => "Seg",
        DayOfWeek.Tuesday => "Ter",
        DayOfWeek.Wednesday => "Qua",
        DayOfWeek.Thursday => "Qui",
        DayOfWeek.Friday => "Sex",
        DayOfWeek.Saturday => "Sáb",
        _ => "Dom"
    };
}

public sealed class AgendaEventoItem
{
    public required AgendaItem Item { get; init; }

    public DateOnly Data => Item.DataDateOnly;

    public string Disciplina => string.IsNullOrWhiteSpace(Item.DisciplinaNome) ? "Encontro" : Item.DisciplinaNome!;

    public string Curso => Item.CursoNome ?? string.Empty;

    public bool TemCurso => !string.IsNullOrWhiteSpace(Curso);

    public string HorarioFormatado => Item.HorarioFormatado;

    public string LocalResumo => Item.LocalResumo;

    public string SituacaoDescricao => Item.SituacaoDescricao;

    public Color CorSituacao => SituacaoCor(Item.Situacao);

    public static Color SituacaoCor(int situacao) => situacao switch
    {
        2 => Color.FromArgb("#137333"),
        3 => Color.FromArgb("#B3261E"),
        _ => Color.FromArgb("#3F51B5")
    };
}
