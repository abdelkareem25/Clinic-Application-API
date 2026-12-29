using AutoMapper;
using ClinicApplication.DTOs.Patients;
using ClinicApplication.Entites;
using ClinicApplication.Exceptions;
using ClinicApplication.Repositores.Interfaces;
using ClinicApplication.Services.Interfaces;

namespace ClinicApplication.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IGenericRepository<Patient> patientRepository , IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetAllAsync(ct);
            return  _mapper.Map<IEnumerable<PatientDto>>(patient);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);
            if (patient is null) return null;
            return _mapper.Map<PatientDto>(patient);
        }
        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(d => d.Phone == dto.Phone, ct))
                throw new ConflictException("Phone Is Already Exixt");
            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient);
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);
            if(patient is null) return false;
            await _patientRepository.DeleteAsync(patient,ct);
            return true;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient =await _patientRepository.GetById(id, ct);
            
            if(patient is null) return false;
            
            if (await _patientRepository.AnyAsync(d => d.Phone == dto.Phone, ct))
                throw new ConflictException("Phone Is Already Exixt");
            
            _mapper.Map(dto, patient);

            await _patientRepository.UpdateAsync(patient,ct);

            return true;
        }
    }
}