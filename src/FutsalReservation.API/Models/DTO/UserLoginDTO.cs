using System.Xml.Serialization;

namespace FutsalReservationAPI.Models
{
    [XmlRoot("UserLoginDTO", Namespace = "")]
    public class UserLoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}