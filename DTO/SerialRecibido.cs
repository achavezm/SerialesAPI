namespace SerialesAPI.DTO
{
    public class SerialRecibido
    {
        public long Id { get; set; }

        public int TransactionId { get; set; }

        public string TransactionNo { get; set; }

        public int NumeroBillete { get; set; }

        public decimal Valor { get; set; }

        public string Serie { get; set; }

        public DateTime FechaTransaccion { get; set; }

        public DateTime FechaRecepcion { get; set; }

        public string Machine_Sn { get; set; }

        public decimal TotalTransaction { get; set; }
    }
}
