using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FutsalReservationAPI.Models
{
    public class ReservasiDTO
    {
        public int id_reservasi { get; set; }
        public string kode_booking { get; set; }
        public int? id_pelanggan { get; set; }
        public int? id_lapangan { get; set; }
        public System.DateTime? tanggal { get; set; }
        public System.TimeSpan? jam_mulai { get; set; }
        public System.TimeSpan? jam_selesai { get; set; }
        public int? durasi { get; set; }
        public decimal? total_harga { get; set; }
        public string status_reservasi { get; set; }
        public string status_pembayaran { get; set; }
        public string metode_pembayaran { get; set; }
        public string catatan { get; set; }

        // Untuk include relasi
        public PelangganDTO pelanggan { get; set; }
        public LapanganDTO lapangan { get; set; }
    }
}