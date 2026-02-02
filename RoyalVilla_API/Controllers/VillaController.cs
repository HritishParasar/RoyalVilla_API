using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoyalVilla_API.Model.DTO;
using RoyalVilla_API.Repository;

namespace RoyalVilla_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VillaController : ControllerBase
    {
        private readonly IVillaRepository _repository;
        public VillaController(IVillaRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]
        [Route("getAllVill")]
        
        public async Task<IActionResult> GetVillas()
        {
            try
            {
                var villas = await _repository.GetAllVillasAsync();
                return Ok(villas);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database: " + ex.Message);
            }

        }

        [HttpGet("getVillabyId/{Id:int}")]
        public async Task<IActionResult> GetVilllById(int Id)
        {
            try
            {
                var villa = await _repository.GetSingleVillasAsync(Id);
                if(villa is null)
                {
                    return NotFound("No Villa found for given Id");
                }
                return Ok(villa);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database: " + ex.Message);
            }
        }

        [HttpPost]
        [Route("addVilla")]
        public async Task<IActionResult> AddVilla(CreateVillaDTO villaDTO)
        {
            var duplicate = await _repository.GetVillaByName(villaDTO.Name);
            if(duplicate != null)
            {
                return Conflict($"A name with {villaDTO.Name} already exist.");
            }
            try
            {
                await _repository.AddVillaAsync(villaDTO);
                return Ok("Successfully Added");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error adding data to the database: " + ex.Message);
            }
        }

        [HttpPut]
        [Route("updateVilla")]
        public async Task<IActionResult> UpdateVilla(UpdateVillaDTO villaDTO)
        {
            var duplicate = await _repository.GetVillaByName(villaDTO.Name);
            if (duplicate != null && duplicate.Id != villaDTO.Id)
            {
                return Conflict($"A name with {villaDTO.Name} already exist.");
            }
            try
            {
                await _repository.UpdateVillaAsync(villaDTO);
                return Ok("Successfully Updated!");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error updating data in the database: " + ex.Message);
            }
        }

        [HttpDelete("deleteVilla/{id:int}")]
        public async Task<IActionResult> DeleteVilla(int id)
        {
            try
            {
                await _repository.DeleteVillaAsync(id);
                return Ok("Successfully Deleted!");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleteing data from the database: " + ex.Message);
            }
        }

    }
}
