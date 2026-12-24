using AutoMapper;
using ClinicApplication.DTOs.Doctor;
using ClinicApplication.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApplication.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;

        public DoctorController(IDoctorService doctorService, IMapper mapper)
        {
            _doctorService = doctorService;
            _mapper = mapper;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _doctorService.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetById(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateAsync(dto, ct);
            // some kind of validation
            // .
            // .
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);

        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            return await _doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();

        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult>Delete(int id, CancellationToken ct)
        {
            return await _doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
    } 
}

