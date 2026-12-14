using System.Diagnostics;
using SoundCore.EstructurasPropias;
using SoundCore.Modelos;

namespace SoundCore.Servicios
{
    public static class MotorBenchmark
    {
        public static BenchmarkResultado EjecutarPruebaInsercionIntermedia(int cantidad)
        {
            if (cantidad < 1)
                throw new ArgumentOutOfRangeException(nameof(cantidad));

            var random = new Random(42);
            var pistaCabeza = new Pista(0, "Head", "DJ", 120, 200);
            var pistas = new Pista[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                pistas[i] = new Pista(i + 1, $"Pista {i + 1}", "DJ", random.Next(100, 150), 180);
            }

            CalentarJit(pistaCabeza, pistas);

            var sw = new Stopwatch();

            var testPropia = new ListaSimpleEnlazada<Pista>();
            testPropia.AgregarAlFinal(pistaCabeza);
            sw.Start();
            for (int i = 0; i < cantidad; i++)
            {
                testPropia.ReproducirSiguiente(pistas[i]);
            }
            sw.Stop();
            double tiempoPropiaMs = sw.Elapsed.TotalMilliseconds;

            var testLinkedList = new LinkedList<Pista>();
            var nodoCabeza = testLinkedList.AddFirst(pistaCabeza);
            sw.Restart();
            for (int i = 0; i < cantidad; i++)
            {
                testLinkedList.AddAfter(nodoCabeza, pistas[i]);
            }
            sw.Stop();
            double tiempoLinkedListMs = sw.Elapsed.TotalMilliseconds;

            var testList = new List<Pista> { pistaCabeza };
            sw.Restart();
            for (int i = 0; i < cantidad; i++)
            {
                testList.Insert(1, pistas[i]);
            }
            sw.Stop();
            double tiempoListMs = sw.Elapsed.TotalMilliseconds;

            return new BenchmarkResultado(cantidad, tiempoPropiaMs, tiempoLinkedListMs, tiempoListMs);
        }

        private static void CalentarJit(Pista cabeza, Pista[] pistas)
        {
            int muestra = Math.Min(200, pistas.Length);

            var propia = new ListaSimpleEnlazada<Pista>();
            propia.AgregarAlFinal(cabeza);
            for (int i = 0; i < muestra; i++)
                propia.ReproducirSiguiente(pistas[i]);

            var linked = new LinkedList<Pista>();
            var primero = linked.AddFirst(cabeza);
            for (int i = 0; i < muestra; i++)
                linked.AddAfter(primero, pistas[i]);

            var list = new List<Pista> { cabeza };
            for (int i = 0; i < muestra; i++)
                list.Insert(1, pistas[i]);
        }
    }
}
