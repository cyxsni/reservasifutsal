using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FutsalReservationAPI.Models
{
    public class UserDTO
    {
        public int id_user { get; set; }
        public string username { get; set; }
        public string nama_lengkap { get; set; }
        public string role { get; set; }
    }
}