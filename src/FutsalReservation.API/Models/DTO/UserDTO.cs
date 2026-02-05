using System.Xml.Serialization;

namespace FutsalReservationAPI.Models
{
    [XmlRoot("UserDTO", Namespace = "")]
    public class UserDTO
    {
        public int id_user { get; set; }
        public string username { get; set; }
        public string nama_lengkap { get; set; }
        public string role { get; set; }
    }
}