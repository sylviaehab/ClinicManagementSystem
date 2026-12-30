using System.Text.Json.Serialization;

namespace ClinicManagementSystem.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DoctorTitle
    {
        Consultant=1,
         Specialist,   
       Resident,
    }
}
