using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrack.Shared.Dtos.DoctorDtos
{
    public class DoctorDisplayDto
    {
        public Guid Id { get; set; } // الـ Guid ده هنحتاجه كوبي عشان نحطه في الـ Visit
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
