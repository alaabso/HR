using Microsoft.Data.SqlClient;
using System.Net;
using System.Text;

namespace EmployeeManagement.Helpers
{
    public class SoapSMSSender
    {
        private string soapEndpoint = "https://www.dahabonline.co.uk/dahabapi/dahabwebservice.asmx?wsdl";
        private string soapAction = "http://tempuri.org/SendNotification";
        private string soapUsername = "Leaves";
        private string soapPassword = "Leaves2022##";
        private string connectionString = "";

        public void SendSoapSMS(string tophone, string message)
        {
            // During Testing stage of the application
            message = "Leaves App: " + message;
            string tophoneLong = "";

            if (tophone.Length == 7)
            {
                tophoneLong = "25265" + tophone;
            }
            else if (tophone.Length == 9)
            {
                tophoneLong = "252" + tophone;
            }
            else
            {
                tophoneLong = tophone;
            }

            try
            {
                string soapXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                    xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                    xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                    <soap:Header>
                                        <AuthHeader xmlns=""http://tempuri.org/"">
                                            <Username>{soapUsername}</Username>
                                            <Password>{soapPassword}</Password>
                                        </AuthHeader>
                                    </soap:Header>
                                    <soap:Body>
                                        <SendNotification xmlns=""http://tempuri.org/"">
                                            <phone>{tophoneLong}</phone>
                                            <message>{message}</message>
                                        </SendNotification>
                                    </soap:Body>
                                </soap:Envelope>";

                // Create the web request
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(soapEndpoint);
                request.Headers.Add("SOAPAction", soapAction);
                request.ContentType = "text/xml;charset=\"utf-8\"";
                request.Accept = "text/xml";
                request.Method = "POST";

                // Add authentication credentials
                request.Credentials = new NetworkCredential(soapUsername, soapPassword);

                // Prepare the SOAP request payload
                byte[] requestData = Encoding.UTF8.GetBytes(soapXml);
                request.ContentLength = requestData.Length;

                // Send the SOAP request
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(requestData, 0, requestData.Length);
                }

                // Get the SOAP response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            string responseContent = reader.ReadToEnd();
                            File.WriteAllText("response.html", responseContent);
                        }
                    }
                }

                // Save the sent message to the database SMS table
                //string sid = Guid.NewGuid().ToString();
                //DateTime dt = DateTime.Now;

                //using (var connection = new SqlConnection(connectionString))
                //{
                //    connection.Open();

                //    using (var command = new SqlCommand("INSERT INTO sms ([to], [message], [dt], [sid]) VALUES (@to, @message, @dt, @sid)", connection))
                //    {
                //        command.Parameters.AddWithValue("@to", tophone);
                //        command.Parameters.AddWithValue("@message", message);
                //        command.Parameters.AddWithValue("@dt", dt);
                //        command.Parameters.AddWithValue("@sid", sid);

                //        command.ExecuteNonQuery();
                //    }
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}