using System.Xml.Serialization;

namespace FutsalReservationClient.Models
{
    public class UserModel
    {
        [XmlElement("id_user")]
        public int IdUser { get; set; }

        [XmlElement("username")]
        public string Username { get; set; }

        [XmlElement("password")]
        public string Password { get; set; }

        [XmlElement("nama_lengkap")]
        public string NamaLengkap { get; set; }

        [XmlElement("role")]
        public string Role { get; set; }
    }
}