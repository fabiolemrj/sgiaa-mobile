using System.Globalization;
using System.Text.Json.Serialization;

namespace SGIAA.Mobile.Models;

public record LoginRequest(string Email, string Senha);

public record RefreshRequest(string RefreshToken);

public record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiraEm);

public record AgendaItem(
    int EncontroId,
    int ProgramacaoId,
    string Data,
    string HoraInicio,
    string HoraFim,
    int DuracaoMinutos,
    int Situacao,
    string? CursoNome,
    string? DisciplinaNome,
    string? TurmaCodigo,
    string? InstrutorNome,
    string? AmbienteNome)
{
    [JsonIgnore]
    public DateOnly DataDateOnly => DateOnly.TryParse(Data, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
        ? data
        : DateOnly.FromDateTime(DateTime.Today);

    [JsonIgnore]
    public string DataFormatada => DataDateOnly.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"));

    [JsonIgnore]
    public string HorarioFormatado =>
        $"{HoraInicio[..Math.Min(5, HoraInicio.Length)]} - {HoraFim[..Math.Min(5, HoraFim.Length)]}";

    [JsonIgnore]
    public string PeriodoFormatado => $"{DataFormatada} · {HorarioFormatado}";

    [JsonIgnore]
    public string SituacaoDescricao => Situacao switch
    {
        1 => "Programada",
        2 => "Realizada",
        3 => "Cancelada",
        4 => "Remarcada",
        5 => "Pendente",
        _ => Situacao.ToString()
    };

    [JsonIgnore]
    public string LocalResumo => string.Join(
        " · ",
        new[]
        {
            string.IsNullOrWhiteSpace(TurmaCodigo) ? null : $"Turma {TurmaCodigo}",
            InstrutorNome,
            AmbienteNome
        }.Where(valor => !string.IsNullOrWhiteSpace(valor)));
}

public record Programacao(
    int Id,
    int CursoId,
    int ModuloId,
    int DisciplinaId,
    int TurmaId,
    int? InstrutorId,
    int? AmbienteId,
    string DataInicial,
    string DataFinal,
    List<int> DiasSemana,
    string HoraInicio,
    string HoraFim);

public record Encontro(
    int Id,
    int ProgramacaoId,
    string Data,
    string HoraInicio,
    string HoraFim,
    int DuracaoMinutos,
    int? InstrutorId,
    int? AmbienteId,
    int Situacao,
    bool Fixo = false)
{
    [JsonIgnore]
    public string DataFormatada => DateTime.TryParse(Data, out var data) ? data.ToString("dd/MM/yyyy") : Data;

    [JsonIgnore]
    public string HorarioFormatado => $"{HoraInicio[..Math.Min(5, HoraInicio.Length)]} - {HoraFim[..Math.Min(5, HoraFim.Length)]}";

    [JsonIgnore]
    public string DuracaoTexto => $"{DuracaoMinutos} min";

    [JsonIgnore]
    public string OrigemDataTexto => Fixo ? "Data fixada manualmente" : string.Empty;

    [JsonIgnore]
    public string SituacaoDescricao => Situacao switch
    {
        1 => "Programada",
        2 => "Realizada",
        3 => "Cancelada",
        4 => "Remarcada",
        5 => "Pendente",
        _ => Situacao.ToString()
    };
}

public record PreviaEncontroItem(
    int DisciplinaId,
    string Data,
    string HoraInicio,
    string HoraFim,
    int DuracaoMinutos);

public record PreviaReorganizacaoProgramacao(
    int ProgramacaoId,
    int DisciplinaId,
    bool Completa,
    List<Encontro> EncontrosReorganizados,
    List<PreviaEncontroItem> EncontrosCriados,
    int EncontrosRealizadosPreservados,
    int EncontrosCanceladosPreservados,
    string DataInicial,
    string DataFinal,
    List<string> Avisos,
    List<string> Erros,
    int EncontrosFixadosPreservados = 0);

public record PreviaReorganizacao(
    bool Completa,
    List<PreviaReorganizacaoProgramacao> Programacoes,
    List<string> Erros);

public record ReorganizacaoProgramacaoResultado(
    int ProgramacaoId,
    int DisciplinaId,
    int EncontrosReorganizados,
    int EncontrosCriados,
    int EncontrosCanceladosPreservados,
    string DataInicial,
    string DataFinal,
    int EncontrosFixadosPreservados = 0);

public record ConfirmacaoReorganizacao(
    int ProgramacaoId,
    List<ReorganizacaoProgramacaoResultado> Programacoes);

public record Instrutor(
    int Id,
    string NomeCompleto,
    string? TelefonePessoal,
    string? TelefoneAdicional,
    string? EmailPessoal,
    string? EmailCorporativo,
    string? Escolaridade,
    bool PossuiCertificacoes,
    int Situacao,
    List<int>? DisciplinasAptas = null)
{
    [JsonIgnore]
    public IReadOnlyList<int> DisciplinasAptasIds => DisciplinasAptas ?? [];

    [JsonIgnore]
    public string ContatoResumo
    {
        get
        {
            var contatos = new[] { EmailCorporativo, EmailPessoal, TelefonePessoal, TelefoneAdicional }
                .Where(valor => !string.IsNullOrWhiteSpace(valor));
            return string.Join(" · ", contatos);
        }
    }

    [JsonIgnore]
    public string SituacaoDescricao => Situacao == 1 ? "Ativo" : "Inativo";
}

public record Turma(
    int Id,
    string Codigo,
    int CursoId,
    int? PeriodoLetivoId,
    string DataInicio,
    string DataFim,
    int QuantidadeAlunos,
    int Situacao);

public record Disciplina(
    int Id,
    int ModuloId,
    string Nome,
    string? Descricao,
    int CargaHoraria,
    int Situacao,
    int? DuracaoPadraoMinutos,
    int? DuracaoEspecificaMinutos);

public record Curso(
    int Id,
    string Nome,
    string? Descricao,
    int CargaHorariaTotal,
    int Situacao);

public record SistemaInformacoes(
    string Nome,
    string Descricao,
    string VersaoApi,
    string Ambiente,
    SistemaLicenca Licenca,
    SistemaDireitosAutorais DireitosAutorais,
    string? RepositorioUrl,
    List<SistemaTecnologia> Tecnologias);

public record SistemaLicenca(
    string Nome,
    string Identificador,
    string Url,
    string Resumo);

public record SistemaDireitosAutorais(
    string Titular,
    int Ano,
    string Texto);

public record SistemaTecnologia(
    string Nome,
    string Versao);
