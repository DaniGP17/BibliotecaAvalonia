using System;
using System.Collections.Generic;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Clase base abstracta para todos los artículos de la biblioteca.
/// </summary>
public abstract class Articulo
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public DateTime FechaAdquisicion { get; set; }

    protected Articulo() { }

    protected Articulo(string titulo, int anio, DateTime fechaAdquisicion)
    {
        Titulo = titulo;
        Anio = anio;
        FechaAdquisicion = fechaAdquisicion;
    }

    /// <summary>Tipo legible del artículo (Libro / Audiolibro).</summary>
    public abstract string TipoArticulo { get; }

    public override string ToString() => $"[{TipoArticulo}] {Titulo} ({Anio})";
}
