using System;

namespace SistemaMantenimientoVehicular
{
    /// <summary>
    /// Representa un vehículo y encapsula sus datos de mantenimiento.
    /// </summary>
    // Clase de dominio sellada: modela un vehículo y sus operaciones de mantenimiento.
    public sealed class Vehiculo
    {
        // Campos privados encapsulados; las propiedades públicas controlan su modificación.
        private string marca = string.Empty;
        private string modelo = string.Empty;
        private int kilometrajeActual;
        private int ultimoCambioAceite;
        private int ultimoCambioFiltro;
        private int instalacionGomas;

        // Propiedad con validación en el setter: es un ejemplo de encapsulación.
        public string Marca { get => marca; set => marca = ValidarTexto(value, "La marca"); }
        // Propiedad equivalente para el modelo del vehículo.
        public string Modelo { get => modelo; set => modelo = ValidarTexto(value, "El modelo"); }

        // Kilometraje actual; el setter impide introducir valores negativos.
        public int KilometrajeActual
        {
            get => kilometrajeActual;
            set
            {
                ValidarNoNegativo(value, "El kilometraje actual");
                kilometrajeActual = value;2
            }
        }

        // Kilometraje en el que se realizó el último cambio de aceite.
        public int UltimoCambioAceite
        {
            get => ultimoCambioAceite;
            set
            {
                ValidarKilometrajeAnterior(value, "El kilometraje del último cambio de aceite");
                ultimoCambioAceite = value;
            }
        }

        // Kilometraje en el que se realizó el último cambio de filtro.
        public int UltimoCambioFiltro
        {
            get => ultimoCambioFiltro;
            set
            {
                ValidarKilometrajeAnterior(value, "El kilometraje del último cambio de filtro");
                ultimoCambioFiltro = value;
            }
        }

        // Kilometraje en el que se instalaron las gomas.
        public int InstalacionGomas
        {
            get => instalacionGomas;
            set
            {
                ValidarKilometrajeAnterior(value, "El kilometraje de instalación de gomas");
                instalacionGomas = value;
            }
        }

        // Calcula los datos de aceite y los escribe en el objeto Resultados recibido.
        public Resultados CalcularAceite(Resultados resultados)
        {
            resultados.AceiteKmRecorridos = kilometrajeActual - ultimoCambioAceite;
            resultados.ProximoCambioAceite = ultimoCambioAceite + Mantenimiento.IntervaloAceiteKm;
            resultados.AceiteKmRestantes = Mantenimiento.IntervaloAceiteKm - resultados.AceiteKmRecorridos;
            resultados.AceitePorcentaje = CalcularPorcentaje(resultados.AceiteKmRecorridos, Mantenimiento.IntervaloAceiteKm);
            resultados.EstadoAceite = ObtenerEstado(resultados.AceitePorcentaje);
            return resultados;
        }

        // Calcula los datos del filtro.
        public Resultados CalcularFiltro(Resultados resultados)
        {
            resultados.FiltroKmRecorridos = kilometrajeActual - ultimoCambioFiltro;
            resultados.ProximoCambioFiltro = ultimoCambioFiltro + Mantenimiento.IntervaloFiltroKm;
            resultados.FiltroKmRestantes = Mantenimiento.IntervaloFiltroKm - resultados.FiltroKmRecorridos;
            resultados.FiltroPorcentaje = CalcularPorcentaje(resultados.FiltroKmRecorridos, Mantenimiento.IntervaloFiltroKm);
            resultados.EstadoFiltro = ObtenerEstado(resultados.FiltroPorcentaje);
            return resultados;
        }

        // Calcula los datos de vida útil de las gomas.
        public Resultados CalcularGomas(Resultados resultados)
        {
            resultados.GomasKmRecorridos = kilometrajeActual - instalacionGomas;
            resultados.GomasVidaUtil = Mantenimiento.VidaUtilGomasKm - resultados.GomasKmRecorridos;
            resultados.GomasPorcentaje = CalcularPorcentaje(resultados.GomasKmRecorridos, Mantenimiento.VidaUtilGomasKm);
            resultados.EstadoGomas = ObtenerEstado(resultados.GomasPorcentaje);
            return resultados;
        }

        // Orquesta los tres cálculos y devuelve un único resultado completo.
        public Resultados CalcularMantenimiento()
        {
            var resultados = new Resultados();
            CalcularAceite(resultados);
            CalcularFiltro(resultados);
            CalcularGomas(resultados);
            resultados.EstadoGeneral = ObtenerEstadoGeneral(resultados);
            return resultados;
        }

