using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Authentication;
using EmployeeManagement.Data;
using EmployeeManagement.Helpers;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Net;
using System.IO;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly HRDbContext _AppDbContext;
        public AccountController(HRDbContext appDbContext)
        {
            _AppDbContext = appDbContext;
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        //public ActionResult<UserSession> Login([FromBody] LoginRequest loginRequest)
        public async Task<ActionResult<UserSession>> LoginAsync([FromBody] LoginRequest loginRequest)
        {
            var jwtAuthenticationManager = new JwtAuthenticationManager(_AppDbContext);

            //var userSession = jwtAuthenticationManager.GenerateJwtToken(loginRequest.email, loginRequest.Password);

            var userSession = jwtAuthenticationManager.GenerateJwtToken(loginRequest.email, loginRequest.Password);

            //Save userSession to database
            if (userSession != null)
            {
                _AppDbContext.userSessions.Add(userSession);
                _AppDbContext.SaveChanges();
            }

            if (userSession == null)
            {
                return Unauthorized();
            }
            else
            {
                

                //Generate OTP
                OTPGenerator otpGenerator = new OTPGenerator();
                string otp = otpGenerator.GenerateOTP(4);

                //Save OTP in OTPInfo
                OTPInfo oTPInfo = new OTPInfo()
                {
                    OTP = otp,
                    Email = userSession.UserName,
                    MobileNumber = userSession.CellPhone,
                    employeeId = userSession.EmployeeId,
                    ExpirationTime = DateTime.Now.AddMinutes(20)
                };

                _AppDbContext.OTPinfo.Add(oTPInfo);

                _AppDbContext.SaveChanges();

                //Send OTP via SMS
                try
                {
                    var helperApiClient = new HelperApiClient();
                    var phone = "654425779";
                    var message = "Your OTP is " + otp;

                    helperApiClient.SendMessage(phone, message);
                } catch (Exception e)
                {
                }

                //Send OTP via Email
                try
                {
                    //var supervisor = await _hRDbContext.profiles.FirstOrDefaultAsync(e => e.EmployeeId == newLeave.SupervisorId);
                        string email = userSession.UserName;
                        MailMessage mail = new MailMessage("notifications@dahabshiil.org", email);


                        SmtpClient client = new SmtpClient();
                        client.Port = 587;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.Credentials = new NetworkCredential("notifications@dahabshiil.org", "@Dahab0@01@A");
                        client.EnableSsl = true;
                        client.Host = "smtp.office365.com";
                        client.TargetName = "STARTTLS/smtp.office365.com";
                        mail.Subject = "OTP Code";

                    //                    string body = $@"
                    //    <!DOCTYPE html>
                    //    <html>
                    //    <head>
                    //      <title>One-Time Password (OTP)</title>
                    //      <style>
                    //        body {{
                    //          font-family: Arial, sans-serif;
                    //          background-color: #f6f6f6;
                    //          margin: 0;
                    //          padding: 0;
                    //        }}
                    //        .container {{
                    //          max-width: 600px;
                    //          margin: 0 auto;
                    //          padding: 20px;
                    //          background-color: #ffffff;
                    //          border-radius: 5px;
                    //          box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
                    //        }}
                    //        h1 {{
                    //          text-align: center;
                    //        }}
                    //        p {{
                    //          margin-bottom: 20px;
                    //        }}
                    //        .otp-container {{
                    //          display: flex;
                    //          align-items: center;
                    //          justify-content: center;
                    //          background-color: #f8f8f8;
                    //          border-radius: 5px;
                    //          padding: 10px;
                    //        }}
                    //        .otp {{
                    //          font-size: 24px;
                    //          font-weight: bold;
                    //          color: #333333;
                    //          margin: 0;
                    //          padding: 0;
                    //        }}
                    //      </style>
                    //    </head>
                    //    <body>
                    //      <div class=""container"">
                    //        <h1>One-Time Password (OTP)</h1>
                    //        <p>Dear {userSession.FullName},</p>
                    //        <p>Your one-time password (OTP) is:</p>
                    //        <div class=""otp-container"">
                    //          <p class=""otp"">{otp}</p> <!-- Replace with the actual OTP value -->
                    //        </div>
                    //        <p>Please use this OTP to complete your action.</p>
                    //        <p>Thank you!</p>
                    //      </div>
                    //    </body>
                    //    </html>
                    //";

                    //string otp = "555";

                    string body = $@"
<html lang='en'><head><meta http-equiv='Content-Type' content='text/html; charset=UTF-8'>
  
  <style type='text/css' nonce=''>
    body,
    td,
    div,
    p,
    a,
    input {{
      font-family: arial, sans-serif;
    }}
  </style>
  <meta http-equiv='X-UA-Compatible' content='IE=edge'>

  <style type='text/css' nonce=''>
    body,
    td {{
      font-size: 13px;
    }}

    a:link,
    a:active {{
      color: #1155cc;
      text-decoration: none;
    }}

    a:hover {{
      text-decoration: underline;
      cursor: pointer;
    }}

    a:visited {{
      color: #6611cc;
    }}

    img {{
      border: 0px;
    }}

    pre {{
      white-space: pre;
      white-space: -moz-pre-wrap;
      white-space: -o-pre-wrap;
      white-space: pre-wrap;
      word-wrap: break-word;
      max-width: 800px;
      overflow: auto;
    }}

    .logo {{
      left: -7px;
      position: relative;
    }}
  </style>
<style type='text/css' id='operaUserStyle'></style></head>

<body style=''>
  <div class='bodycontainer'>
    <table width='100%' cellpadding='0' cellspacing='0' border='0' class='message'>
      <tbody>

        <tr>
          <td colspan='2'>
            <table width='100%' cellpadding='12' cellspacing='0' border='0'>
              <tbody>
                <tr>
                  <td>
                    <div style='overflow: hidden'>
                      <font size='-1'><u></u>
                        <div>
                          <div style='
                                  height: 100%;
                                  margin: 0;
                                  padding: 0;
                                  width: 100%;
                                '>
                            <center>
                              <table style='
                                      border-collapse: collapse;
                                      height: 100%;
                                      margin: 0;
                                      padding: 0;
                                      width: 100%;
                                    ' width='100%' height='100%' cellspacing='0' cellpadding='0' border='0' align='center'>
                                <tbody>
                                  <tr>
                                    <td style='
                                            height: 100%;
                                            margin: 0;
                                            padding: 0;
                                            width: 100%;
                                          ' valign='top' align='center'>
                                      <table style='border-collapse: collapse' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                        <tbody>
                                          <tr>
                                            <td valign='top' align='center' style='
                                                    background-color: #eff2f7;
                                                  '>
                                              <table style='
                                                      border-collapse: collapse;
                                                      max-width: 600px !important;
                                                    ' width='100%' cellspacing='0' cellpadding='0' border='0' align='center'>
                                                <tbody>
                                                  <tr>
                                                    <td valign='top'>
                                                      <table style='
                                                              min-width: 100%;
                                                              border-collapse: collapse;
                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                                        <tbody>
                                                </tbody>
                                              </table>
                                            </td>
                                          </tr>
                                          <tr>
                                            <td style='
                                                    background: #eff2f7;
                                                    border-top: 0;
                                                    border-bottom: 0;
                                                    padding: 50px 0;
                                                  ' valign='top' align='center'>
                                              <table style='
                                                      border-collapse: collapse;
                                                      max-width: 600px !important;
                                                    ' width='100%' cellspacing='0' cellpadding='0' border='0' align='center'>
                                                <tbody>
                                                  <tr>
                                                    <td class='m_3809800407978548718e-body-container' style='
                                                            background: transparent;
                                                            border-top: 0;
                                                            border-bottom: 0;
                                                            padding-top: 0;
                                                            padding-bottom: 0;
                                                          ' valign='top'>
                                                      <table style='
                                                              background-color: #ffffff;
                                                              min-width: 100%;
                                                              border-collapse: collapse;
                                                              border-radius: 4px;
                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                                        <tbody>
                                                          <tr>
                                                            <td valign='top'>
                                                              <table style='
                                                                      max-width: 100%;
                                                                      min-width: 100%;
                                                                      border-collapse: collapse;
                                                                    ' width='100%' cellspacing='0' cellpadding='0' border='0' align='left'>
                                                                <tbody>
                                                                  <tr>
                                                                    <td valign='top'>
                                                                      <table style='
                                                                              min-width: 100%;
                                                                              border-collapse: collapse;
                                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0' align='left'>
                                                                        <tbody>
                                                                          <tr>
                                                                            <td style='
                                                                                    background-color: transparent;
                                                                                    text-align: center;
                                                                                  ' valign='top'>
                                                                             <div style='background-image: url('https://hrapi.dahabtechnology.com/img/leavebanner.png'); background-size: 100% auto; background-repeat: no-repeat; width: 100%;'>
                                                <img src='https://hrapi.dahabtechnology.com/img/leavebanner.png' style='width:600px;'>                                                                             
</div>
                                                                            </td>
                                                                          </tr>
                                                                        </tbody>
                                                                      </table>
                                                                    </td>
                                                                  </tr>
                                                                </tbody>
                                                              </table>
                                                            </td>
                                                          </tr>
                                                                  <tr>
                                                                    <td class='m_3809800407978548718res-l-r-20' style='
                                                                            padding-top: 0;
                                                                            padding: 30px
                                                                              50px;
                                                                            word-break: break-word;
                                                                            color: #8492a6;
                                                                            font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 16px;='' line-height:='' 150%;='' text-align:='' left;='' '='' valign='top'>
                                                                      <center><h1 style='
                                                                              display: block;
                                                                              margin: 0
                                                                                0
                                                                                30px
                                                                                0;
                                                                              padding: 0;
                                                                              color: #1f2d3d;
                                                                              font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 28px;='' font-style:='' normal;='' font-weight:='' bold;='' line-height:='' 150%;='' letter-spacing:='' text-align:='' center;='' '=''>
                                                                        OTP Validation
                                                                        <br>
                                                                      </h1></center>
                                                                      <p style='
                                                                              margin: 0
                                                                                0
                                                                                50px
                                                                                0;
                                                                              padding: 0;
                                                                              color: #8492a6;
                                                                              font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 16px;='' line-height:='' 150%;='' text-align:='' center;='' '=''>
                                                                        Dear {userSession.FullName}, you have requested OTP / Password
                                                                        validation. To proceed, please use the following
                                                                        OTP:
                                                                      </p>
                                                                      <table style='
                                                                              margin-bottom: 0;
                                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                                                        <tbody>
                                                                          <tr>
                                                                            <td valign='middle' align='center'>
                                                                              <p style='
                                                                                      margin: 0
                                                                                        0
                                                                                        10px
                                                                                        0;
                                                                                      padding: 0;
                                                                                      color: #8492a6;
                                                                                      font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 16px;='' line-height:='' 150%;='' text-align:='' center;='' '=''>
                                                                                <span style='
                                                                                        font-weight: 700;
                                                                                        color: #1f2d3d;
                                                                                      '>Your OTP code is</span>
                                                                              </p>
                                                                              <p style='
                                                                                      margin: 0
                                                                                        0
                                                                                        0
                                                                                        0;
                                                                                      text-align: center;
                                                                                      line-height: 1;
                                                                                    '>
                                                                                <span style='
                                                                                        font-weight: 700;
                                                                                        color: #1f2d3d;
                                                                                        padding-left: 30px;
                                                                                        padding-right: 20px;
                                                                                        display: inline-block;
                                                                                        font-size: 36px;
                                                                                        height: 70px;
                                                                                        letter-spacing: 10px;
                                                                                        vertical-align: middle;
                                                                                        line-height: 70px;
                                                                                        border-radius: 4px;
                                                                                        text-align: center;
                                                                                      '>{otp}</span>
                                                                              </p>
                                                                            </td>
                                                                          </tr>
                                                                        </tbody>
                                                                      </table>
                                                                    </td>
                                                                  </tr>
                                                                </tbody>
                                                              </table>
                                                            </td>
                                                          </tr>
                                                        </tbody>
                                                      </table>
                                                    </td>
                                                  </tr>
                                                </tbody>
                                              </table>
                                            </td>
                                          </tr>
                                          <tr>
                                            <td style='
                                                    background-color: #ffffff;
                                                    padding-top: 30px;
                                                    padding-bottom: 20px;
                                                  ' valign='top' align='center'>
                                              <table style='
                                                      border-collapse: collapse;
                                                      max-width: 600px !important;
                                                    ' width='100%' cellspacing='0' cellpadding='0' border='0' align='center'>
                                                <tbody>
                                                  <tr>
                                                    <td style='
                                                            background-color: transparent;
                                                            border-top: 0;
                                                            border-bottom: 0;
                                                            padding-top: 0;
                                                            padding-bottom: 0;
                                                          ' valign='top'>
                                                      <table style='
                                                              min-width: 100%;
                                                              border-collapse: collapse;
                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                                        <tbody>
                                                          <tr>
                                                            <td style='
                                                                    padding: 0
                                                                      15px;
                                                                  ' valign='top'>
                                                              <p style='
                                                                      margin: 0;
                                                                      padding-bottom: 0px;
                                                                      color: #3c4858;
                                                                      font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 12px;='' line-height:='' 26px;='' text-align:='' center;='' font-weight:='' 500;='' '=''>
                                                                If you didn't request this, please contact HR application
                                                                support team immediately.
                                                                .
                                                              </p>
                                                              <p style='
                                                                      margin: 0;
                                                                      padding-bottom: 15px;
                                                                      color: #3c4858;
                                                                      font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 12px;='' line-height:='' 26px;='' text-align:='' center;='' font-weight:='' 500;='' '=''>
                                                                WhatsApp:
                                                                <a style='
                                                                       color: #3498db; text-decoration: none; font-weight: 600;' href='https://wa.me/252654425779' target='_blank'>+252
                                                                  65 4425779</a>.
                                                              </p>
                                                            </td>
                                                          </tr>
                                                        </tbody>
                                                      </table>

                                                      <table style='
                                                              background-color: #ffffff;
                                                              min-width: 100%;
                                                              border-collapse: collapse;
                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0'>

                                                      </table>
                                                      <table style='
                                                              background-color: #ffffff;
                                                              min-width: 100%;
                                                              border-collapse: collapse;
                                                            ' width='100%' cellspacing='0' cellpadding='0' border='0'>
                                                        <tbody>
                                                          <tr>
                                                            <td style='
                                                                    padding-top: 0;
                                                                    padding-right: 15px;
                                                                    padding-left: 15px;
                                                                  ' valign='top' align='center'>
                                                              <table style='
                                                                      border-collapse: separate !important;
                                                                    ' cellspacing='0' cellpadding='0' border='0'>
                                                                <tbody>
                                                                  <tr>
                                                                    <td valign='middle' align='center'>
                                                                      <p style='margin: 0; color: #8492a6;
                                                                      font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 12px;='' line-height:='' 150%;='' text-align:='' center;'=''>© DahabHR {DateTime.Now.Year}</p>
                                                                      <p style='margin: 0;color: #8492a6;
                                                                      font-family: ' montserrat',='' helvetica,='' arial,='' sans-serif='' !important;='' font-size:='' 12px;='' line-height:='' 150%;='' text-align:='' center;'=''>Powered by Dahabshiil Group
                                                                      </p>

                                                                    </td>
                                                                  </tr>
                                                                </tbody>
                                                              </table>
                                                            </td>
                                                          </tr>
                                                        </tbody>
                                                      </table>
                                                    </td>
                                                  </tr>
                                                </tbody>
                                              </table>
                                            </td>
                                          </tr>
                                          <tr>
                                            <td style='
                                                    background-color: #eff2f7;
                                                  '></td>
                                          </tr>
                                        </tbody>
                                      </table>
                                    </td>
                                  </tr>
                                </tbody>
                              </table>
                            </center>
                          </div>
                        </div>
                      </font>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

</body></html>
";
                    //string formattedBody = string.Format(body, otp);
                    mail.Body = body;

                    mail.IsBodyHtml = true;
                        client.Send(mail);
                    
                }
                catch (Exception ex)
                {
                    //return BadRequest(ex.Message);
                }

                SoapSMSSender smsSender = new SoapSMSSender();
                string phoneNumber = "654425779";
                string text = "Hello, this is a test message.";
                smsSender.SendSoapSMS(phoneNumber, text);

                return Ok(new { user = userSession });
            }

        }

        [HttpGet]
        [Route("Session")]
        public ActionResult Session()
        {
            var jwtAuthenticationManager = new JwtAuthenticationManager(_AppDbContext);

            var bearerAuth = Request.Headers.Authorization.ToString().Split(" ")[1];
            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(bearerAuth);
            var email = token.Claims.Single(c => c.Type == "unique_name").Value;

            var useraccount = _AppDbContext.users.FirstOrDefault(user => user.email == email);

            //var employee = _AppDbContext.profiles.FirstOrDefault(p => p.Email == email);

            if (useraccount== null)
            {
                return Unauthorized();
            }
            else
            {
                var userSession = new UserSession
                {
                    UserName = useraccount.email,
                    Role = useraccount.type,
                    //EmployeeId = employee.EmployeeId,
                    //Token = token,
                    //ExpireIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.Now).TotalSeconds
                };
                return Ok(new { user = userSession});
            }

        }
        [HttpPut("ChangePassword")]
        public async Task<ActionResult<IEnumerable<Users>>> ChangePassword(Users user)
        {
            var result = await _AppDbContext.users.FirstOrDefaultAsync(us=>us.email == user.email);
            if (result != null) {
                if (user.oldPassword == result.password)
                {
                    result.password = user.password;
                    result.defaultPassword = user.defaultPassword;
                    _AppDbContext.SaveChanges();
                    return Ok(user);
                } else { 
                    return BadRequest("Passwords do not match"); 
                }
            }
            return NotFound(user);
            //return BadRequest(user);
        }

        [HttpPost ("CheckOTP")]
        public async Task<ActionResult<OTPInfo>> CheckOTP(OTPInfoDto oTPInfoDto)
        {
            var result = await _AppDbContext.OTPinfo.FirstOrDefaultAsync(o => o.Email == oTPInfoDto.Email && o.OTP == oTPInfoDto.OTP && o.ExpirationTime > DateTime.Now);
            if (result != null)
            {
                //Set the status of leaves to Completed when the EndDate is due
                var completedleaves = _AppDbContext.leaves.Where(l => l.EndDate <= DateTime.Now && l.Status == "Active");
                if (completedleaves.Any())
                {
                    foreach (var leave in completedleaves)
                    {
                        leave.Status = "Completed";
                    }
                   await _AppDbContext.SaveChangesAsync();
                }

               return Ok("good");
            }
            //return NotFound(user);
            return NotFound("bad");
            //return BadRequest(user);
        }

        [HttpPost("Block")]
        public async Task<ActionResult<Blocked>> Block(Blocked blocked)
        {
            _AppDbContext.blocked.Add(blocked);
            _AppDbContext.SaveChanges();
            return Ok(blocked);
        }

        [HttpGet("CheckBlock/{ip}")]
        public async Task<ActionResult<Blocked>> CheckBlock(string ip)
        {
            DateTime thirtyMinutesAgo = DateTime.Now.AddMinutes(-30);
            var block = _AppDbContext.blocked.FirstOrDefault(bl => bl.IpAddress.Equals(ip) && bl.Timestamp > thirtyMinutesAgo);
            //var block = _AppDbContext.blocked.FirstOrDefault(bl => bl.IpAddress.Equals(ip) && bl.Timestamp > DateTime.Now);
            if (block != null)
            {
                return Ok("Blocked");
            } else { return Ok("Not blocked"); }
            
        }

        //[HttpPost("SMS")]
        //public async Task<ActionResult> SMS()
        //{
        //    SoapSMSSender smsSender = new SoapSMSSender();
        //    string phoneNumber = "654425779";
        //    string message = "Hello, this is a test message.";
        //    smsSender.SendSoapSMS(phoneNumber, message);

        //    try
        //    {
        //        smsSender.SendSoapSMS(phoneNumber, message);
        //        return Ok("sent");
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.Message);
        //    }
        //}

        [HttpPut("UpdateSession")]
        public async Task<ServiceResponse<UserSession>> UpdateUserSession(UserSession userSession)
        {
            ServiceResponse<UserSession> response = new ServiceResponse<UserSession>();

            try
            {
                var session = await _AppDbContext.userSessions.FirstOrDefaultAsync(l => l.Id == userSession.Id);


                if (session != null)
                {
                    session.otpPassed = true;

                    await _AppDbContext.SaveChangesAsync();

                    response.Data = session;
                    response.Message = "OTP Passed";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Session not found";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
