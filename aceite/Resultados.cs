using System;

namespace SistemaMantenimientoVehicular
{
    /// <summary>
    /// Contiene los resultados calculados para cada elemento de mantenimiento.
    /// </summary>
    // Clase sellada: representa un objeto de datos y no permite herencia posterior.
    public sealed class Resultados
    {
        // Propiedades automáticas: almacenan kilómetros, porcentajes y estados calculados.
        public int AceiteKmRecorridos { get; set; }
        public int AceiteKmRestantes { get; set; }
        public int ProximoCambioAceite { get; set; }
        public double AceitePorcentaje { get; set; }
        public string EstadoAceite { get; set; } = string.Empty;

        public int FiltroKmRecorridos { get; set; }
        public int FiltroKmRestantes { get; set; }
        public int ProximoCambioFiltro { get; set; }
        public double FiltroPorcentaje { get; set; }
        public string EstadoFiltro { get; set; } = string.Empty;

        public int GomasKmRecorridos { get; set; }
        public int GomasVidaUtil { get; set; }
        public double GomasPorcentaje { get; set; }
        public string EstadoGomas { get; set; } = string.Empty;

        public string EstadoGeneral { get; set; } = string.Empty;
    }
}
