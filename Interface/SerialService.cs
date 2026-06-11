using SerialesAPI.Data;
using SerialesAPI.DTO;

namespace SerialesAPI.Interface
{
    public class SerialService(AppDbContext context) : ISerialService
    {
        private readonly AppDbContext _context = context;

        public async Task GuardarAsync(List<SerialDetalleDto> seriales)
        {
            var entidades = seriales.Select(x => new SerialRecibido
            {
                TransactionId = x.TransactionId,
                TransactionNo = x.TransactionNo,
                NumeroBillete = x.NumeroBillete,
                Valor = x.Valor,
                Serie = x.Serie,
                FechaTransaccion = x.FechaTransaccion,
                FechaRecepcion = DateTime.Now,
                Machine_Sn = x.Machine_Sn,
                TotalTransaction = x.TotalTransaction
            });

            await _context.SerialesRecibidos.AddRangeAsync(entidades);
            await _context.SaveChangesAsync();
        }
    }
}