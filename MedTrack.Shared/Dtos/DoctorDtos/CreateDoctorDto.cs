using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Shared.Dtos.DoctorDtos
{
    public class CreateDoctorDto
    {
        [Required(ErrorMessage = "اسم الطبيب بالكامل مطلوب.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "التخصص الطبي مطلوب.")]
        public string Specialization { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم التليفون مطلوب.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}