using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BibliotecaAvalonia.Models;
using BibliotecaAvalonia.Utilities;

namespace BibliotecaAvalonia.Controllers;

/// <summary>
/// Controlador principal de la biblioteca.
/// Contiene toda la lógica de negocio (MVC – capa Controlador).
/// </summary>
public class ControladorBiblioteca : IDisposable
{
    private readonly GestorBD _bd;

    public ControladorBiblioteca(string rutaBD)
    {
        _bd = new GestorBD(rutaBD);
    }

    // ─────────────────────────────────────────────────────────────
    // Añadir artículos
    // ─────────────────────────────────────────────────────────────

    public Libro AnadirLibro(string titulo, int anio, DateTime fechaAdquisicion,
        string isbn, string autor)
    {
        titulo = ValidacionHelper.FormatearTitulo(titulo);
        ValidarCamposComunes(titulo, anio);

        if (!ValidacionHelper.ValidarIsbn(isbn))
            throw new ArgumentException("ISBN-10 inválido. Debe tener 10 dígitos y pasar la validación matemática.");

        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("El autor es obligatorio.");

        var libro = new Libro(titulo, anio, fechaAdquisicion, isbn, autor);
        _bd.InsertarLibro(libro);
        return libro;
    }

    public Audiolibro AnadirAudiolibro(string titulo, int anio, DateTime fechaAdquisicion,
        string autor, DateTime fechaInicio, DateTime fechaFin)
    {
        titulo = ValidacionHelper.FormatearTitulo(titulo);
        ValidarCamposComunes(titulo, anio);

        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("El autor es obligatorio.");
        if (fechaFin < fechaInicio)
            throw new ArgumentException("La fecha de fin debe ser posterior a la de inicio.");

        var audio = new Audiolibro(titulo, anio, fechaAdquisicion, autor, fechaInicio, fechaFin);
        _bd.InsertarAudiolibro(audio);
        return audio;
    }

    // ─────────────────────────────────────────────────────────────
    // Editar artículos
    // ─────────────────────────────────────────────────────────────

    public void EditarLibro(Libro libro)
    {
        libro.Titulo = ValidacionHelper.FormatearTitulo(libro.Titulo);
        ValidarCamposComunes(libro.Titulo, libro.Anio);

        if (!ValidacionHelper.ValidarIsbn(libro.Isbn))
            throw new ArgumentException("ISBN-10 inválido.");
        if (string.IsNullOrWhiteSpace(libro.Autor))
            throw new ArgumentException("El autor es obligatorio.");

        _bd.ActualizarLibro(libro);
    }

    public void EditarAudiolibro(Audiolibro audio)
    {
        audio.Titulo = ValidacionHelper.FormatearTitulo(audio.Titulo);
        ValidarCamposComunes(audio.Titulo, audio.Anio);

        if (string.IsNullOrWhiteSpace(audio.Autor))
            throw new ArgumentException("El autor es obligatorio.");
        if (audio.FechaFinDisponibilidad < audio.FechaInicioDisponibilidad)
            throw new ArgumentException("La fecha de fin debe ser posterior a la de inicio.");

        _bd.ActualizarAudiolibro(audio);
    }

    // ─────────────────────────────────────────────────────────────
    // Eliminar
    // ─────────────────────────────────────────────────────────────

    public void EliminarArticulo(int id) => _bd.EliminarArticulo(id);

    // ─────────────────────────────────────────────────────────────
    // Listar / Buscar
    // ─────────────────────────────────────────────────────────────

    public List<Articulo> ObtenerTodos() => _bd.ObtenerTodos();

