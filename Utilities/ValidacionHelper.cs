using System;
using System.Linq;

namespace BibliotecaAvalonia.Utilities;

/// <summary>
/// Funciones de validación reutilizables.
/// </summary>
public static class ValidacionHelper
{
    private static readonly int AñoMin = 1500;

    // ─────────────────────────────────────────────────────────────
    // ISBN-10
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Valida un ISBN-10: 10 dígitos, suma de productos (10..1) múltiplo de 11.
    /// </summary>
    /// <param name="isbn">Cadena de exactamente 10 dígitos.</param>
    /// <returns>True si el ISBN es válido.</returns>
    public static bool ValidarIsbn(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return false;
        isbn = isbn.Replace("-", "").Replace(" ", "");
        if (isbn.Length != 10) return false;
        if (!isbn[..9].All(char.IsDigit)) return false;
        // El último carácter puede ser 'X' (representa 10)
        if (!char.IsDigit(isbn[9]) && isbn[9] != 'X' && isbn[9] != 'x') return false;

        int suma = 0;
        for (int i = 0; i < 9; i++)
            suma += (isbn[i] - '0') * (10 - i);
        suma += isbn[9] == 'X' || isbn[9] == 'x' ? 10 : isbn[9] - '0';

        return suma % 11 == 0;
    }

    // ─────────────────────────────────────────────────────────────
    // Año
    // ─────────────────────────────────────────────────────────────

    /// <summary>Valida que el año esté entre 1500 y el año actual.</summary>
    public static bool ValidarAnio(int anio) =>
        anio >= AñoMin && anio <= DateTime.Today.Year;

    // ─────────────────────────────────────────────────────────────
    // Título
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Formatea un título: elimina espacios al inicio/fin y pone la primera letra en mayúsculas.
    /// </summary>
    public static string FormatearTitulo(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
        texto = texto.Trim();
        return char.ToUpper(texto[0]) + texto[1..];
    }

    // ─────────────────────────────────────────────────────────────
    // Nota
    // ─────────────────────────────────────────────────────────────

    /// <summary>Valida que la nota esté entre 0 y 10.</summary>
    public static bool ValidarNota(double nota) => nota >= 0 && nota <= 10;
}
