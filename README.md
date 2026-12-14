# SoundCore Engine GUI — DJ Queue & Transition Manager

Proyecto de Windows Forms (.NET 10 / C#) para la asignatura **Estructura de Datos (Unidad 2: Estructuras Lineales)** del **TecNM Campus Monclova**.

## Arquitectura del Proyecto

```text
Reto Listas Enlazadas/
├── Reto Listas Enlazadas.slnx
└── Reto Listas Enlazadas/
    ├── Modelos/
    │   └── Pista.cs
    ├── EstructurasPropias/
    │   ├── Nodo.cs
    │   └── ListaSimpleEnlazada.cs
    ├── Servicios/
    │   ├── BenchmarkResultado.cs
    │   └── MotorBenchmark.cs
    ├── UI/
    │   ├── MainForm.cs
    │   ├── MainForm.Designer.cs
    │   └── MainForm.resx
    └── Program.cs
```

## Estructura Propia (`ListaSimpleEnlazada<T>`)

Implementada desde cero manipulando directamente referencias `Nodo<T>.Siguiente`:

- `AgregarAlFinal(T valor)` — Inserción al final de la cola.
- `ReproducirSiguiente(T valor)` — Inserción inmediata después de la cabeza (`O(1)`).
- `AvanzarPista()` — Desencola la pista en cabeza (`O(1)`).
- `Invertir()` — Inversión estrictamente *in-place* mediante `previo`, `actual` y `siguiente` (`O(n)` tiempo, `O(1)` espacio auxiliar).
- `InsertarOrdenado(T valor, Comparison<T> comparador)` — Inserción ordenada por curva BPM (`O(n)`).
- `DepurarDuplicados(Func<T, T, bool> sonIguales)` — Eliminación de duplicados sin estructuras auxiliares (`O(n^2)` tiempo, `O(1)` espacio).

## Comparativa y Benchmark

La interfaz (`MainForm`) permite operar en paralelo sobre:
1. `ListaSimpleEnlazada<Pista>` (implementación propia)
2. `System.Collections.Generic.LinkedList<Pista>`
3. `System.Collections.Generic.List<Pista>`

Incluye módulo de benchmark con `Stopwatch` para medir inserciones intermedias (*Up Next*) sobre 25,000+ elementos y contrastar el comportamiento `O(1)` de las listas enlazadas frente al desplazamiento `Array.Copy` (`O(n)`) de `List<T>`.

## Compilación y Ejecución

```powershell
dotnet build "Reto Listas Enlazadas/Reto Listas Enlazadas.slnx"
dotnet run --project "Reto Listas Enlazadas/Reto Listas Enlazadas/Reto Listas Enlazadas.csproj"
```
