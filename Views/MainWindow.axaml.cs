using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using BibliotecaAvalonia.ViewModels;

namespace BibliotecaAvalonia.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        if (DataContext is MainWindowViewModel vm)
        {
            // Diálogo artículo
            vm.SolicitarDialogoArticulo += async (artVm) =>
                await ArticuloDialog.MostrarAsync(this, artVm);

            // Diálogo valoración
            vm.SolicitarDialogoValoracion += async (valVm) =>
                await ValoracionDialog.MostrarAsync(this, valVm);

            // Ver valoraciones
            vm.SolicitarVerValoraciones += async (listVm) =>
                await ValoracionesListDialog.MostrarAsync(this, listVm);

            // Guardar archivo (exportar CSV)
            vm.SolicitarRutaGuardar += async (sugerido) =>
            {
                var options = new FilePickerSaveOptions
                {
                    Title = "Exportar catálogo",
                    SuggestedFileName = sugerido,
                    FileTypeChoices = new[]
                    {
                        new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } }
                    }
                };
                var archivo = await StorageProvider.SaveFilePickerAsync(options);
                return archivo?.TryGetLocalPath();
            };

            // Abrir archivo (importar CSV)
            vm.SolicitarRutaAbrir += async (_) =>
            {
                var options = new FilePickerOpenOptions
                {
                    Title = "Importar catálogo CSV",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } }
                    }
                };
                var archivos = await StorageProvider.OpenFilePickerAsync(options);
                return archivos.Count > 0 ? archivos[0].TryGetLocalPath() : null;
            };

            // Mostrar mensaje de error
            vm.SolicitarMensaje += async (titulo, mensaje) =>
            {
                var dlg = new Window
                {
                    Title = titulo,
                    Width = 400,
                    SizeToContent = SizeToContent.Height,
                    CanResize = false,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Content = new StackPanel
                    {
                        Margin = new Avalonia.Thickness(20),
                        Spacing = 16,
                        Children =
                        {
                            new TextBlock
                            {
                                Text = mensaje,
                                TextWrapping = Avalonia.Media.TextWrapping.Wrap
                            },
                            new Button
                            {
                                Content = "Cerrar",
                                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
                            }
                        }
                    }
                };

                // Cerrar con botón
                var stack = (Avalonia.Controls.StackPanel)dlg.Content!;
                var btn = (Button)stack.Children[1];
                btn.Click += (s, _) => dlg.Close();

                await dlg.ShowDialog(this);
            };
        }
    }
}
