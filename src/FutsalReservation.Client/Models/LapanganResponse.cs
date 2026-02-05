using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace FutsalReservationClient.Models
{
    [XmlRoot("ArrayOfLapanganDTO")]
    public class LapanganResponse
    {
        [XmlElement("LapanganDTO")]
        public List<LapanganModel> Items { get; set; }
    }
}