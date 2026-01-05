using Shared.DTOs;

namespace RCLAPI.Services;

public interface IEncomendaService
{
    Task<List<EncomendaDTO>> GetMinhasEncomendasAsync();
    Task<EncomendaDTO?> GetEncomendaAsync(int id);
    Task<EncomendaDTO> CreateEncomendaAsync(EncomendaCreateDTO dto);
    Task<List<EncomendaDTO>> GetMinhasVendasAsync();
}
