namespace ProgrammingWorkshop.Models
{
    public static class Almacenamiento
    {
        private static List<DatoFormulario> datosFormulario = new();

        public static IEnumerable<DatoFormulario> DatosFormulario => datosFormulario;

        public static void AgregarDatoFomulario(DatoFormulario datoFormulario)
        {
            Console.WriteLine(datoFormulario);
            datosFormulario.Add(datoFormulario);
        }
    }
}
