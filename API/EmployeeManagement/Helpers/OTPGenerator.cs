using System.Text;

namespace EmployeeManagement.Helpers
{
    public class OTPGenerator
    {
        public string GenerateOTP(int length)
        {
            const string validChars = "1234567890";
            StringBuilder otp = new StringBuilder();

            Random random = new Random();
            for (int i = 0; i < length; i++)
            {
                int index = random.Next(validChars.Length);
                otp.Append(validChars[index]);
            }

            return otp.ToString();
        }
    }
}
