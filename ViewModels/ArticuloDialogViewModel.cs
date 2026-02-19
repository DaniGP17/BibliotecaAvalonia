using System;
using CommunityToolkit.Mvvm.ComponentModel;
using BibliotecaAvalonia.Models;

namespace BibliotecaAvalonia.ViewModels;

/// <summary>
/// ViewModel para el diálogo de creación/edición de artículos.
/// </summary>
public partial class ArticuloDialogViewModel : ViewModelBase
{
    public string[] TiposDisponibles { get; } = ["Libro", "Audiolibro"];

    [ObservableProperty]
    private string _tipoSeleccionado = "Libro";

    [ObservableProperty]
    private string _titulo = string.Empty;

    [ObservableProperty]
    private int _anio = DateTime.Today.Year;

    [ObservableProperty]
    private DateTime _fechaAdquisicion = DateTime.Today;

    [ObservableProperty]
    private string _autor = string.Empty;

    // Campos de Libro
    [ObservableProperty]
    private string _isbn = string.Empty;

    // Campos de Audiolibro
    [ObservableProperty]
    private DateTime _fechaInicio = DateTime.Today;

    [ObservableProperty]
    private DateTime _fechaFin = DateTime.Today.AddYears(1);

    [ObservableProperty]
    private bool _esEdicion = false;

    public string TituloDialogo => EsEdicion ? "Editar artículo" : "Nuevo artículo";

    // Constructor vacío: nuevo artículo
    public ArticuloDialogViewModel() { }

    // Constructor con artículo existente: edición
    public ArticuloDialogViewModel(Articulo art)
    {
        EsEdicion = true;
        TipoSeleccionado = art.TipoArticulo;
        Titulo = art.Titulo;
        Anio = art.Anio;
        FechaAdquisicion = art.FechaAdquisicion;

        if (art is Libro l)
        {
            Autor = l.Autor;
            Isbn = l.Isbn;
        }
        else if (art is Audiolibro a)
        {
            Autor = a.Autor;
            FechaInicio = a.FechaInicioDisponibilidad;
            FechaFin = a.FechaFinDisponibilidad;
        }
    }
}
