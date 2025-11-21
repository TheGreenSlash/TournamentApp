using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using FluentEmail.Core;
using FluentEmail.Smtp;

namespace TrackerLibrary
{
    public static class EmailLogic
    {

        public static void SendEmail(string to, string subject, string body)
        {

            SendEmail(new List<string> { to }, new List<string>(), subject ,body);



        }


            public static void SendEmail(List<string> to, List<string>bcc, string subject, string body)
        {
            MailAddress fromMailAddress = new MailAddress(GlobalConfig.AppKeyLookup("senderEmail"), GlobalConfig.AppKeyLookup("senderDisplayName"));
            string smtpHost = GlobalConfig.AppKeyLookup("smtpHost");
            MailMessage mail = new MailMessage();
            foreach (string eAddress in to)
            {
                mail.To.Add(eAddress); 
            }
            foreach (string bccAddress in bcc)
            {
                mail.Bcc.Add(bccAddress);
            }
            mail.From = fromMailAddress;
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient client = new SmtpClient(smtpHost);


            client.Send(mail);


        }
        
    }


}

