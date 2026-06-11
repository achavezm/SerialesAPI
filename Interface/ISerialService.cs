using SerialesAPI.DTO;

namespace SerialesAPI.Interface
{
    public interface ISerialService
    {
        Task GuardarAsync(List<SerialDetalleDto> seriales);
    }
}
