namespace SoundCore.Servicios
{
    public record BenchmarkResultado(
        int Cantidad,
        double TiempoPropiaMs,
        double TiempoLinkedListMs,
        double TiempoListMs
    )
    {
        public double FactorAceleracion =>
            TiempoPropiaMs > 0.001 ? TiempoListMs / TiempoPropiaMs : TiempoListMs;

        public string GenerarReporte()
        {
            return
                $"=== RESULTADOS DE ESTRÉS ({Cantidad:N0} INSERCIONES INTERMEDIAS \"UP NEXT\") ===\r\n" +
                $"• Lista Propia (Nodos):       {TiempoPropiaMs,8:F2} ms  |  Inserción tras cabeza O(1) — solo reconecta 2 referencias\r\n" +
                $"• .NET LinkedList<T>:         {TiempoLinkedListMs,8:F2} ms  |  Inserción con LinkedListNode.AddAfter O(1)\r\n" +
                $"• .NET List<T> (Array Din.):  {TiempoListMs,8:F2} ms  |  Insert(1) O(n) — degradación por Array.Copy en bloque\r\n\r\n" +
                $"Factor de ventaja (Lista Propia vs List<T>): ~{FactorAceleracion:F1}x más rápida.\r\n" +
                $"Conclusión Técnica: En inserciones intermedias frecuentes, las listas enlazadas mantienen tiempo constante O(1) " +
                $"por inserción (O(n) total), mientras que List<T> desplaza los elementos contiguos con Array.Copy generando complejidad cuadrática O(n²).";
        }
    }
}
