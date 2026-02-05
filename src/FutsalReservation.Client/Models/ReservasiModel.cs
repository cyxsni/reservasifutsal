using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace FutsalReservationClient.Models
{
    [XmlRoot("ReservasiDTO")]
    [XmlType("ReservasiDTO")]
    public class ReservasiModel
    {
        [XmlElement("id_reservasi")]
        public int IdReservasi { get; set; }

        [XmlElement("kode_booking")]
        public string KodeBooking { get; set; }

        [XmlElement("id_pelanggan")]
        [Required(ErrorMessage = "Pelanggan wajib dipilih")]
        public int IdPelanggan { get; set; }

        [XmlElement("id_lapangan")]
        [Required(ErrorMessage = "Lapangan wajib dipilih")]
        public int IdLapangan { get; set; }

        [XmlElement("tanggal")]
        [Required(ErrorMessage = "Tanggal main wajib diisi")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Tanggal { get; set; }

        [XmlIgnore]
        public TimeSpan JamMulai { get; set; }

        [XmlIgnore]
        public TimeSpan JamSelesai { get; set; }

        [XmlElement("jam_mulai")] 
        public string JamMulaiString
        {
            get { return JamMulai.ToString(@"hh\:mm\:ss"); }
            set { JamMulai = TimeSpan.Parse(value); }
        }

        [XmlElement("jam_selesai")] 
        public string JamSelesaiString
        {
            get { return JamSelesai.ToString(@"hh\:mm\:ss"); }
            set { JamSelesai = TimeSpan.Parse(value); }
        }

        [XmlElement("durasi")]
        public int Durasi { get; set; }

        [XmlElement("total_harga")]
        public decimal TotalHarga { get; set; }

        [XmlElement("status_reservasi")]
        public string StatusReservasi { get; set; }

        [XmlElement("status_pembayaran")]
        public string StatusPembayaran { get; set; }

        [XmlElement("metode_pembayaran")]
        public string MetodePembayaran { get; set; }

        [XmlElement("catatan")]
        public string Catatan { get; set; }

        [XmlElement("bukti_pembayaran")]
        public string BuktiPembayaran { get; set; }


        [XmlElement("pelanggan")]
        public PelangganModel Pelanggan { get; set; }

        [XmlElement("lapangan")]
        public LapanganModel Lapangan { get; set; }

        [XmlIgnore]
        public string NamaPelanggan => Pelanggan != null ? Pelanggan.NamaPelanggan : "-";

        [XmlIgnore]
        public string NamaLapangan => Lapangan != null ? Lapangan.NamaLapangan : "-";
    }
}