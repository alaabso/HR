using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Data;
using EmployeeManagement.Repositories.Internfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace EmployeeManagement.Authentication
{
    public class JwtAuthenticationManager
    {


        public const string JWT_SECURITY_KEY = "yPkCqn4kSWLtaJwXvN2jGzpQRyTZ3gdXKt7FeBJP";

        private const int Jwt_TOKEN_VALIDITY_MINS = 20;

        private readonly HRDbContext _dbcontext;

        public JwtAuthenticationManager(HRDbContext dbContext)
        {
            _dbcontext = dbContext;
        }

        public UserSession? GenerateJwtToken(string username, string password)
        //public UserSession GenerateJwtToken(string username, string password, string phone)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            //Determine if the provided username is Email or phone
            if (IsEmail(username))
            {
                /* validating the user Credentials */

                var useraccount = _dbcontext.users.FirstOrDefault(user => user.email == username);

                //if (useraccount == null)
                //{
                //    useraccount = _dbcontext.users.FirstOrDefault(u => u.phone == phone && u.password == password);
                //}

                if (useraccount == null || useraccount.password != password)
                    return null;

                /* Generating JWT Token */

                var tokenExpiryTimeStamp = DateTime.Now.AddMinutes(Jwt_TOKEN_VALIDITY_MINS);
                var tokenkey = Encoding.ASCII.GetBytes(JWT_SECURITY_KEY);
                var claimIdentity = new ClaimsIdentity(new List<Claim>
            {
                new Claim(ClaimTypes.Name, useraccount.email),
                new Claim(ClaimTypes.Role, useraccount.type),

            }
                    );
                var signingCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenkey),
                    SecurityAlgorithms.HmacSha256Signature
                    );

                var securityTokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = claimIdentity,
                    Expires = tokenExpiryTimeStamp,
                    SigningCredentials = signingCredentials,
                    Issuer = "SupportTech",
                    Audience = "SupportTechClient"


                };
                var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
                var securityToken = jwtSecurityTokenHandler.CreateToken(securityTokenDescriptor);
                var token = jwtSecurityTokenHandler.WriteToken(securityToken);
                var profile = _dbcontext.profiles.FirstOrDefault(p => p.Email == useraccount.email);
                var employee = _dbcontext.employees.FirstOrDefault(p => p.EmployeeId == profile.EmployeeId);
                var userSession = new UserSession
                {
                    UserName = useraccount.email,
                    Role = useraccount.type,
                    Token = token,
                    ExpireIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.Now).TotalSeconds,
                    EmployeeId = profile.EmployeeId,
                    FullName = employee.FullName,
                    CellPhone = profile.Cellphone,
                };

                return userSession;
            }
            else if (IsPhone(username))
            {
                /* validating the user Credentials */

                var useraccount = _dbcontext.users.FirstOrDefault(user => user.phone == username);
                
                if (useraccount == null || useraccount.password != password)
                    return null;

                /* Generating JWT Token */

                var tokenExpiryTimeStamp = DateTime.Now.AddMinutes(Jwt_TOKEN_VALIDITY_MINS);
                var tokenkey = Encoding.ASCII.GetBytes(JWT_SECURITY_KEY);
                var claimIdentity = new ClaimsIdentity(new List<Claim>
            {
                new Claim(ClaimTypes.Name, useraccount.email),
                new Claim(ClaimTypes.Role, useraccount.type),

            }
                    );
                var signingCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenkey),
                    SecurityAlgorithms.HmacSha256Signature
                    );

                var securityTokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = claimIdentity,
                    Expires = tokenExpiryTimeStamp,
                    SigningCredentials = signingCredentials,
                    Issuer = "SupportTech",
                    Audience = "SupportTechClient"


                };
                var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
                var securityToken = jwtSecurityTokenHandler.CreateToken(securityTokenDescriptor);
                var token = jwtSecurityTokenHandler.WriteToken(securityToken);
                var profile = _dbcontext.profiles.FirstOrDefault(p => p.Email == useraccount.email);
                var employee = _dbcontext.employees.FirstOrDefault(p => p.EmployeeId == profile.EmployeeId);
                var userSession = new UserSession
                {
                    UserName = useraccount.email,
                    Role = useraccount.type,
                    Token = token,
                    ExpireIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.Now).TotalSeconds,
                    EmployeeId = profile.EmployeeId,
                    FullName = employee.FullName,
                    CellPhone = profile.Cellphone,
                };

                return userSession;
            }
            else
            {
                return null;
            }

            ///* validating the user Credentials */

            //var useraccount = _dbcontext.users.FirstOrDefault(user => user.email == username);

            //if (useraccount == null)
            //{
            //    useraccount = _dbcontext.users.FirstOrDefault(u => u.phone == phone && u.password == password);
            //}

            //if (useraccount == null || useraccount.password != password)
            //    return null;

            ///* Generating JWT Token */

            //var tokenExpiryTimeStamp = DateTime.Now.AddMinutes(Jwt_TOKEN_VALIDITY_MINS);
            //var tokenkey = Encoding.ASCII.GetBytes(JWT_SECURITY_KEY);
            //var claimIdentity = new ClaimsIdentity(new List<Claim>
            //{
            //    new Claim(ClaimTypes.Name, useraccount.email),
            //    new Claim(ClaimTypes.Role, useraccount.type),

            //}
            //    );
            //var signingCredentials = new SigningCredentials(
            //    new SymmetricSecurityKey(tokenkey),
            //    SecurityAlgorithms.HmacSha256Signature
            //    );

            //var securityTokenDescriptor = new SecurityTokenDescriptor
            //{
            //    Subject = claimIdentity,
            //    Expires = tokenExpiryTimeStamp,
            //    SigningCredentials = signingCredentials,
            //    Issuer = "SupportTech",
            //    Audience = "SupportTechClient"


            //};
            //var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            //var securityToken = jwtSecurityTokenHandler.CreateToken(securityTokenDescriptor);
            //var token = jwtSecurityTokenHandler.WriteToken(securityToken);
            //var profile = _dbcontext.profiles.FirstOrDefault(p => p.Email == useraccount.email);
            //var userSession = new UserSession
            //{
            //    UserName = useraccount.email,
            //    Role = useraccount.type,
            //    Token = token,
            //    ExpireIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.Now).TotalSeconds,
            //    EmployeeId = profile.EmployeeId,
            //};

            //return userSession;

        }

        public static bool IsEmail(string input)
        {
            // Regular expression pattern to validate email addresses
            string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            return Regex.IsMatch(input, emailPattern);
        }

        public static bool IsPhone(string input)
        {
            // Regular expression pattern to validate phone numbers
            string phonePattern = @"^\+?[1-9]\d{1,14}$";

            return Regex.IsMatch(input, phonePattern);
        }
    }
}
