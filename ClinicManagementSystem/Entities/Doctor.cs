using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.Entities
{
    public class Doctor:BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int YearsOfExperience { get; set; }
        public DoctorTitle Title { get; set; }
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; }

    

    }
}
