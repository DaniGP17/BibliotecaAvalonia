using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BibliotecaAvalonia.Controllers;
using BibliotecaAvalonia.Models;

namespace BibliotecaAvalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ControladorBiblioteca _controlador;

    // ─── Colección observable del catálogo ───────────────────────
    public ObservableCollection<ArticuloRowViewModel> Catalogo { get; } = new();

    [ObservableProperty]
    private ArticuloRowViewModel? _articuloSeleccionado;

    [ObservableProperty]
    private string _textoBusqueda = string.Empty;

    [ObservableProperty]
    private string _filtroTipo = "Todos";

    [ObservableProperty]
    private string _mensajeEstado = string.Empty;

    public string[] TiposFiltro { get; } = ["Todos", "Libro", "Audiolibro"];

    // Eventos para solicitar apertura de diálogos desde la vista
    public event Func<ArticuloDialogViewModel, Task<bool>>? SolicitarDialogoArticulo;
    public event Func<ValoracionDialogViewModel, Task<bool>>? SolicitarDialogoValoracion;
    public event Func<ValoracionesListViewModel, Task>? SolicitarVerValoraciones;
    public event Func<string, Task<string?>>? SolicitarRutaGuardar;
    public event Func<string, Task<string?>>? SolicitarRutaAbrir;
    public event Func<string, string, Task>? SolicitarMensaje;

    public MainWindowViewModel()
    {
        string rutaBD = System.IO.Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "biblioteca.db");
        _controlador = new ControladorBiblioteca(rutaBD);
        CargarCatalogo();
    }

    // ─── Cargar / Refrescar ──────────────────────────────────────

    private void CargarCatalogo()
    {
        var articulos = _controlador.ObtenerTodos();
        Catalogo.Clear();
        foreach (var a in articulos)
            Catalogo.Add(new ArticuloRowViewModel(a));
    }

    // ─── Buscar ──────────────────────────────────────────────────

    [RelayCommand]
    private void Buscar()
    {
        try
        {
            string[]? titulos = string.IsNullOrWhiteSpace(TextoBusqueda)
                ? null
                : new[] { TextoBusqueda };

            var filtros = new System.Collections.Generic.Dictionary<string, object>();
            if (FiltroTipo != "Todos")
                filtros["tipo"] = FiltroTipo;

            var resultados = _controlador.BuscarItems(titulos, filtros.Count > 0 ? filtros : null);
            Catalogo.Clear();
            foreach (var a in resultados)
                Catalogo.Add(new ArticuloRowViewModel(a));

            MensajeEstado = $"{resultados.Count} resultado(s) encontrado(s).";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error al buscar: {ex.Message}";
        }
    }

    [RelayCommand]
    private void LimpiarBusqueda()
    {
        TextoBusqueda = string.Empty;
        FiltroTipo = "Todos";
        CargarCatalogo();
        MensajeEstado = string.Empty;
    }

    // ─── Crear artículo ──────────────────────────────────────────

    [RelayCommand]
    private async Task CrearArticulo()
    {
        if (SolicitarDialogoArticulo == null) return;

        var vm = new ArticuloDialogViewModel();
        bool ok = await SolicitarDialogoArticulo(vm);
        if (!ok) return;

        try
        {
            if (vm.TipoSeleccionado == "Libro")
            {
                _controlador.AnadirLibro(
                    vm.Titulo, vm.Anio, vm.FechaAdquisicion,
                    vm.Isbn, vm.Autor);
            }
            else
            {
                _controlador.AnadirAudiolibro(
                    vm.Titulo, vm.Anio, vm.FechaAdquisicion,
                    vm.Autor, vm.FechaInicio, vm.FechaFin);
            }

            CargarCatalogo();
            MensajeEstado = "Artículo creado correctamente.";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error: {ex.Message}";
            if (SolicitarMensaje != null)
                await SolicitarMensaje("Error al crear artículo", ex.Message);
        }
    }

    // ─── Editar artículo ─────────────────────────────────────────

    [RelayCommand]
    private async Task EditarArticulo()
    {
        if (ArticuloSeleccionado == null)
        {
            MensajeEstado = "Selecciona un artículo primero.";
            return;
        }
        if (SolicitarDialogoArticulo == null) return;

        var art = ArticuloSeleccionado.Articulo;
        var vm = new ArticuloDialogViewModel(art);
        bool ok = await SolicitarDialogoArticulo(vm);
        if (!ok) return;

        try
        {
            art.Titulo = vm.Titulo;
            art.Anio = vm.Anio;
            art.FechaAdquisicion = vm.FechaAdquisicion;

            if (art is Libro libro)
            {
                libro.Isbn = vm.Isbn;
                libro.Autor = vm.Autor;
                _controlador.EditarLibro(libro);
            }
            else if (art is Audiolibro audio)
            {
                audio.Autor = vm.Autor;
                audio.FechaInicioDisponibilidad = vm.FechaInicio;
                audio.FechaFinDisponibilidad = vm.FechaFin;
                _controlador.EditarAudiolibro(audio);
            }

            CargarCatalogo();
            MensajeEstado = "Artículo actualizado correctamente.";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error: {ex.Message}";
            if (SolicitarMensaje != null)
                await SolicitarMensaje("Error al editar", ex.Message);
        }
    }

    // ─── Eliminar artículo ───────────────────────────────────────

    [RelayCommand]
    private async Task EliminarArticulo()
    {
        if (ArticuloSeleccionado == null)
        {
            MensajeEstado = "Selecciona un artículo primero.";
            return;
        }

        _controlador.EliminarArticulo(ArticuloSeleccionado.Articulo.Id);
        CargarCatalogo();
        MensajeEstado = "Artículo eliminado.";
        await Task.CompletedTask;
    }

    // ─── Préstamo ────────────────────────────────────────────────

    [RelayCommand]
    private async Task GestionarPrestamo()
    {
        if (ArticuloSeleccionado?.Articulo is not Libro libro)
        {
            MensajeEstado = "Selecciona un libro para gestionar el préstamo.";
            return;
        }

        try
        {
            if (libro.EstaPrestado)
                _controlador.DevolverLibro(libro);
            else
                _controlador.PrestarLibro(libro);

            CargarCatalogo();
            MensajeEstado = libro.EstaPrestado
                ? $"Libro '{libro.Titulo}' marcado como prestado."
                : $"Libro '{libro.Titulo}' devuelto.";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error: {ex.Message}";
        }
        await Task.CompletedTask;
    }

    // ─── Valoraciones ────────────────────────────────────────────

    [RelayCommand]
    private async Task AnadirValoracion()
    {
        if (ArticuloSeleccionado == null)
        {
            MensajeEstado = "Selecciona un artículo primero.";
            return;
        }

        if (ArticuloSeleccionado.Articulo is not Valorable)
        {
            MensajeEstado = "Este artículo no admite valoraciones.";
            return;
        }

        if (SolicitarDialogoValoracion == null) return;

        var vm = new ValoracionDialogViewModel();
        bool ok = await SolicitarDialogoValoracion(vm);
        if (!ok) return;

        try
        {
            _controlador.AnadirValoracion(
                ArticuloSeleccionado.Articulo,
                vm.IdentificadorUsuario,
                vm.Nota,
                vm.Comentario,
                vm.PalabrasClave);

            CargarCatalogo();
            MensajeEstado = "Valoración añadida correctamente.";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error: {ex.Message}";
            if (SolicitarMensaje != null)
                await SolicitarMensaje("Error al añadir valoración", ex.Message);
        }
    }

    [RelayCommand]
    private async Task VerValoraciones()
    {
        if (ArticuloSeleccionado == null)
        {
            MensajeEstado = "Selecciona un artículo primero.";
            return;
        }

        if (SolicitarVerValoraciones == null) return;

        var vals = _controlador.ObtenerValoraciones(ArticuloSeleccionado.Articulo.Id);
        var vm = new ValoracionesListViewModel(ArticuloSeleccionado.Titulo, vals);
        await SolicitarVerValoraciones(vm);
    }

    // ─── Exportar CSV ────────────────────────────────────────────

    [RelayCommand]
    private async Task ExportarCsv()
    {
        if (SolicitarRutaGuardar == null) return;

        string? ruta = await SolicitarRutaGuardar("catalogo.csv");
        if (string.IsNullOrWhiteSpace(ruta)) return;

        try
        {
            _controlador.ExportarCsv(ruta);
            MensajeEstado = $"Catálogo exportado a {ruta}";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error al exportar: {ex.Message}";
        }
    }

    // ─── Importar CSV ────────────────────────────────────────────

    [RelayCommand]
    private async Task ImportarCsv()
    {
        if (SolicitarRutaAbrir == null) return;

        string? ruta = await SolicitarRutaAbrir("*.csv");
        if (string.IsNullOrWhiteSpace(ruta)) return;

        try
        {
            int n = _controlador.ImportarCsv(ruta);
            CargarCatalogo();
            MensajeEstado = $"Importados {n} artículo(s) desde {ruta}";
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error al importar: {ex.Message}";
        }
    }
}
