using AutoMapper;
using ClinicApplication.DTOs.Doctor;
using ClinicApplication.Entites;
using ClinicApplication.Repositores.Interfaces;
using ClinicApplication.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;
        public DoctorService(IDoctorRepository doctorRepository,IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctor);
        }

        public async Task<DoctorDto?> GetById(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);
            if (doctor is null) return false;
            _mapper.Map(dto, doctor); //(Source,SourceType)
            var result = await _doctorRepository.UpdateAsync(doctor, ct) > 0;
            return result;
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);
            if (doctor is null) return false;
            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;
            return result;
        }

    }
}
