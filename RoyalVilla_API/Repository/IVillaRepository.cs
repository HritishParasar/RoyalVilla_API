using RoyalVilla_API.Model;
using RoyalVilla_API.Model.DTO;

namespace RoyalVilla_API.Repository
{
    public interface IVillaRepository
    {
        Task<List<GetAllVillaDTO>> GetAllVillasAsync();
        Task<GetAllVillaDTO> GetSingleVillasAsync(int Id);
        Task AddVillaAsync(CreateVillaDTO createVillaDTO);
        Task UpdateVillaAsync(UpdateVillaDTO updateVillaDTO);
        Task DeleteVillaAsync(int Id);

        Task<Villa> GetVillaByName(string name);
    }
}
