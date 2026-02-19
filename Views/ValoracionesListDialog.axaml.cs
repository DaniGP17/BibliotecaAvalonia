using Avalonia.Controls;
using Avalonia.Interactivity;
using BibliotecaAvalonia.ViewModels;

namespace BibliotecaAvalonia.Views;

public partial class ValoracionesListDialog : Window
{
    public ValoracionesListDialog()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        BtnCerrar.Click += (s, _) => Close();
    }

    public static async System.Threading.Tasks.Task MostrarAsync(
        Window owner, ValoracionesListViewModel vm)
    {
        var dlg = new ValoracionesListDialog { DataContext = vm };
        await dlg.ShowDialog(owner);
    }
}
