using System.Runtime.CompilerServices;
using SoundCore.EstructurasPropias;
using SoundCore.Modelos;
using SoundCore.Servicios;

namespace SoundCore.UI
{
    public partial class MainForm : Form
    {
        private readonly ListaSimpleEnlazada<Pista> _colaPropia = new();
        private readonly LinkedList<Pista> _colaLinkedList = new();
        private readonly List<Pista> _colaList = new();

        private int _contadorId = 1;
        private Pista? _pistaSonando = null;

        public MainForm()
        {
            InitializeComponent();
            CargarDatosSemilla();
            RefrescarVista();
        }

        private void CargarDatosSemilla()
        {
            var demo = new[]
            {
                new Pista(_contadorId++, "Strobe", "deadmau5", 128, 634),
                new Pista(_contadorId++, "Midnight City", "M83", 105, 243),
                new Pista(_contadorId++, "Animals", "Martin Garrix", 130, 304)
            };

            foreach (var p in demo)
            {
                _colaPropia.AgregarAlFinal(p);
                _colaLinkedList.AddLast(p);
                _colaList.Add(p);
            }
        }

        private bool IntentarCrearPistaDesdeFormulario(out Pista? pista)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show(
                    "Ingresa el título de la pista antes de agregarla a la cola.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTitulo.Focus();
                pista = null;
                return false;
            }

            string titulo = txtTitulo.Text.Trim();
            string artista = string.IsNullOrWhiteSpace(txtArtista.Text)
                ? "DJ Desconocido"
                : txtArtista.Text.Trim();
            int bpm = (int)numBpm.Value;
            int duracion = (int)numDuracion.Value;

            pista = new Pista(_contadorId++, titulo, artista, bpm, duracion);
            txtTitulo.Clear();
            txtArtista.Clear();
            txtTitulo.Focus();
            return true;
        }

