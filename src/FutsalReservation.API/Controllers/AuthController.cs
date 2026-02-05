using System.Linq;
using System.Web.Http;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using FutsalReservationAPI.Models;

namespace FutsalReservationAPI.Controllers
{
    public class AuthController : ApiController
    {
        FutsalDBEntities db = new FutsalDBEntities();

        [HttpPost]
        [Route("api/auth/login")]
        public HttpResponseMessage Login()
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;

                System.Diagnostics.Debug.WriteLine("=== API RAW BODY ===");
                System.Diagnostics.Debug.WriteLine(xmlBody);

                var requestSerializer = new XmlSerializer(typeof(UserLoginDTO));
                UserLoginDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (UserLoginDTO)requestSerializer.Deserialize(reader);
                }

                System.Diagnostics.Debug.WriteLine("=== API DESERIALIZED ===");
                System.Diagnostics.Debug.WriteLine($"Username: '{dto?.Username}'");
                System.Diagnostics.Debug.WriteLine($"Password: '{dto?.Password}'");

                LoginResponseDTO response;

                if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Password))
                {
                    response = new LoginResponseDTO
                    {
                        Success = false,
                        Message = "Username dan password harus diisi"
                    };
                }
                else
                {
                    var admin = db.users.FirstOrDefault(u =>
                        u.username == dto.Username && u.password == dto.Password);

                    if (admin != null)
                    {
                        response = new LoginResponseDTO
                        {
                            Success = true,
                            Username = admin.username,
                            Role = admin.role,
                            NamaLengkap = admin.nama_lengkap,
                            IdUser = admin.id_user,
                            Message = "Login berhasil sebagai Admin"
                        };
                    }
                    else
                    {
                        var pelanggan = db.pelanggan.FirstOrDefault(p =>
                            p.username == dto.Username && p.password == dto.Password);

                        if (pelanggan != null)
                        {
                            response = new LoginResponseDTO
                            {
                                Success = true,
                                Username = pelanggan.username,
                                Role = pelanggan.role,
                                NamaLengkap = pelanggan.nama_pelanggan,
                                IdUser = pelanggan.id_pelanggan,
                                Message = "Login berhasil sebagai User"
                            };
                        }
                        else
                        {
                            response = new LoginResponseDTO
                            {
                                Success = false,
                                Message = "Username atau password salah"
                            };
                        }
                    }
                }

                var responseSerializer = new XmlSerializer(typeof(LoginResponseDTO));
                var namespaces = new XmlSerializerNamespaces();
                namespaces.Add("", ""); 

                string xmlResponse;
                using (var sw = new StringWriter())
                {
                    responseSerializer.Serialize(sw, response, namespaces);
                    xmlResponse = sw.ToString();
                }

                System.Diagnostics.Debug.WriteLine("=== API RESPONSE XML ===");
                System.Diagnostics.Debug.WriteLine(xmlResponse);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(xmlResponse, Encoding.UTF8, "application/xml")
                };
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=== API ERROR ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                var errorResponse = new LoginResponseDTO
                {
                    Success = false,
                    Message = "Error: " + ex.Message
                };

                var serializer = new XmlSerializer(typeof(LoginResponseDTO));
                string xmlError;
                using (var sw = new StringWriter())
                {
                    serializer.Serialize(sw, errorResponse);
                    xmlError = sw.ToString();
                }

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(xmlError, Encoding.UTF8, "application/xml")
                };
            }
        }
    }
}