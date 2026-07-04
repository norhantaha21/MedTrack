using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Shared.Dtos.MedicalHistory
{
    public class AddChronicConditionDto
    {
        [Required(ErrorMessage = "الرقم القومي للمريض مطلوب.")]
        public string PatientNationalId { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم المرض المزمن مطلوب.")]
        public string ConditionName { get; set; } = string.Empty; // مثل: السكري، الضغط
    }
}
