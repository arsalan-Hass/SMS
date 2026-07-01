using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Net.Mail;
using System.Net;
using Microsoft.CSharp;
using System.CodeDom.Compiler;

namespace BusinessLogic
{
    public static class Utility
    {
        static string SecurityKey = "IT Concepts Security Key";
        public static Entity.User IsValidUser(string email, string password)
        {
            using (var db = new Entity.InventoryManagementEntities())
            {
                var user = db.Users.Where(u => (u.Email == email && u.Password == password && u.isDeleted == false && u.Status == "Active") || (u.UserLoginID == email && u.Password == password && u.isDeleted == false && u.Status == "Active")).FirstOrDefault();
                if (user != null)
                {
                    user.Password = Decrypt(user.Password, true);
                    user.Role = db.Roles.Where(o => o.RoleID == user.RoleID).SingleOrDefault();
                    return user;
                }
                else
                    return null;
            }
        }

        public static bool SendMail(string from, string to, string tocc, string tobcc, string subject, string body)
        {



            bool IsEmailSent = false;

            MailMessage msg = new MailMessage();
            string[] ToEmailList = to.Split(';');

            subject = subject.Replace('\r', ' ').Replace('\n', ' ');
            msg.From = new MailAddress(from);

            foreach (string toAddress in ToEmailList)
            {
                msg.To.Add(toAddress);
            }
            if (tocc != string.Empty || tocc != "")
                msg.CC.Add(tocc);
            if (tobcc != string.Empty)
                msg.Bcc.Add(tobcc);
            msg.Bcc.Add(ConfigurationManager.AppSettings["FromBCC"].ToString());
            msg.Subject = subject;
            msg.IsBodyHtml = true;
            msg.Body = body;

            using (SmtpClient client = new SmtpClient())
            {
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserName"].ToString(), ConfigurationManager.AppSettings["Password"].ToString());
                client.Host = ConfigurationManager.AppSettings["Host"].ToString();
                client.Port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"].ToString());
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                try
                {
                    client.Send(msg);
                    //client.SendMailAsync(msg);
                    IsEmailSent = true;
                }
                catch (Exception ex)
                {
                    IsEmailSent = false;
                }
            }

            return IsEmailSent;
        }

        public static bool SendMailWithAttachment(string from, string to, string tocc, string tobcc, string subject, string body, List<MailAttachment> docs)
        {

            bool IsEmailSent = false;
            MailMessage msg = new MailMessage();
            string[] ToEmailList = to.Split(';');

            subject = subject.Replace('\r', ' ').Replace('\n', ' ');
            msg.From = new MailAddress(from);

            foreach (string toAddress in ToEmailList)
            {
                msg.To.Add(toAddress);
            }
            if (tocc != string.Empty || tocc != "")
                msg.CC.Add(tocc);
            if (tobcc != string.Empty)
                msg.Bcc.Add(tobcc);



            msg.Subject = subject;
            msg.IsBodyHtml = true;
            msg.Body = body;
            foreach (MailAttachment ma in docs)
            {
                msg.Attachments.Add(ma.File);
            }
            using (SmtpClient client = new SmtpClient())
            {
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["UserName"].ToString(), ConfigurationManager.AppSettings["Password"].ToString());
                client.Host = ConfigurationManager.AppSettings["Host"].ToString();
                client.Port = 587;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                try
                {
                    client.Send(msg);
                    //client.SendMailAsync(msg);
                    IsEmailSent = true;
                }
                catch (Exception ex)
                {
                    IsEmailSent = false;
                }
            }

            return IsEmailSent;
        }


        public static string Encrypt(string toEncrypt, bool useHashing)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
                hashmd5.Clear();
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(SecurityKey);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        public static string Decrypt(string cipherString, bool useHashing)
        {
            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
                hashmd5.Clear();
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(SecurityKey);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            tdes.Clear();
            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        public static string GeneratePassword(int length)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@#$^%*!";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < length--)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }
            return res.ToString();
        }

        



    }
}
