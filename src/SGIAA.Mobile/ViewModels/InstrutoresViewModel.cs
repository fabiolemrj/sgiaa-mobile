using System.Collections.ObjectModel;
using System.Windows.Input;
using SGIAA.Mobile.Models;
using SGIAA.Mobile.Services;

namespace SGIAA.Mobile.ViewModels;

public class InstrutoresViewModel : BaseViewModel
{
    private readonly CadastrosApiService _cadastros;

    public InstrutoresViewModel(CadastrosApiService cadastros)
    {
        _cadastros = cadastros;
        AtualizarCommand = new Command(async () => await CarregarAsync(), () => NaoEstaOcupado);
    }

    public ObservableCollection<Instrutor> Itens { get; } = [];

    public ICommand AtualizarCommand { get; }

    public async Task CarregarAsync()
    {
        await ExecutarAsync(async () =>
        {
            var instrutores = await _cadastros.ListarInstrutoresAsync(forcar: true);

            Itens.Clear();
            foreach (var instrutor in instrutores.OrderBy(i => i.NomeCompleto))
            {
                Itens.Add(instrutor);
            }
        });
    }
}
