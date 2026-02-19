using System.Collections.Generic;
using System.Collections.ObjectModel;
using BibliotecaAvalonia.Models;

namespace BibliotecaAvalonia.ViewModels;

/// <summary>
/// ViewModel para el diálogo de listado de valoraciones de un artículo.
/// </summary>
public class ValoracionesListViewModel : ViewModelBase
{
    public string TituloArticulo { get; }
    public ObservableCollection<Valoracion> Valoraciones { get; }

    public ValoracionesListViewModel(string tituloArticulo, IEnumerable<Valoracion> vals)
    {
        TituloArticulo = tituloArticulo;
        Valoraciones = new ObservableCollection<Valoracion>(vals);
    }
}
