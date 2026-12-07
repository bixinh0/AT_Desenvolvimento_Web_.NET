namespace AgenciaTurismo.Services
{
    public static class DescontoService
    {

        public const decimal PercentualDesconto = 0.10m;

        // Método compatível com a assinatura do CalculateDelegate: recebe decimal e devolve decimal
        // Regra: 10% de desconto no preço da diária do pacote turístico
        public static decimal AplicarDesconto(decimal preco)
        {
            return preco - (preco * PercentualDesconto);
        }
    }
}