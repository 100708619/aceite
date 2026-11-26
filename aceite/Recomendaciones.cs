using System.Collections;
using System.Collections.Generic;

namespace SistemaMantenimientoVehicular
{
    /// <summary>
    /// Colección de recomendaciones generadas para un vehículo.
    /// </summary>
    // Clase sellada que implementa una interfaz genérica de .NET.
    // La interfaz permite recorrer esta colección con foreach (polimorfismo por contrato).
    public sealed class Recomendaciones : IEnumerable<string>
    {
        // Campo privado: la lista interna queda protegida y solo se modifica mediante Add/Clear.
        private readonly List<string> items = new();

        // Propiedad calculada que expone el número de recomendaciones.
        public int Count => items.Count;

        // Agrega una recomendación solo si contiene texto útil.
        public void Add(string recomendacion)
        {
            // if: solo guarda recomendaciones que tienen contenido.
            if (!string.IsNullOrWhiteSpace(recomendacion))
            {
                items.Add(recomendacion);
            }
        }

        // Elimina todas las recomendaciones almacenadas.
        public void Clear() => items.Clear();

        // Implementación genérica de IEnumerable: permite iterar como IEnumerable<string>.
        public IEnumerator<string> GetEnumerator() => items.GetEnumerator();

        // Implementación explícita de la versión no genérica de IEnumerable.
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
