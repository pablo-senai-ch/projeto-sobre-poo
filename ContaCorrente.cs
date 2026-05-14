namespace cidigo_corrido
{
    public class ContaCorrente
    {
        public int Numero { get; set; }

        private decimal Saldo { get; set; }

        public void Depositar(decimal valor)
        {
            Saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            Saldo -= valor;
        }

        public decimal MostrarSaldo()
        {
            return Saldo;
        }
    }
}