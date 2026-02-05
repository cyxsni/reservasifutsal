using System.Threading.Tasks;
using System.Web.Mvc;
using FutsalReservationClient.Models;
using FutsalReservationClient.Services;
using FutsalReservationClient.Helpers;

namespace FutsalReservationClient.Controllers
{
    public class AuthController : Controller
    {
        // GET: /Auth/Login
        public ActionResult Login()
        {
            Session.Clear();
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(UserLoginModel model)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== MODEL BINDING ===");
                System.Diagnostics.Debug.WriteLine($"Username: '{model?.Username}'");
                System.Diagnostics.Debug.WriteLine($"Password: '{model?.Password}'");
                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

                if (!ModelState.IsValid)
                {
                    ViewBag.ErrorMessage = "Form tidak valid";
                    return View(model);
                }

                if (model == null || string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
                {
                    ViewBag.ErrorMessage = "Username dan Password harus diisi";
                    return View(model);
                }

                var api = new ApiService();

                string xmlRequest = XmlHelper.Serialize(model);

                System.Diagnostics.Debug.WriteLine("=== XML REQUEST SENT ===");
                System.Diagnostics.Debug.WriteLine(xmlRequest);

                string xmlResponse = await api.Post("auth/login", xmlRequest);

                System.Diagnostics.Debug.WriteLine("=== XML RESPONSE RECEIVED ===");
                System.Diagnostics.Debug.WriteLine(xmlResponse);

                LoginResponse result = XmlHelper.Deserialize<LoginResponse>(xmlResponse);

                System.Diagnostics.Debug.WriteLine("=== DESERIALIZED RESULT ===");
                System.Diagnostics.Debug.WriteLine($"Success: {result.Success}");
                System.Diagnostics.Debug.WriteLine($"Message: {result.Message}");

                if (result.Success)
                {
                    Session["UserId"] = result.IdUser;
                    Session["Username"] = result.Username;
                    Session["Role"] = result.Role;
                    Session["NamaLengkap"] = result.NamaLengkap;
                    Session["IdPelanggan"] = result.IdUser;

                    TempData["SuccessMessage"] = "Login berhasil! Selamat datang, " + result.NamaLengkap;
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.ErrorMessage = result.Message;
                return View(model);
            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal login: " + ex.Message;
                System.Diagnostics.Debug.WriteLine("=== LOGIN ERROR ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return View(model);
            }
        }

        // GET: /Auth/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            TempData["SuccessMessage"] = "Anda berhasil logout";
            return RedirectToAction("Login");
        }
    }
}