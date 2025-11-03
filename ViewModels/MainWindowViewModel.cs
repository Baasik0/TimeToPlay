using MiPrograma.Models;
using ReactiveUI;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiPrograma.ViewModels
{
    public class MainWindowViewModel : ReactiveObject
    {
        public ObservableCollection<Juego> Juegos { get; }

        private readonly string rutaArchivo = "juegos.json";

        private bool _mostrarNombres = true;
        public bool MostrarNombres
        {
            get => _mostrarNombres;
            set => this.RaiseAndSetIfChanged(ref _mostrarNombres, value);
        }

        public MainWindowViewModel()
        {
            Juegos = new ObservableCollection<Juego>();
            CargarJuegos();
            MostrarNombres = false;
        }

        private void CargarJuegos()
        {
            try
            {
                if (!File.Exists(rutaArchivo))
                    return;

                var json = File.ReadAllText(rutaArchivo);
                var lista = JsonSerializer.Deserialize<List<Juego>>(json);

                if (lista == null)
                    return;

                foreach (var j in lista)
                    Juegos.Add(j);
            }
            catch
            {
            }
        }

        public async Task AddGameAsync(Juego juego)
        {
            if (juego == null)
                return;

            Juegos.Add(juego);
            await GuardarJuegosAsync();
        }

        private async Task GuardarJuegosAsync()
        {
            try
            {
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(Juegos, opciones);
                await File.WriteAllTextAsync(rutaArchivo, json);
            }
            catch { }
        }
    }
}
