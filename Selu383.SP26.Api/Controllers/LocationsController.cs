using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Selu383.SP26.Api.Data;
using Selu383.SP26.Api.DTO;
using Selu383.SP26.Api.Entities;

namespace Selu383.SP26.Api.Controllers;

[ApiController]
[Route("api/locations")]
public class LocationsController : ControllerBase
{
    private readonly DataContext _db;

    public LocationsController(DataContext db)
    {
        _db = db;
    }

    private LocationDto ConvertToDto(Location location)
    {
        return new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Address = location.Address,
            TableCount = location.TableCount
        };
    }

    private bool IsValid(LocationDto dto)
    {
        if (dto == null) return false;

        if (string.IsNullOrWhiteSpace(dto.Name)) return false;
        if (dto.Name.Length > 120) return false;

        if (string.IsNullOrWhiteSpace(dto.Address)) return false;

        if (dto.TableCount < 1) return false;

        return true;
    }

    //GET ALL LOCATIONS
    [HttpGet]
    public async Task<ActionResult<List<LocationDto>>> GetAll()
    {
        List<Location> locationsFromDb = await _db.Locations.ToListAsync();

        List<LocationDto> results = new List<LocationDto>();
        foreach (Location loc in locationsFromDb)
        {
            results.Add(ConvertToDto(loc));
        }

        return Ok(results);
    }

    //GET LOCATION BY ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LocationDto>> GetById(int id)
    {
        Location? location = await _db.Locations.FindAsync(id);

        if (location == null)
        {
            return NotFound();
        }

        return Ok(ConvertToDto(location));
    }

    //POST/CREATE A LOCATION
    [HttpPost]
    public async Task<ActionResult<LocationDto>> Create([FromBody] LocationDto request)
    {
        if (!IsValid(request))
        {
            return BadRequest();
        }

        Location newLocation = new Location
        {
            Name = request.Name,
            Address = request.Address,
            TableCount = request.TableCount
        };

        _db.Locations.Add(newLocation);
        await _db.SaveChangesAsync();

        LocationDto result = ConvertToDto(newLocation);

        return CreatedAtAction(nameof(GetById), new { id = newLocation.Id }, result);
    }

    //PUT/UPDATE A LOCATION
    [HttpPut("{id:int}")]
    public async Task<ActionResult<LocationDto>> Update(int id, [FromBody] LocationDto request)
    {
        if (!IsValid(request))
        {
            return BadRequest();
        }

        Location? location = await _db.Locations.FindAsync(id);

        if (location == null)
        {
            return NotFound();
        }

        location.Name = request.Name;
        location.Address = request.Address;
        location.TableCount = request.TableCount;

        await _db.SaveChangesAsync();

        return Ok(ConvertToDto(location));
    }

    //DELETE A LOCATION
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        Location? location = await _db.Locations.FindAsync(id);

        if (location == null)
        {
            return NotFound();
        }

        _db.Locations.Remove(location);
        await _db.SaveChangesAsync();

        return Ok();
    }
}
