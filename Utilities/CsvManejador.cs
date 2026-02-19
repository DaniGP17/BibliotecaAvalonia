using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using BibliotecaAvalonia.Models;

namespace BibliotecaAvalonia.Utilities;

/// <summary>
/// Utilidad para exportar e importar el catálogo a/desde CSV.
/// </summary>
public static class CsvManejador
{
    // ─────────────────────────────────────────────────────────────
    // Exportar
    // ─────────────────────────────────────────────────────────────

    /// <summary>Exporta todos los artículos a un archivo CSV.</summary>
    public static void ExportarCatalogo(IEnumerable<Articulo> articulos, string rutaArchivo)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        };

        using var writer = new StreamWriter(rutaArchivo, false, System.Text.Encoding.UTF8);
        using var csv = new CsvWriter(writer, config);

        // Cabecera manual (superset de campos)
        csv.WriteField("Id");
        csv.WriteField("Tipo");
        csv.WriteField("Titulo");
        csv.WriteField("Anio");
        csv.WriteField("FechaAdquisicion");
        csv.WriteField("Autor");
        csv.WriteField("Isbn");
        csv.WriteField("EstaPrestado");
        csv.WriteField("FechaInicioDisponibilidad");
        csv.WriteField("FechaFinDisponibilidad");
        csv.WriteField("ValoracionMedia");
        csv.NextRecord();

        foreach (var art in articulos)
        {
            csv.WriteField(art.Id);
            csv.WriteField(art.TipoArticulo);
            csv.WriteField(art.Titulo);
            csv.WriteField(art.Anio);
            csv.WriteField(art.FechaAdquisicion.ToString("yyyy-MM-dd"));

            if (art is Libro libro)
            {
                csv.WriteField(libro.Autor);
                csv.WriteField(libro.Isbn);
                csv.WriteField(libro.EstaPrestado);
                csv.WriteField("");
                csv.WriteField("");
                csv.WriteField(libro.ValoracionMedia?.ToString("F2", CultureInfo.InvariantCulture) ?? "");
            }
            else if (art is Audiolibro audio)
            {
                csv.WriteField(audio.Autor);
                csv.WriteField("");
                csv.WriteField("");
                csv.WriteField(audio.FechaInicioDisponibilidad.ToString("yyyy-MM-dd"));
                csv.WriteField(audio.FechaFinDisponibilidad.ToString("yyyy-MM-dd"));
                csv.WriteField(audio.ValoracionMedia?.ToString("F2", CultureInfo.InvariantCulture) ?? "");
            }

            csv.NextRecord();
        }
    }

    // ─────────────────────────────────────────────────────────────
    // Importar
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Importa artículos desde un CSV (sin Id ni valoraciones: esos se generan al insertar en BD).
    /// </summary>
    public static List<Articulo> ImportarCatalogo(string rutaArchivo)
    {
        var lista = new List<Articulo>();
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null
        };

        using var reader = new StreamReader(rutaArchivo, System.Text.Encoding.UTF8);
        using var csv = new CsvReader(reader, config);

        csv.Read();
        csv.ReadHeader();

        while (csv.Read())
        {
            string tipo = csv.GetField("Tipo") ?? "";
            string titulo = csv.GetField("Titulo") ?? "";
            int anio = int.TryParse(csv.GetField("Anio"), out var a) ? a : DateTime.Today.Year;
            DateTime fechaAdq = DateTime.TryParse(csv.GetField("FechaAdquisicion"), out var fd) ? fd : DateTime.Today;
            string autor = csv.GetField("Autor") ?? "";

            if (tipo == "Libro")
            {
                string isbn = csv.GetField("Isbn") ?? "";
                lista.Add(new Libro(titulo, anio, fechaAdq, isbn, autor));
            }
            else if (tipo == "Audiolibro")
            {
                DateTime inicio = DateTime.TryParse(csv.GetField("FechaInicioDisponibilidad"), out var fi) ? fi : DateTime.Today;
                DateTime fin = DateTime.TryParse(csv.GetField("FechaFinDisponibilidad"), out var ff) ? ff : DateTime.Today.AddYears(1);
                lista.Add(new Audiolibro(titulo, anio, fechaAdq, autor, inicio, fin));
            }
        }

        return lista;
    }
}
