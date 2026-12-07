namespace AgenciaTurismo.Extensions
{
    public static class DecimalExtensions
    {

        public static string ToReal(this decimal valor)
        {
            return valor.ToString("R$ #,##0.00;R$ -#,##0.00");
        }
    }
}