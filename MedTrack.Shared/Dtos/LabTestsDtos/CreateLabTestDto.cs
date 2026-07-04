using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Shared.Dtos.LabTestsDtos
{
    public class CreateLabTestDto
    {
        [Required(ErrorMessage = "الرقم القومي للمريض مطلوب.")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي يجب أن يكون 14 رقم.")]
        public string PatientNationalId { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب تحديد الطبيب الذي طلب التحليل.")]
        public Guid DoctorId { get; set; } // 👈 ضيفنا الـ DoctorId هنا عشان الـ Entity محتاجه

        [Required(ErrorMessage = "اسم التحليل مطلوب.")]
        public string TestName { get; set; } = string.Empty;

        public string? AdditionalNotes { get; set; }
    }
}
