using System;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Valoración de un artículo valorable.
/// </summary>
public class Valoracion
{
    public int Id { get; set; }
    public int ArticuloId { get; set; }

    /// <summary>Identificador del usuario que realiza la valoración.</summary>
    public string IdentificadorUsuario { get; set; } = string.Empty;

    /// <summary>Nota obligatoria entre 0 y 10.</summary>
    public double Nota { get; set; }

    /// <summary>Comentario opcional.</summary>
    public string? Comentario { get; set; }

    /// <summary>Palabras clave opcionales separadas por comas.</summary>
    public string? PalabrasClave { get; set; }

    public Valoracion() { }

    public Valoracion(string identificadorUsuario, double nota, string? comentario = null, string? palabrasClave = null)
    {
        if (nota < 0 || nota > 10)
            throw new ArgumentOutOfRangeException(nameof(nota), "La nota debe estar entre 0 y 10.");
        if (string.IsNullOrWhiteSpace(identificadorUsuario))
            throw new ArgumentException("El identificador de usuario es obligatorio.", nameof(identificadorUsuario));

        IdentificadorUsuario = identificadorUsuario;
        Nota = nota;
        Comentario = comentario;
        PalabrasClave = palabrasClave;
    }

    public override string ToString() =>
        $"Usuario: {IdentificadorUsuario} | Nota: {Nota}/10" +
        (string.IsNullOrWhiteSpace(Comentario) ? "" : $" | {Comentario}");
}
