using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Shared.Dtos.MedicalHistory
{
    public class AddAllergyDto
    {
        [Required(ErrorMessage = "الرقم القومي للمريض مطلوب.")]
        public string PatientNationalId { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم الحساسية مطلوب.")]
        public string AllergyName { get; set; } = string.Empty; // مثل: البنسلين، الفول السوداني
    }
}
