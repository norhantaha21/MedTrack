using AutoMapper;
using MedTrack.Domain.Contracts;
using MedTrack.Domain.Entities;
using MedTrack.ServicesAbstraction;
using MedTrack.ServicesAbstraction.Security;
using MedTrack.Shared.Dtos.DoctorDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public DoctorService(IUnitOfWork unitOfWork, IMapper mapper, IPasswordService passwordService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordService = passwordService;
        }

        public async Task<DoctorDisplayDto> CreateDoctorAsync(CreateDoctorDto dto)
        {
            // 1. مابينج للبيانات الأساسية من الـ DTO للـ Entity
            var doctor = _mapper.Map<Doctor>(dto);

            // 2. تشفير الباسوورد فوراً قبل الحفظ في قاعدة البيانات
            if (!string.IsNullOrEmpty(dto.Password))
            {
                doctor.PasswordHash = _passwordService.HashPassword(dto.Password);
            }

            // تأكيد أن الطبيب الجديد نشط وغير ممسوح افتراضياً
            doctor.IsDeleted = false;

            await _unitOfWork.GetRepository<Doctor, Guid>().AddAsync(doctor);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DoctorDisplayDto>(doctor);
        }

        public async Task<IEnumerable<DoctorDisplayDto>> GermanAllDoctorsAsync()
        {
            // 🎯 تعديل عبقري: جلب جميع الدكاترة ثم فلترة النشطين فقط (!IsDeleted) لحماية الـ UI والـ Dropdowns
            var allDoctors = await _unitOfWork.GetRepository<Doctor, Guid>().GetAllAsync();
            var activeDoctors = allDoctors.Where(d => !d.IsDeleted);

            return _mapper.Map<IEnumerable<DoctorDisplayDto>>(activeDoctors);
        }

        public async Task<DoctorDisplayDto?> GetDoctorByIdAsync(Guid id)
        {
            var doctor = await _unitOfWork.GetRepository<Doctor, Guid>().GetByIdAsync(id);

            // 🎯 تأكيد أن الدكتور متاح ولم يتم عمل Soft Delete له
            if (doctor == null || doctor.IsDeleted) return null;

            return _mapper.Map<DoctorDisplayDto>(doctor);
        }

        public async Task<bool> DeleteDoctorAsync(Guid id)
        {
            var repo = _unitOfWork.GetRepository<Doctor, Guid>();
            var doctor = await repo.GetByIdAsync(id);
            if (doctor == null || doctor.IsDeleted) return false;

            // 🎯 الضربة القاضية: تحويل الـ Hard Delete إلى Soft Delete 
            // نقوم بتعديل الحقل فقط دون حذف السطر، للحفاظ على الـ History وعلاقات الجداول الأخرى
            doctor.IsDeleted = true;

            // حفظ التعديل في قاعدة البيانات
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}