        private void EstructuraActiva_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                RefrescarVista();
            }
        }

        private void btnEncolarFinal_Click(object? sender, EventArgs e)
        {
            if (!IntentarCrearPistaDesdeFormulario(out var pista) || pista == null)
                return;

            if (rbPropia.Checked)
                _colaPropia.AgregarAlFinal(pista);
            else if (rbLinkedList.Checked)
                _colaLinkedList.AddLast(pista);
            else
                _colaList.Add(pista);

            RefrescarVista();
        }

        private void btnReproducirSiguiente_Click(object? sender, EventArgs e)
        {
            if (!IntentarCrearPistaDesdeFormulario(out var pista) || pista == null)
                return;

            if (rbPropia.Checked)
            {
                _colaPropia.ReproducirSiguiente(pista);
            }
            else if (rbLinkedList.Checked)
            {
                if (_colaLinkedList.First == null)
                    _colaLinkedList.AddFirst(pista);
                else
                    _colaLinkedList.AddAfter(_colaLinkedList.First, pista);
            }
            else
            {
                if (_colaList.Count <= 1)
                    _colaList.Add(pista);
                else
                    _colaList.Insert(1, pista);
            }

            RefrescarVista();
        }

        private void btnAvanzar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (rbPropia.Checked)
                {
                    _pistaSonando = _colaPropia.AvanzarPista();
                }
                else if (rbLinkedList.Checked)
                {
                    if (_colaLinkedList.First == null)
                        throw new InvalidOperationException();
                    _pistaSonando = _colaLinkedList.First.Value;
                    _colaLinkedList.RemoveFirst();
                }
                else
                {
                    if (_colaList.Count == 0)
                        throw new InvalidOperationException();
                    _pistaSonando = _colaList[0];
                    _colaList.RemoveAt(0);
                }

                lblNowPlaying.Text = $"▶ Sonando: {_pistaSonando.Titulo} - {_pistaSonando.Artista} ({_pistaSonando.Bpm} BPM)";
                lblNowPlaying.ForeColor = Color.FromArgb(111, 179, 156);
                RefrescarVista();
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(
                    "No hay pistas pendientes en la cola.",
                    "Fin del Setlist",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnInvertir_Click(object? sender, EventArgs e)
        {
            if (rbPropia.Checked)
            {
                _colaPropia.Invertir();
            }
            else if (rbLinkedList.Checked)
            {
                var actual = _colaLinkedList.First;
                while (actual != null && actual.Next != null)
                {
                    var siguiente = actual.Next;
                    _colaLinkedList.Remove(siguiente);
                    _colaLinkedList.AddFirst(siguiente);
                }
            }
            else
            {
                _colaList.Reverse();
            }

            RefrescarVista();
        }

        private void btnOrdenarBpm_Click(object? sender, EventArgs e)
        {
            if (rbPropia.Checked)
            {
                var temporal = new ListaSimpleEnlazada<Pista>();
                foreach (var pista in _colaPropia)
                {
                    temporal.InsertarOrdenado(pista, (a, b) => a.Bpm.CompareTo(b.Bpm));
                }

                _colaPropia.Limpiar();
                foreach (var pista in temporal)
                {
                    _colaPropia.AgregarAlFinal(pista);
                }
            }
            else if (rbLinkedList.Checked)
            {
                var ordenadas = _colaLinkedList.OrderBy(p => p.Bpm).ToList();
                _colaLinkedList.Clear();
                foreach (var pista in ordenadas)
                {
                    _colaLinkedList.AddLast(pista);
                }
            }
            else
            {
                _colaList.Sort((a, b) => a.Bpm.CompareTo(b.Bpm));
            }

            RefrescarVista();
        }

        private void btnPurgar_Click(object? sender, EventArgs e)
        {
            if (rbPropia.Checked)
            {
                _colaPropia.DepurarDuplicados((a, b) =>
                    a.Titulo.Equals(b.Titulo, StringComparison.OrdinalIgnoreCase));
            }
            else if (rbLinkedList.Checked)
            {
                var unicos = _colaLinkedList
                    .DistinctBy(p => p.Titulo, StringComparer.OrdinalIgnoreCase)
                    .ToList();
                _colaLinkedList.Clear();
                foreach (var pista in unicos)
                {
                    _colaLinkedList.AddLast(pista);
                }
            }
            else
            {
                var unicos = _colaList
                    .DistinctBy(p => p.Titulo, StringComparer.OrdinalIgnoreCase)
                    .ToList();
                _colaList.Clear();
                _colaList.AddRange(unicos);
            }

            RefrescarVista();
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            if (rbPropia.Checked)
                _colaPropia.Limpiar();
            else if (rbLinkedList.Checked)
                _colaLinkedList.Clear();
            else
                _colaList.Clear();

            RefrescarVista();
        }

        private async void btnBenchmark_Click(object? sender, EventArgs e)
        {
            int cantidad = (int)numBenchmarkCantidad.Value;
            btnBenchmark.Enabled = false;
            numBenchmarkCantidad.Enabled = false;
            btnBenchmark.Text = "Ejecutando benchmark...";
            txtResultadosBenchmark.Text = $"Ejecutando prueba de estrés con {cantidad:N0} inserciones intermedias (\"Up Next\")...";

            try
            {
                var resultado = await Task.Run(() => MotorBenchmark.EjecutarPruebaInsercionIntermedia(cantidad));
                if (IsDisposed || Disposing)
                    return;

                txtResultadosBenchmark.Text = resultado.GenerarReporte();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing)
                    return;

                txtResultadosBenchmark.Text = $"Error al ejecutar el benchmark: {ex.Message}";
                MessageBox.Show(
                    $"Ocurrió un error al ejecutar la prueba de rendimiento: {ex.Message}",
                    "Error en Benchmark",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnBenchmark.Enabled = true;
                    numBenchmarkCantidad.Enabled = true;
                    btnBenchmark.Text = "Iniciar Prueba de Rendimiento";
                }
            }
        }

        private void RefrescarVista()
        {
            dgvCola.Rows.Clear();

            int totalPistas = 0;
            int duracionTotal = 0;

            if (rbPropia.Checked)
            {
                lblModoActivo.Text = "Estructura activa: Lista Simple Propia";
                lblModoActivo.ForeColor = Color.FromArgb(122, 162, 196);

                var nodo = _colaPropia.Cabeza;
                while (nodo != null)
                {
                    totalPistas++;
                    var p = nodo.Valor;
                    duracionTotal += p.DuracionSegundos;
                    string siguiente = nodo.Siguiente != null
                        ? $"0x{RuntimeHelpers.GetHashCode(nodo.Siguiente) & 0xFFFF:X4}"
                        : "Null";
                    string enlace = $"0x{RuntimeHelpers.GetHashCode(nodo) & 0xFFFF:X4} → {siguiente}";
                    dgvCola.Rows.Add(
                        totalPistas.ToString("D3"),
                        p.Id.ToString("D3"),
                        $"{p.Titulo} — {p.Artista}",
                        $"{p.Bpm} BPM",
                        FormatearDuracionPista(p.DuracionSegundos),
                        enlace);
                    nodo = nodo.Siguiente;
                }
            }
            else if (rbLinkedList.Checked)
            {
                lblModoActivo.Text = "Estructura activa: .NET LinkedList<T>";
                lblModoActivo.ForeColor = Color.FromArgb(163, 168, 184);

                var nodo = _colaLinkedList.First;
                while (nodo != null)
                {
                    totalPistas++;
                    var p = nodo.Value;
                    duracionTotal += p.DuracionSegundos;
                    string siguiente = nodo.Next != null
                        ? $"0x{RuntimeHelpers.GetHashCode(nodo.Next) & 0xFFFF:X4}"
                        : "Null";
                    string enlace = $"0x{RuntimeHelpers.GetHashCode(nodo) & 0xFFFF:X4} ↔ {siguiente}";
                    dgvCola.Rows.Add(
                        totalPistas.ToString("D3"),
                        p.Id.ToString("D3"),
                        $"{p.Titulo} — {p.Artista}",
                        $"{p.Bpm} BPM",
                        FormatearDuracionPista(p.DuracionSegundos),
                        enlace);
                    nodo = nodo.Next;
                }
            }
            else
            {
                lblModoActivo.Text = "Estructura activa: .NET List<T>";
                lblModoActivo.ForeColor = Color.FromArgb(139, 148, 158);

                for (int i = 0; i < _colaList.Count; i++)
                {
                    totalPistas++;
                    var p = _colaList[i];
                    duracionTotal += p.DuracionSegundos;
                    dgvCola.Rows.Add(
                        totalPistas.ToString("D3"),
                        p.Id.ToString("D3"),
                        $"{p.Titulo} — {p.Artista}",
                        $"{p.Bpm} BPM",
                        FormatearDuracionPista(p.DuracionSegundos),
                        $"Array[{i}] (Contiguo)");
                }
            }

            string etiquetaPistas = totalPistas == 1 ? "pista" : "pistas";
            lblEstadisticas.Text = $"Total en cola: {totalPistas} {etiquetaPistas}  |  Duración acumulada: {FormatearDuracionAcumulada(duracionTotal)}";
        }

        private static string FormatearDuracionPista(int segundos)
        {
            var ts = TimeSpan.FromSeconds(segundos);
            return $"{(int)ts.TotalMinutes}:{ts.Seconds:D2} ({segundos}s)";
        }

        private static string FormatearDuracionAcumulada(int segundos)
        {
            var ts = TimeSpan.FromSeconds(segundos);
            if (ts.TotalHours >= 1)
                return $"{(int)ts.TotalHours}h {ts.Minutes:D2}m {ts.Seconds:D2}s";

            return $"{ts.Minutes}m {ts.Seconds:D2}s";
        }
    }
}
