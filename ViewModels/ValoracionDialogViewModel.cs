using CommunityToolkit.Mvvm.ComponentModel;

namespace BibliotecaAvalonia.ViewModels;

/// <summary>
/// ViewModel para el diálogo de añadir valoración.
/// </summary>
public partial class ValoracionDialogViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _identificadorUsuario = string.Empty;

    [ObservableProperty]
    private double _nota = 5.0;

    [ObservableProperty]
    private string _comentario = string.Empty;

    [ObservableProperty]
    private string _palabrasClave = string.Empty;
}
