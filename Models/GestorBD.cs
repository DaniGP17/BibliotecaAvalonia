using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace BibliotecaAvalonia.Models;

/// <summary>
/// Gestiona la conexión y todas las operaciones CRUD sobre SQLite.
/// </summary>
public class GestorBD : IDisposable
{
    private readonly SqliteConnection _conexion;

    // ─────────────────────────────────────────────────────────────
    // Conexión
    // ─────────────────────────────────────────────────────────────

    /// <summary>Crea y retorna una conexión a la base de datos.</summary>
    public static SqliteConnection CrearConexionBD(string rutaBD)
    {
        var conexion = new SqliteConnection($"Data Source={rutaBD}");
        conexion.Open();
        return conexion;
    }

    public GestorBD(string rutaBD)
    {
        _conexion = CrearConexionBD(rutaBD);
        InicializarBD(_conexion);
    }

    // ─────────────────────────────────────────────────────────────
    // Inicialización
    // ─────────────────────────────────────────────────────────────

    /// <summary>Crea las tablas si no existen.</summary>
    public static void InicializarBD(SqliteConnection conexion)
    {
        using var cmd = conexion.CreateCommand();
        cmd.CommandText = @"
            PRAGMA journal_mode=WAL;

            CREATE TABLE IF NOT EXISTS Articulos (
                Id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                Tipo                    TEXT    NOT NULL,
                Titulo                  TEXT    NOT NULL,
                Anio                    INTEGER NOT NULL,
                FechaAdquisicion        TEXT    NOT NULL,
                Autor                   TEXT,
                -- Libro
                Isbn                    TEXT,
                EstaPrestado            INTEGER DEFAULT 0,
                -- Audiolibro
                FechaInicioDisponibilidad TEXT,
                FechaFinDisponibilidad    TEXT
            );

            CREATE TABLE IF NOT EXISTS Valoraciones (
                Id                    INTEGER PRIMARY KEY AUTOINCREMENT,
                ArticuloId            INTEGER NOT NULL,
                IdentificadorUsuario  TEXT    NOT NULL,
                Nota                  REAL    NOT NULL,
                Comentario            TEXT,
                PalabrasClave         TEXT,
                FOREIGN KEY (ArticuloId) REFERENCES Articulos(Id) ON DELETE CASCADE
            );
        ";
        cmd.ExecuteNonQuery();
    }

    // ─────────────────────────────────────────────────────────────
    // Artículos – CRUD
    // ─────────────────────────────────────────────────────────────

