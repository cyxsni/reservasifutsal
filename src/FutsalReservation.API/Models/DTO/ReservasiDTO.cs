using System;
using System.Xml.Serialization;

namespace FutsalReservationAPI.Models
{
    [XmlRoot("ReservasiDTO", Namespace = "")]
    public class ReservasiDTO
    {
        public int id_reservasi { get; set; }
        public string kode_booking { get; set; }
        public int id_pelanggan { get; set; }
        public int id_lapangan { get; set; }
        public DateTime tanggal { get; set; }

        [XmlIgnore]
        public TimeSpan jam_mulai { get; set; }

        [XmlIgnore]
        public TimeSpan jam_selesai { get; set; }


        [XmlElement("jam_mulai")]
        public string JamMulaiString
        {
            get { return jam_mulai.ToString(@"hh\:mm\:ss"); }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    jam_mulai = TimeSpan.Parse(value);
            }
        }

        [XmlElement("jam_selesai")]
        public string JamSelesaiString
        {
            get { return jam_selesai.ToString(@"hh\:mm\:ss"); }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    jam_selesai = TimeSpan.Parse(value);
            }
        }

        public int durasi { get; set; }
        public decimal total_harga { get; set; }
        public string status_reservasi { get; set; }
        public string status_pembayaran { get; set; }
        public string metode_pembayaran { get; set; }
        public string catatan { get; set; }
        public string bukti_pembayaran { get; set; }

        public PelangganDTO pelanggan { get; set; }
        public LapanganDTO lapangan { get; set; }
    }
}