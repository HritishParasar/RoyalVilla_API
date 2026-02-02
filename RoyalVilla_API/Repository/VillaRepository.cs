using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Model;
using RoyalVilla_API.Model.DTO;

namespace RoyalVilla_API.Repository
{
    public class VillaRepository : IVillaRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public VillaRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddVillaAsync(CreateVillaDTO createVillaDTO)
        {
            var villa = new Villa
            {
                Name = createVillaDTO.Name,
                Detail = createVillaDTO.Detail,
                Rate = createVillaDTO.Rate,
                SqrFt = createVillaDTO.SqrFt,
                Occupancy = createVillaDTO.Occupancy,
                ImageURL = createVillaDTO.ImageURL,
                CreatedDate = DateTime.Now
            };
            await _dbContext.Villas.AddAsync(villa);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteVillaAsync(int Id)
        {
            var villa = await _dbContext.Villas.FindAsync(Id);  
            if (villa != null)
            {
                _dbContext.Villas.Remove(villa);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<List<GetAllVillaDTO>> GetAllVillasAsync()
        {
            var villas = await _dbContext.Villas.ToListAsync();
            var villaDTOs = villas.Select(villa => new GetAllVillaDTO
            {
                Id = villa.Id,
                Name = villa.Name,
                Detail = villa.Detail,
                Rate = villa.Rate,
                SqrFt = villa.SqrFt,
                Occupancy = villa.Occupancy,
                ImageURL = villa.ImageURL,
                CreatedDate = villa.CreatedDate,
                UpdatedDate = villa.UpdatedDate
            }).ToList();
            return villaDTOs;
        }

        public async Task<GetAllVillaDTO> GetSingleVillasAsync(int ID)
        {
            var villa = await _dbContext.Villas.FirstOrDefaultAsync(o => o.Id == ID);
            if (villa == null)
            {
                return null;
            }
            return new GetAllVillaDTO
            {
                Id = villa.Id,
                Name = villa.Name,
                Detail = villa.Detail,
                Rate = villa.Rate,
                SqrFt = villa.SqrFt,
                Occupancy = villa.Occupancy,
                ImageURL = villa.ImageURL,
                CreatedDate = villa.CreatedDate,
                UpdatedDate = villa.UpdatedDate
            };
        }

        public async Task<Villa?> GetVillaByName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;
            return await _dbContext.Villas
                .FirstOrDefaultAsync(u => u.Name.ToLower() == name.ToLower());
        }

        public Task UpdateVillaAsync(UpdateVillaDTO updateVillaDTO)
        {
            var find = _dbContext.Villas.FirstOrDefault(u => u.Id == updateVillaDTO.Id);
            find.Name = updateVillaDTO.Name;
            find.Detail = updateVillaDTO.Detail;
            find.Rate = updateVillaDTO.Rate;
            find.SqrFt = updateVillaDTO.SqrFt;
            find.Occupancy = updateVillaDTO.Occupancy;
            find.ImageURL = updateVillaDTO.ImageURL;
            find.UpdatedDate = DateTime.Now;
            _dbContext.Villas.Update(find);
            return _dbContext.SaveChangesAsync();
        }
    }
}
