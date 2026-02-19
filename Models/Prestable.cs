using System;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Clase abstracta para artículos prestables.
/// Todos comparten el número máximo de días de préstamo.
/// </summary>
public abstract class Prestable : Valorable
{
    /// <summary>Número máximo de días de préstamo (compartido por todos los prestables).</summary>
    public static int MaxDiasPrestamo { get; set; } = 31;

    public bool EstaPrestado { get; set; } = false;

    protected Prestable() { }

    protected Prestable(string titulo, int anio, DateTime fechaAdquisicion)
        : base(titulo, anio, fechaAdquisicion) { }
}
