using Microsoft.AspNetCore.Mvc;
using SurekhGraphics.Models;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace SurekhGraphics.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Products()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Get SMTP settings from appsettings.json
                    var smtpHost = _configuration["EmailSettings:SmtpHost"];
                    var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                    var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
                    var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
                    var fromEmail = _configuration["EmailSettings:FromEmail"];
                    var toEmail = _configuration["EmailSettings:ToEmail"];

                    // Check if SMTP is configured
                    if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUsername))
                    {
                        TempData["Error"] = "Email service is not configured. Please contact administrator.";
                        return View(model);
                    }

                    // Create email message
                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail ?? smtpUsername, "Surekh Graphics Website"),
                        Subject = $"New Enquiry: {model.Subject}",
                        Body = $@"
                            <h2>New Enquiry from Website</h2>
                            <p><strong>Name:</strong> {model.Name}</p>
                            <p><strong>Email:</strong> {model.Email}</p>
                            <p><strong>Phone:</strong> {model.Phone}</p>
                            <p><strong>Subject:</strong> {model.Subject}</p>
                            <p><strong>Message:</strong></p>
                            <p>{model.Message}</p>
                        ",
                        IsBodyHtml = true
                    };
                    mailMessage.To.Add(toEmail ?? smtpUsername);

                    // Send email
                    using (var smtpClient = new SmtpClient(smtpHost, smtpPort))
                    {
                        smtpClient.EnableSsl = true;
                        smtpClient.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                        await smtpClient.SendMailAsync(mailMessage);
                    }

                    TempData["Success"] = "Thank you for contacting us! We will get back to you soon.";
                    return RedirectToAction("Contact");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Failed to send message. Please try again later or contact us directly.";
                    return View(model);
                }
            }

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}