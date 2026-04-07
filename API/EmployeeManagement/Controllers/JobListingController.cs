using Data.Models.Entities;
using EmployeeManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobListingController : ControllerBase
    {
        private readonly HRDbContext _hRDbContext;

        private static IWebHostEnvironment _webHostEnvironment;

        public JobListingController(IWebHostEnvironment webHostEnvironment, HRDbContext hRDbContext)
        {
            _webHostEnvironment = webHostEnvironment;

            _hRDbContext = hRDbContext;
        }

        [HttpPost]
        public async Task<string> Upload([FromForm] Listing obj)
        {
            if (obj.files.Length > 0)
            {
                try
                {
                    
                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("notification@dahabshiil.so");
                    //mail.To.Add("abdulaziz.oday@dahabshiil.com");

                    string topeople = "";
                    var people = await this._hRDbContext.profiles.ToListAsync();


                    int i = 0;
                    //people.Count();
                    foreach (var person in people)
                    {
                        i++;
                        if (i < people.Count())
                        {
                            topeople += person.Email + ",";
                        }
                        else
                        {
                            topeople += person.Email;
                        }
                    }

                    mail.To.Add(topeople);

                    SmtpClient client = new SmtpClient();
                    client.Port = 587;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential("notification@dahabshiil.so", "mzaikvvmzmiqmhzn");
                    client.EnableSsl = true;
                    client.Host = "smtp.gmail.com";
                    mail.Subject = "[Tijaabo] New Job: " + obj.Title;
                    mail.Body += "\n";
                    //HTML email begin
                    mail.Body = "<table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:600px'>\r\n " +
                            "<tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n      " +
                            "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n   " +
                            "<table align='center' style='margin:0 auto;background:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n             " +
                            "<tbody>\r\n      " +
                            "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n               " +
                            "<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n            " +
                            "<table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n" +
                            "<tbody>\r\n  " +
                            "<tr style='padding:0;text-align:left;vertical-align:top'>\r\n   " +
                            "<th align='center' style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;width:608px'>\r\n<table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n    <tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n<a href='https://www.dahabprocurement.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' data-saferedirecturl='https://www.google.com/url?hl=en&amp;q=https://account.dahabshiil.com&amp;source=gmail&amp;ust=1646299277134000&amp;usg=AOvVaw1uFS-e7ZzDVTXZ7c3kgL4p'>\r\n    <img src='https://www.dahabtechnology.com/images/Dahabshiil.jpeg' style='border:none;clear:both;display:block;margin:25px auto;max-width:150px;outline:0;text-decoration:none;width:auto' width='600' alt=''>\r\n</a>\r\n            </th>\r\n            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n            </th>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n<table align='center' style='margin:0 auto;background:#fefefe;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px'>\r\n    <td>\r\n" +
                            "<div>\r\n           " +
                            "<p style='text-align:left'><span style='color:#1e4987'><span style='font-family:Arial,Helvetica,sans-serif'><strong><span style='font-size:18px'>" + obj.Title + "</span></strong></span></span></p>\r\n            <p>\r\n<span style='color:#1e4987'>\r\n    <span style='font-family:Arial,Helvetica,sans-serif; font-size:14px;'>\r\n   " +
                            "HR dahabshiil has pubished a new job (See attachment).  " +
                            ".<p> If you are interested, send your CV to HR office before " + obj.Deadline.ToShortDateString() + "</p><br />" +
                            "Login to <a href = 'hr.dahabtechnology.com'> HR Application </a> for more info " +
                        "<!--, please see more details about the travel in <a href='{Link}' style='color: #509e2fff'>here</a>-->.\r\n     " +
                        "</span>\r\n</span>\r\n            </p>\r\n            <p>\r\n<span style='color:#1e4987'>\r\n    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n    </span>\r\n</span>\r\n            </p>\r\n            <p>\r\n<span style='color:#1e4987'>\r\n    <span style='font-family: Arial,Helvetica,sans-serif; font-size: 14px;'>\r\n        Regards,<br>\r\n        Dahabshiil HR Team\r\n    </span>\r\n</span>\r\n            </p>\r\n        </div>\r\n    </td>\r\n</table>\r\n<table style='margin:0 auto;background:#f7f9fc;background-color:#fff;border-collapse:collapse;border-spacing:0;padding:0;text-align:inherit;vertical-align:top;width:600px' align='center'>\r\n    <tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n            <td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n<table style='border-collapse:collapse;border-spacing:0;display:table;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n    <tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n            <th style='margin:0 auto;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0 16px;text-align:left;width:584px'>\r\n<table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n    <tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left'>\r\n<table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n    <tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n            <td height='10px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:10px;font-weight:400;line-height:10px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n<center style='min-width:552px;width:100%'>\r\n    <table align='center' style='margin:0 auto;border-collapse:collapse;border-spacing:0;float:none;padding:0;text-align:center;vertical-align:top;width:auto!important'>\r\n        <tbody>\r\n            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n<td style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n    <table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n        <tbody>\r\n            <tr style='padding:0;text-align:left;vertical-align:top'>\r\n<th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n    <a href='https://travel.dahabshiil.com' style='margin:0;color:#575dc4;font-family: Open Sans ,Arial,sans-serif;font-weight:400;line-height:1.8;padding:0;text-align:left;text-decoration:none' target='_blank' >\r\n        <small style='color:#1e4987;font-size:70%'>\r\n          \r\n        </small>\r\n    </a>\r\n</th>\r\n<th style='margin:0 auto;color:#6a7785;float:none;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:10px;text-align:center'>\r\n              \r\n        <small style='color:#1e4987;font-size:70%'>\r\n        \r\n        </small>\r\n    </a>\r\n</th>\r\n            </tr>\r\n        </tbody>\r\n    </table>\r\n</td>\r\n            </tr>\r\n        </tbody>\r\n    </table>\r\n</center>\r\n<p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n    <small style='color:#cacaca;font-size:70%'>\r\n        You received this e-mail because you have Dahabshiil account associated with this e-mail address.\r\n        If you haven't received this account, please contact us at\r\n        <a href='mailto:abdulaziz.oday@dahabshiil.com' target='_blank'>abdulaziz.oday@dahabshiil.com</a>\r\n    </small>\r\n</p>\r\n<p style='margin:0 0 5px;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0;text-align:center'>\r\n    <small style='color:#cacaca;font-size:70%'>\r\n        Dahabshiil Group | © 2023 Dahabshiil Group.\r\n        All Rights Reserved\r\n    </small>\r\n</p>\r\n<table style='border-collapse:collapse;border-spacing:0;padding:0;text-align:left;vertical-align:top;width:100%'>\r\n    <tbody>\r\n        <tr style='padding:0;text-align:left;vertical-align:top'>\r\n            <td height='5px' style='margin:0;border-collapse:collapse!important;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:5px;font-weight:400;line-height:5px;padding:0;text-align:left;vertical-align:top;word-wrap:break-word'>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n            </th>\r\n            <th style='margin:0;color:#6a7785;font-family: Open Sans ,Arial,sans-serif;font-size:16px;font-weight:400;line-height:1.8;padding:0!important;text-align:left;width:0'></th>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n            </th>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>\r\n            </td>\r\n        </tr>\r\n    </tbody>\r\n</table>";


                    //HTML email end

                    

                    mail.IsBodyHtml = true;
                    

                    obj.filepath = obj.files.FileName;

                    obj.datecreated = DateTime.Now;
                    var result = await _hRDbContext.listings.AddAsync(obj);

                    await _hRDbContext.SaveChangesAsync();

                    if (!Directory.Exists(_webHostEnvironment.WebRootPath + "\\JobListings\\"))
                    {
                        Directory.CreateDirectory(_webHostEnvironment.WebRootPath + "\\JobListings\\");
                    }

                    using (FileStream fileStream = System.IO.File.Create(_webHostEnvironment.WebRootPath + "\\JobListings\\" + obj.files.FileName))
                    {
                        obj.files.CopyTo(fileStream);
                        fileStream.Flush();
                        
                    }

                    // Create  the file attachment for this email message.
                    var file = obj.files.OpenReadStream();
                    Attachment data = new Attachment(_webHostEnvironment.WebRootPath + "\\JobListings\\" + obj.files.FileName, MediaTypeNames.Application.Octet);
                    // Add time stamp information for the file.
                    ContentDisposition disposition = data.ContentDisposition;
                    disposition.CreationDate = System.DateTime.Now;
                    disposition.ModificationDate = System.DateTime.Now;
                    disposition.ReadDate = System.DateTime.Now;
                    // Add the file attachment to this email message.
                    mail.Attachments.Add(data);
                    client.Send(mail);

                    return "\\JobListings\\" + obj.files.FileName;

                }
                catch (Exception ex)
                {
                    return ex.ToString();
                }
            }
            else
            {
                return "Upload Failed";
            }
        }

        [HttpGet("OpenJobs")]

        public async Task<ActionResult<IEnumerable<Listing>>> GetOpenJobs()
        {
            try
            {
                var joblisting = await _hRDbContext.listings.Where(l => l.Deadline >= System.DateTime.Now).OrderBy(listing => listing.datecreated).Reverse().ToListAsync();


                if (joblisting == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(joblisting);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPost]
        [Route("download/{id}")]

        public async Task<ActionResult> download(int id)
        {
            var provider = new FileExtensionContentTypeProvider();



            var document = await _hRDbContext.listings.FindAsync(id);

            if (document == null)

                return NotFound();

            var file = Path.Combine(_webHostEnvironment.WebRootPath + "\\JobListings\\" + document.filepath);

            // string contentType;

            if (provider.TryGetContentType(file, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            else
            {
                return NotFound();
            }

            byte[] fileBytes;

            if (System.IO.File.Exists(file))
            {
                fileBytes = System.IO.File.ReadAllBytes(file);
            }
            else
            {
                return NotFound();
            }

            return File(fileBytes, contentType, document.filepath);
        }
    }
}
