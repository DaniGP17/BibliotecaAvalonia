using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BibliotecaAvalonia.ViewModels;

namespace BibliotecaAvalonia.Views;

public partial class ArticuloDialog : Window
{
    private bool _resultado = false;

    public ArticuloDialog()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // Mostrar/ocultar paneles según tipo seleccionado
        var vm = (ArticuloDialogViewModel)DataContext!;
        ActualizarPaneles(vm.TipoSeleccionado);

        vm.PropertyChanged += (s, args) =>
        {
            if (args.PropertyName == nameof(vm.TipoSeleccionado))
                ActualizarPaneles(vm.TipoSeleccionado);
        };

        BtnAceptar.Click += Aceptar;
        BtnCancelar.Click += Cancelar;
    }

    private void ActualizarPaneles(string tipo)
    {
        PanelLibro.IsVisible = tipo == "Libro";
        PanelAudio.IsVisible = tipo == "Audiolibro";
    }

    private void Aceptar(object? s, RoutedEventArgs e)
    {
        _resultado = true;
        Close(_resultado);
    }

    private void Cancelar(object? s, RoutedEventArgs e)
    {
        _resultado = false;
        Close(_resultado);
    }

    /// <summary>Abre el diálogo y retorna true si el usuario aceptó.</summary>
    public static async System.Threading.Tasks.Task<bool> MostrarAsync(
        Window owner, ArticuloDialogViewModel vm)
    {
        var dlg = new ArticuloDialog { DataContext = vm };
        var result = await dlg.ShowDialog<bool>(owner);
        return result;
    }
}
