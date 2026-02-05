using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace FutsalReservationClient.Models
{
    [XmlRoot("LapanganDTO")]
    [XmlType("LapanganDTO")]
    public class LapanganModel
    {
        [XmlElement("id_lapangan")]
        public int IdLapangan { get; set; }

        [XmlElement("kode_lapangan")]
        [Required(ErrorMessage = "Kode Lapangan wajib diisi")]
        public string KodeLapangan { get; set; }

        [XmlElement("nama_lapangan")]
        [Required(ErrorMessage = "Nama Lapangan wajib diisi")]
        public string NamaLapangan { get; set; }

        [XmlElement("jenis_lapangan")]
        [Required(ErrorMessage = "Jenis Lapangan wajib dipilih")]
        public string JenisLapangan { get; set; }

        [XmlElement("harga_per_jam")]
        [Required(ErrorMessage = "Harga wajib diisi")]
        public decimal HargaPerJam { get; set; }

        [XmlElement("status")]
        public string Status { get; set; }
    }
}