using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FutsalReservationAPI.Models
{
    public class LapanganDTO
    {
        public int id_lapangan { get; set; }
        public string kode_lapangan { get; set; }
        public string nama_lapangan { get; set; }
        public string jenis_lapangan { get; set; }
        public decimal? harga_per_jam { get; set; }
        public string status { get; set; }
    }
}