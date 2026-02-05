using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FutsalReservationAPI.Models
{
    public class PelangganDTO
    {
        public int id_pelanggan { get; set; }
        public string kode_pelanggan { get; set; }
        public string nama_pelanggan { get; set; }
        public string no_telp { get; set; }
        public string email { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string role { get; set; }
    }
}