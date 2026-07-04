using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Shared.Dtos.VisitDtos
{
    public class CreateVisitDto
    {
        [Required(ErrorMessage = "الرقم القومي للمريض مطلوب.")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "الرقم القومي يجب أن يكون 14 رقم.")]
        public string PatientNationalId { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب تحديد الطبيب المسؤول عن الزيارة.")]
        public Guid DoctorId { get; set; } // 👈 ضيفنا الـ DoctorId هنا عشان الـ Entity محتاجه

        [Required(ErrorMessage = "التشخيص مطلوب.")]
        public string Diagnosis { get; set; } = string.Empty;

        public string BloodPressure { get; set; } = string.Empty;
        public int HeartRate { get; set; }
        public decimal Temperature { get; set; }

        public List<PrescribeMedicationDto> Medications { get; set; } = new List<PrescribeMedicationDto>();
    }

public class PrescribeMedicationDto
    {
        public string DrugName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
    }
}