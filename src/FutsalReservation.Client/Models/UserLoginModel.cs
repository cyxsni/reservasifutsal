using System.Xml.Serialization;

namespace FutsalReservationClient.Models
{
    [XmlRoot("UserLoginDTO", Namespace = "")]
    public class UserLoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}