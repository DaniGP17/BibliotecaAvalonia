using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Interfaz/clase abstracta para artículos que pueden recibir valoraciones.
/// </summary>
public abstract class Valorable : Articulo
{
    private readonly List<Valoracion> _valoraciones = new();
    public IReadOnlyList<Valoracion> Valoraciones => _valoraciones.AsReadOnly();

    protected Valorable() { }

    protected Valorable(string titulo, int anio, System.DateTime fechaAdquisicion)
        : base(titulo, anio, fechaAdquisicion) { }

    public void AnadirValoracion(Valoracion v) => _valoraciones.Add(v);
    public void SetValoraciones(IEnumerable<Valoracion> vals)
    {
        _valoraciones.Clear();
        _valoraciones.AddRange(vals);
    }

    /// <summary>Calcula la valoración media; null si no hay valoraciones.</summary>
    public double? ValoracionMedia =>
        _valoraciones.Count == 0 ? null : _valoraciones.Average(v => v.Nota);
}
