using System;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Audiolibro: valorable pero no prestable.
/// Tiene fecha de inicio y fin de disponibilidad para descarga.
/// </summary>
public class Audiolibro : Valorable
{
    public string Autor { get; set; } = string.Empty;
    public DateTime FechaInicioDisponibilidad { get; set; }
    public DateTime FechaFinDisponibilidad { get; set; }

    public Audiolibro() { }

    public Audiolibro(string titulo, int anio, DateTime fechaAdquisicion,
        string autor, DateTime fechaInicio, DateTime fechaFin)
        : base(titulo, anio, fechaAdquisicion)
    {
        Autor = autor;
        FechaInicioDisponibilidad = fechaInicio;
        FechaFinDisponibilidad = fechaFin;
    }

    public override string TipoArticulo => "Audiolibro";

    /// <summary>Indica si el audiolibro está disponible para descargar hoy.</summary>
    public bool EstaDisponible =>
        DateTime.Today >= FechaInicioDisponibilidad && DateTime.Today <= FechaFinDisponibilidad;

    public override string ToString() =>
        $"[Audiolibro] {Titulo} ({Anio}) - {Autor}" +
        $" | {(EstaDisponible ? "Disponible" : "No disponible")}" +
        $" | Desde: {FechaInicioDisponibilidad:dd/MM/yyyy} Hasta: {FechaFinDisponibilidad:dd/MM/yyyy}" +
        $" | Media: {(ValoracionMedia.HasValue ? ValoracionMedia.Value.ToString("F1") : "Sin valoraciones")}";
}
