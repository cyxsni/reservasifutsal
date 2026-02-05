using System.Xml.Serialization;

namespace FutsalReservationAPI.Models
{
    [XmlRoot("LoginResponse", Namespace = "")]
    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string NamaLengkap { get; set; }
        public string Message { get; set; }
        public int? IdUser { get; set; }
    }
}
