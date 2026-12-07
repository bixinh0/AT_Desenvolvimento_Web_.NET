namespace AgenciaTurismo.Services
{
    public static class LogService
    {

        private static readonly List<string> _logsEmMemoria = new();
        private static readonly object _trava = new();
        private static readonly string _caminhoArquivo = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "log.txt");

        // Exercício 2: multicast delegate
        // Um único Action<string> que executa os três métodos em sequência
        public static readonly Action<string> Registrar;

        static LogService()
        {
            Action<string> log = LogToConsole;
            log += LogToFile;
            log += LogToMemory;
            Registrar = log;
        }

        public static void LogToConsole(string mensagem)
        {
            Console.WriteLine($"[CONSOLE] {Formatar(mensagem)}");
        }

        public static void LogToFile(string mensagem)
        {

            // A trava evita que duas requisições escrevam no arquivo ao mesmo tempo
            lock (_trava)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_caminhoArquivo)!);
                File.AppendAllText(_caminhoArquivo, Formatar(mensagem) + Environment.NewLine);
            }
        }

        public static void LogToMemory(string mensagem)
        {

            lock (_trava)
            {
                _logsEmMemoria.Add(Formatar(mensagem));
            }
        }

        public static List<string> ConsultarLogsEmMemoria()
        {

            lock (_trava)
            {
                return _logsEmMemoria.ToList();
            }
        }

        public static string CaminhoArquivo()
        {
            return _caminhoArquivo;
        }

        private static string Formatar(string mensagem)
        {
            return $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {mensagem}";
        }
    }
}