using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public string PatientName { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }
        [DataType(DataType.Time)]

        public TimeSpan AppointmentTime { get; set; }

        public int Doctorid { get; set; }
        [ForeignKey(nameof(Doctorid))]

        public Doctor? doctor { get; set; }


    }
}
