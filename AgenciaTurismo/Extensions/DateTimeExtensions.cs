namespace AgenciaTurismo.Extensions
{
    public static class DateTimeExtensions
    {

        public static string ToData(this DateTime data)
        {
            return data.ToString("dd/MM/yyyy");
        }

        public static string ToDataHora(this DateTime data)
        {
            return data.ToString("dd/MM/yyyy HH:mm");
        }
    }
}