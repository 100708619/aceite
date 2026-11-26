namespace SistemaMantenimientoVehicular
{
    /// <summary>
    /// Define los intervalos de mantenimiento utilizados por la aplicación.
    /// </summary>
    // Clase estática: no se crean objetos Mantenimiento; solo agrupa constantes.
    public static class Mantenimiento
    {
        // Constantes compartidas por todos los cálculos de mantenimiento.
        public const int IntervaloAceiteKm = 5000;
        public const int IntervaloFiltroKm = 10000;
        public const int VidaUtilGomasKm = 40000;
    }
}
