using System;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Libro: es prestable y valorable. Tiene ISBN-10.
/// Solo existe 1 ejemplar por libro.
/// </summary>
public class Libro : Prestable
{
    public string Isbn { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;

    public Libro() { }

    public Libro(string titulo, int anio, DateTime fechaAdquisicion, string isbn, string autor)
        : base(titulo, anio, fechaAdquisicion)
    {
        Isbn = isbn;
        Autor = autor;
    }

    public override string TipoArticulo => "Libro";

    public override string ToString() =>
        $"[Libro] {Titulo} ({Anio}) - {Autor} | ISBN: {Isbn}" +
        $" | {(EstaPrestado ? "Prestado" : "Disponible")}" +
        $" | Media: {(ValoracionMedia.HasValue ? ValoracionMedia.Value.ToString("F1") : "Sin valoraciones")}";
}