        // Sobrecarga sin parámetros: calcula primero los resultados actuales.
        public string ObtenerEstadoGeneral() => ObtenerEstadoGeneral(CalcularMantenimiento());

        // Sobrecarga que recibe resultados ya calculados y determina el estado global.
        public string ObtenerEstadoGeneral(Resultados resultados)
        {
            // Estructura condicional if: comprueba primero la situación más grave.
            if (resultados.AceitePorcentaje >= 100 || resultados.FiltroPorcentaje >= 100 || resultados.GomasPorcentaje >= 100)
                return "Vehículo requiere mantenimiento.";
            return "Vehículo en buen estado.";
        }

        // Construye la colección de recomendaciones para los resultados recibidos.
        public Recomendaciones GenerarRecomendaciones(Resultados resultados)
        {
            var recomendaciones = new Recomendaciones();
            AgregarRecomendacion(recomendaciones, resultados.AceitePorcentaje, resultados.AceiteKmRestantes, "aceite");
            AgregarRecomendacion(recomendaciones, resultados.FiltroPorcentaje, resultados.FiltroKmRestantes, "filtro");

            // if/else if/else: selecciona una única recomendación según el porcentaje.
            if (resultados.GomasPorcentaje >= 100)
                recomendaciones.Add("🔴 Se recomienda sustituir las gomas y revisar el vehículo de inmediato.");
            // else if se evalúa solo cuando el primer if es falso.
            else if (resultados.GomasPorcentaje >= 80)
                recomendaciones.Add("⚠️ Revise las gomas durante el próximo servicio.");
            // else se ejecuta cuando ninguna de las dos condiciones es verdadera.
            else
                recomendaciones.Add($"✅ Las gomas conservan aproximadamente {Math.Max(0, resultados.GomasVidaUtil):N0} km de vida útil estimada.");

            return recomendaciones;
        }

        // Método auxiliar estático para evitar repetir la misma regla para aceite y filtro.
        private static void AgregarRecomendacion(Recomendaciones recomendaciones, double porcentaje, int restantes, string componente)
        {
            // Estructura if/else if/else para clasificar el estado del componente.
            if (porcentaje >= 100)
                recomendaciones.Add($"🔴 Se requiere cambio de {componente} inmediato.");
            // Comprueba el nivel de advertencia cuando no está vencido.
            else if (porcentaje >= 80)
                recomendaciones.Add($"⚠️ Se recomienda programar el cambio de {componente} próximamente. Quedan aproximadamente {Math.Max(0, restantes):N0} km.");
            // Caso alternativo: el componente todavía está en buen estado.
            else
                recomendaciones.Add($"✅ El {componente} se encuentra en buen estado; quedan aproximadamente {Math.Max(0, restantes):N0} km.");
        }

        // Comprueba que un kilometraje histórico sea válido respecto al actual.
        private void ValidarKilometrajeAnterior(int valor, string nombre)
        {
            // Secuencia: primero valida que no sea negativo.
            ValidarNoNegativo(valor, nombre);
            // if: comprueba que el kilometraje histórico no supere al actual.
            if (valor > kilometrajeActual)
                throw new ArgumentException($"{nombre} no puede ser mayor que el kilometraje actual.");
        }

        // Valida y normaliza textos recibidos desde la interfaz.
        private static string ValidarTexto(string? valor, string nombre)
        {
            // if: rechaza valores nulos, vacíos o formados solo por espacios.
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"{nombre} no puede estar vacío.");
            return valor.Trim();
        }

        // Regla común para impedir valores numéricos negativos.
        private static void ValidarNoNegativo(int valor, string nombre)
        {
            // if: lanza una excepción únicamente cuando el valor es menor que cero.
            if (valor < 0)
                throw new ArgumentException($"{nombre} no puede ser negativo.");
        }

        // Convierte kilómetros recorridos a porcentaje y lo limita entre 0 y 100.
        private static double CalcularPorcentaje(int recorridos, int intervalo) =>
            Math.Max(0, Math.Min(100, (double)recorridos / intervalo * 100));

        // Traduce el porcentaje a un estado legible para el usuario.
        private static string ObtenerEstado(double porcentaje)
        {
            // Cadena de if: las condiciones se revisan de mayor a menor gravedad.
            if (porcentaje >= 100) return "Mantenimiento vencido";
            // Si el porcentaje es menor que 100, se comprueba este segundo nivel.
            if (porcentaje >= 80) return "Requiere atención";
            // Si también es menor que 80, se comprueba el nivel preventivo.
            if (porcentaje >= 50) return "Próximo mantenimiento";
            // Caso por defecto cuando no se cumple ningún if.
            return "Buen estado";
        }
    }
}
