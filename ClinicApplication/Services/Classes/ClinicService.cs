using AutoMapper;
using ClinicApplication.DTOs.Clinic;
using ClinicApplication.Entites;
using ClinicApplication.Exceptions;
using ClinicApplication.Repositores.Interfaces;
using ClinicApplication.Services.Interfaces;

namespace ClinicApplication.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository , IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            if (clinic == null) return false;
            clinic.IsActive = dto.IsActive;
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            // Validation
            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name, ct))
                throw new ConflictException($"Clinic with That Name {dto.Name} is exixt");
            var clinic = _mapper.Map<Clinic>(dto); // عملت ماب من د ت او -> كلينيك
            await _clinicRepository.AddAsync(clinic, ct); // هنا كنت بضيفه للداتابيز بقا
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            if (clinic == null) return false;
            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinic);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            if (clinic == null) return false;
            // validation?
            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name, ct))
                throw new ConflictException($"Clinic with That Name {dto.Name} is exixt");
            _mapper.Map(dto, clinic); 
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }
    }
}
