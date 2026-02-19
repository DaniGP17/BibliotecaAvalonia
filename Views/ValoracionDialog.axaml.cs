using Avalonia.Controls;
using Avalonia.Interactivity;
using BibliotecaAvalonia.ViewModels;

namespace BibliotecaAvalonia.Views;

public partial class ValoracionDialog : Window
{
    public ValoracionDialog()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        BtnAceptar.Click += (s, _) => Close(true);
        BtnCancelar.Click += (s, _) => Close(false);
    }

    public static async System.Threading.Tasks.Task<bool> MostrarAsync(
        Window owner, ValoracionDialogViewModel vm)
    {
        var dlg = new ValoracionDialog { DataContext = vm };
        return await dlg.ShowDialog<bool>(owner);
    }
}