    /// <summary>
    /// Busca artículos según títulos y/o filtros opcionales.
    /// Filtros admitidos (clave → valor):
    ///   "autor", "anio" (int), "tipo" ("Libro"/"Audiolibro"), "disponible" (bool), "prestado" (bool)
    /// </summary>
    public List<Articulo> BuscarItems(
        IEnumerable<string>? titulos = null,
        Dictionary<string, object>? filtros = null)
    {
        var todos = _bd.ObtenerTodos();
        IEnumerable<Articulo> resultado = todos;

        // Filtro por títulos (cualquiera que coincida)
        var tituloList = titulos?.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        if (tituloList != null && tituloList.Count > 0)
        {
            resultado = resultado.Where(a =>
                tituloList.Any(t =>
                    a.Titulo.Contains(t, StringComparison.OrdinalIgnoreCase)));
        }

        if (filtros != null)
        {
            foreach (var (clave, valor) in filtros)
            {
                switch (clave.ToLowerInvariant())
                {
                    case "autor":
                        string autorFiltro = valor.ToString()!;
                        resultado = resultado.Where(a =>
                            (a is Libro l && l.Autor.Contains(autorFiltro, StringComparison.OrdinalIgnoreCase)) ||
                            (a is Audiolibro au && au.Autor.Contains(autorFiltro, StringComparison.OrdinalIgnoreCase)));
                        break;

                    case "anio":
                        int anioFiltro = Convert.ToInt32(valor);
                        resultado = resultado.Where(a => a.Anio == anioFiltro);
                        break;

                    case "tipo":
                        string tipoFiltro = valor.ToString()!;
                        resultado = resultado.Where(a =>
                            a.TipoArticulo.Equals(tipoFiltro, StringComparison.OrdinalIgnoreCase));
                        break;

                    case "disponible":
                        bool dispFiltro = Convert.ToBoolean(valor);
                        resultado = resultado.Where(a =>
                            a is Audiolibro aud && aud.EstaDisponible == dispFiltro);
                        break;

                    case "prestado":
                        bool prestFiltro = Convert.ToBoolean(valor);
                        resultado = resultado.Where(a =>
                            a is Libro lib && lib.EstaPrestado == prestFiltro);
                        break;
                }
            }
        }

        return resultado.ToList();
    }

    // ─────────────────────────────────────────────────────────────
    // Préstamos
    // ─────────────────────────────────────────────────────────────

    public void PrestarLibro(Libro libro)
    {
        if (libro.EstaPrestado)
            throw new InvalidOperationException("El libro ya está prestado.");
        libro.EstaPrestado = true;
        _bd.ActualizarLibro(libro);
    }

    public void DevolverLibro(Libro libro)
    {
        if (!libro.EstaPrestado)
            throw new InvalidOperationException("El libro no estaba prestado.");
        libro.EstaPrestado = false;
        _bd.ActualizarLibro(libro);
    }

    // ─────────────────────────────────────────────────────────────
    // Valoraciones
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Añade una valoración a un artículo valorable.
    /// </summary>
    /// <param name="articulo">Artículo a valorar (debe ser Valorable).</param>
    /// <param name="identificadorUsuario">Id de usuario (obligatorio).</param>
    /// <param name="nota">Nota 0-10 (obligatorio).</param>
    /// <param name="comentario">Comentario opcional.</param>
    /// <param name="palabrasClave">Palabras clave opcionales.</param>
    public Valoracion AnadirValoracion(Articulo articulo,
        string identificadorUsuario,
        double nota,
        string? comentario = null,
        string? palabrasClave = null)
    {
        if (articulo is not Valorable valorable)
            throw new InvalidOperationException("Este tipo de artículo no es valorable.");

        if (!ValidacionHelper.ValidarNota(nota))
            throw new ArgumentOutOfRangeException(nameof(nota), "La nota debe estar entre 0 y 10.");

        var v = new Valoracion(identificadorUsuario, nota, comentario, palabrasClave)
        {
            ArticuloId = articulo.Id
        };

        _bd.InsertarValoracion(v);
        valorable.AnadirValoracion(v);
        return v;
    }

    public List<Valoracion> ObtenerValoraciones(int articuloId) =>
        _bd.ObtenerValoraciones(articuloId);

    // ─────────────────────────────────────────────────────────────
    // CSV
    // ─────────────────────────────────────────────────────────────

    public void ExportarCsv(string rutaArchivo)
    {
        var todos = _bd.ObtenerTodos();
        CsvManejador.ExportarCatalogo(todos, rutaArchivo);
    }

    public int ImportarCsv(string rutaArchivo)
    {
        var articulos = CsvManejador.ImportarCatalogo(rutaArchivo);
        int count = 0;
        foreach (var art in articulos)
        {
            try
            {
                if (art is Libro l)
                    _bd.InsertarLibro(l);
                else if (art is Audiolibro a)
                    _bd.InsertarAudiolibro(a);
                count++;
            }
            catch { /* saltamos registros inválidos */ }
        }
        return count;
    }

    // ─────────────────────────────────────────────────────────────
    // Helpers privados
    // ─────────────────────────────────────────────────────────────

    private static void ValidarCamposComunes(string titulo, int anio)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título es obligatorio.");
        if (!ValidacionHelper.ValidarAnio(anio))
            throw new ArgumentOutOfRangeException(nameof(anio),
                $"El año debe estar entre 1500 y {DateTime.Today.Year}.");
    }

    public void Dispose() => _bd.Dispose();
}
