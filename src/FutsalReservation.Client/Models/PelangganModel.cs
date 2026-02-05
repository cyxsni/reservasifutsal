using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace FutsalReservationClient.Models
{
    [XmlRoot("PelangganDTO")]
    [XmlType("PelangganDTO")]
    public class PelangganModel
    {
        [XmlElement("id_pelanggan")]
        public int IdPelanggan { get; set; }

        [XmlElement("kode_pelanggan")]
        [Required(ErrorMessage = "Kode Pelanggan wajib diisi")]
        public string KodePelanggan { get; set; }

        [XmlElement("nama_pelanggan")]
        [Required(ErrorMessage = "Nama Pelanggan wajib diisi")]
        public string NamaPelanggan { get; set; }

        [XmlElement("no_telp")]
        [Required(ErrorMessage = "No Telepon wajib diisi")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "No Telepon harus angka")]
        public string NoTelp { get; set; }

        [XmlElement("email")]
        [EmailAddress(ErrorMessage = "Format Email tidak valid")]
        public string Email { get; set; }

        [XmlElement("username")]
        [Required(ErrorMessage = "Username wajib diisi")]
        public string Username { get; set; }

        [XmlElement("password")]
        public string Password { get; set; }

        [XmlElement("role")]
        public string Role { get; set; }
    }
}