using cw10.DTOs;

namespace cw10.Services;

public interface IPCService
{
    Task<IEnumerable<PCReturnDto>> GetAllPCsAsync();
    Task<PCWithComponentsDto?> GetPCWithComponentsAsync(int id);
    Task<PCReturnDto> CreatePCAsync(CreateUpdateDto dto);
    Task<bool> UpdatePCAsync(int id, CreateUpdateDto dto);
    Task<bool> DeletePCAsync(int id);
}