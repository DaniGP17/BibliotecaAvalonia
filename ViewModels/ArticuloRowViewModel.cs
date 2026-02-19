using System;
using BibliotecaAvalonia.Models;

namespace BibliotecaAvalonia.ViewModels;

/// <summary>
/// ViewModel de fila para mostrar un Artículo en el DataGrid del catálogo.
/// </summary>
public class ArticuloRowViewModel : ViewModelBase
{
    public Articulo Articulo { get; }

    public int Id => Articulo.Id;
    public string Tipo => Articulo.TipoArticulo;
    public string Titulo => Articulo.Titulo;
    public int Anio => Articulo.Anio;
    public string FechaAdquisicion => Articulo.FechaAdquisicion.ToString("dd/MM/yyyy");

    public string Autor => Articulo switch
    {
        Libro l => l.Autor,
        Audiolibro a => a.Autor,
        _ => ""
    };

    public string Isbn => Articulo is Libro libro ? libro.Isbn : "-";

    public string Estado => Articulo switch
    {
        Libro l => l.EstaPrestado ? "Prestado" : "Disponible",
        Audiolibro a => a.EstaDisponible ? "Disponible" : "No disponible",
        _ => ""
    };

    public string DisponibilidadAudio => Articulo is Audiolibro aud
        ? $"{aud.FechaInicioDisponibilidad:dd/MM/yyyy} – {aud.FechaFinDisponibilidad:dd/MM/yyyy}"
        : "-";

    public string ValoracionMedia => Articulo is Valorable v
        ? (v.ValoracionMedia.HasValue ? v.ValoracionMedia.Value.ToString("F1") : "—")
        : "-";

    public ArticuloRowViewModel(Articulo articulo) => Articulo = articulo;
}