    public int InsertarLibro(Libro libro)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Articulos (Tipo, Titulo, Anio, FechaAdquisicion, Autor, Isbn, EstaPrestado)
            VALUES ('Libro', $titulo, $anio, $fecha, $autor, $isbn, $prestado);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$titulo", libro.Titulo);
        cmd.Parameters.AddWithValue("$anio", libro.Anio);
        cmd.Parameters.AddWithValue("$fecha", libro.FechaAdquisicion.ToString("o"));
        cmd.Parameters.AddWithValue("$autor", libro.Autor);
        cmd.Parameters.AddWithValue("$isbn", libro.Isbn);
        cmd.Parameters.AddWithValue("$prestado", libro.EstaPrestado ? 1 : 0);
        var id = (long)cmd.ExecuteScalar()!;
        libro.Id = (int)id;
        return (int)id;
    }

    public int InsertarAudiolibro(Audiolibro audio)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Articulos (Tipo, Titulo, Anio, FechaAdquisicion, Autor, FechaInicioDisponibilidad, FechaFinDisponibilidad)
            VALUES ('Audiolibro', $titulo, $anio, $fecha, $autor, $inicio, $fin);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$titulo", audio.Titulo);
        cmd.Parameters.AddWithValue("$anio", audio.Anio);
        cmd.Parameters.AddWithValue("$fecha", audio.FechaAdquisicion.ToString("o"));
        cmd.Parameters.AddWithValue("$autor", audio.Autor);
        cmd.Parameters.AddWithValue("$inicio", audio.FechaInicioDisponibilidad.ToString("o"));
        cmd.Parameters.AddWithValue("$fin", audio.FechaFinDisponibilidad.ToString("o"));
        var id = (long)cmd.ExecuteScalar()!;
        audio.Id = (int)id;
        return (int)id;
    }

    public void ActualizarLibro(Libro libro)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = @"
            UPDATE Articulos SET
                Titulo=$titulo, Anio=$anio, FechaAdquisicion=$fecha,
                Autor=$autor, Isbn=$isbn, EstaPrestado=$prestado
            WHERE Id=$id;";
        cmd.Parameters.AddWithValue("$id", libro.Id);
        cmd.Parameters.AddWithValue("$titulo", libro.Titulo);
        cmd.Parameters.AddWithValue("$anio", libro.Anio);
        cmd.Parameters.AddWithValue("$fecha", libro.FechaAdquisicion.ToString("o"));
        cmd.Parameters.AddWithValue("$autor", libro.Autor);
        cmd.Parameters.AddWithValue("$isbn", libro.Isbn);
        cmd.Parameters.AddWithValue("$prestado", libro.EstaPrestado ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public void ActualizarAudiolibro(Audiolibro audio)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = @"
            UPDATE Articulos SET
                Titulo=$titulo, Anio=$anio, FechaAdquisicion=$fecha,
                Autor=$autor,
                FechaInicioDisponibilidad=$inicio, FechaFinDisponibilidad=$fin
            WHERE Id=$id;";
        cmd.Parameters.AddWithValue("$id", audio.Id);
        cmd.Parameters.AddWithValue("$titulo", audio.Titulo);
        cmd.Parameters.AddWithValue("$anio", audio.Anio);
        cmd.Parameters.AddWithValue("$fecha", audio.FechaAdquisicion.ToString("o"));
        cmd.Parameters.AddWithValue("$autor", audio.Autor);
        cmd.Parameters.AddWithValue("$inicio", audio.FechaInicioDisponibilidad.ToString("o"));
        cmd.Parameters.AddWithValue("$fin", audio.FechaFinDisponibilidad.ToString("o"));
        cmd.ExecuteNonQuery();
    }

    public void EliminarArticulo(int id)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = "DELETE FROM Articulos WHERE Id=$id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Articulo> ObtenerTodos()
    {
        var lista = new List<Articulo>();
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = "SELECT * FROM Articulos ORDER BY Id;";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(LeerArticulo(reader));

        // Cargar valoraciones de golpe
        var vals = ObtenerTodasValoraciones();
        foreach (var art in lista)
        {
            if (art is Valorable v && vals.TryGetValue(art.Id, out var vlist))
                v.SetValoraciones(vlist);
        }
        return lista;
    }

    private static Articulo LeerArticulo(SqliteDataReader r)
    {
        string tipo = r.GetString(r.GetOrdinal("Tipo"));
        int id = r.GetInt32(r.GetOrdinal("Id"));
        string titulo = r.GetString(r.GetOrdinal("Titulo"));
        int anio = r.GetInt32(r.GetOrdinal("Anio"));
        var fechaAdq = DateTime.Parse(r.GetString(r.GetOrdinal("FechaAdquisicion")));
        string autor = r.IsDBNull(r.GetOrdinal("Autor")) ? "" : r.GetString(r.GetOrdinal("Autor"));

        if (tipo == "Libro")
        {
            string isbn = r.IsDBNull(r.GetOrdinal("Isbn")) ? "" : r.GetString(r.GetOrdinal("Isbn"));
            bool prestado = r.GetInt32(r.GetOrdinal("EstaPrestado")) == 1;
            return new Libro(titulo, anio, fechaAdq, isbn, autor) { Id = id, EstaPrestado = prestado };
        }
        else
        {
            var inicio = DateTime.Parse(r.GetString(r.GetOrdinal("FechaInicioDisponibilidad")));
            var fin = DateTime.Parse(r.GetString(r.GetOrdinal("FechaFinDisponibilidad")));
            return new Audiolibro(titulo, anio, fechaAdq, autor, inicio, fin) { Id = id };
        }
    }

    // ─────────────────────────────────────────────────────────────
    // Valoraciones
    // ─────────────────────────────────────────────────────────────

    public void InsertarValoracion(Valoracion v)
    {
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Valoraciones (ArticuloId, IdentificadorUsuario, Nota, Comentario, PalabrasClave)
            VALUES ($artId, $user, $nota, $comentario, $palabras);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$artId", v.ArticuloId);
        cmd.Parameters.AddWithValue("$user", v.IdentificadorUsuario);
        cmd.Parameters.AddWithValue("$nota", v.Nota);
        cmd.Parameters.AddWithValue("$comentario", (object?)v.Comentario ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$palabras", (object?)v.PalabrasClave ?? DBNull.Value);
        v.Id = (int)(long)cmd.ExecuteScalar()!;
    }

    public List<Valoracion> ObtenerValoraciones(int articuloId)
    {
        var lista = new List<Valoracion>();
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = "SELECT * FROM Valoraciones WHERE ArticuloId=$id;";
        cmd.Parameters.AddWithValue("$id", articuloId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(LeerValoracion(reader));
        return lista;
    }

    private Dictionary<int, List<Valoracion>> ObtenerTodasValoraciones()
    {
        var dic = new Dictionary<int, List<Valoracion>>();
        using var cmd = _conexion.CreateCommand();
        cmd.CommandText = "SELECT * FROM Valoraciones;";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var v = LeerValoracion(reader);
            if (!dic.ContainsKey(v.ArticuloId))
                dic[v.ArticuloId] = new List<Valoracion>();
            dic[v.ArticuloId].Add(v);
        }
        return dic;
    }

    private static Valoracion LeerValoracion(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        ArticuloId = r.GetInt32(r.GetOrdinal("ArticuloId")),
        IdentificadorUsuario = r.GetString(r.GetOrdinal("IdentificadorUsuario")),
        Nota = r.GetDouble(r.GetOrdinal("Nota")),
        Comentario = r.IsDBNull(r.GetOrdinal("Comentario")) ? null : r.GetString(r.GetOrdinal("Comentario")),
        PalabrasClave = r.IsDBNull(r.GetOrdinal("PalabrasClave")) ? null : r.GetString(r.GetOrdinal("PalabrasClave"))
    };

    // ─────────────────────────────────────────────────────────────
    // IDisposable
    // ─────────────────────────────────────────────────────────────

    public void Dispose() => _conexion.Dispose();
}
