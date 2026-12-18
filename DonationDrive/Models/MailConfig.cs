using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using DonationDrive.DAL;

namespace DonationDrive.Models
{
    public class MailConfig
    {
        TenBEDal tenBEDal = new TenBEDal();

        public void SendMailsForEmployee(DonateModel _Donate)
        {
            string mailto = string.Empty;
            string mailCC = string.Empty;
			string  mailBCC= string.Empty;
		    string EmployeeDetails = string.Empty;
            string Status = string.Empty;


            EmployeeDetails += "<table width='85%' border='1' cellspacing='0' cellpadding='0' style='font-size: 15px'>";
            EmployeeDetails += "<tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Employee Name</b></td><td><b>Employee Email</b></td><td><b>Survey Name</b></td><td><b>Donate Amount</b></td></tr>";

            for (int i = 1; i <= 1; i++)
            {
                EmployeeDetails += "<tr><td style='text-align: center'>" + _Donate.EmpName + "</td>";
                EmployeeDetails += "<td style='text-align: center'>  " + _Donate.EmpEmail + "</td>";
                EmployeeDetails += "<td style='text-align: center'> " + _Donate.SurveyName + "</td>";
                EmployeeDetails += "<td style='text-align: center'> " + _Donate.DonateAmount + "</td></tr>";
            }

            EmployeeDetails += "</tbody></table>";

            DonateDAL objDal = new DonateDAL();
            DataTable dt = objDal.GetMailTemplates(Status ="2");
            //Get Assignee Name
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    double CollectedAmt =Convert.ToDouble( _Donate.CollectedAmount) + Convert.ToDouble(_Donate.DonateAmount);
                    string Subject = dr["Subject"].ToString();
                    string mailBody = dr["MBody"].ToString();
                    mailBody = mailBody.Replace("#EmpName#", _Donate.EmpName);
                    mailBody = mailBody.Replace("#EmpDetails#", EmployeeDetails);

                    //mailto = _Donate.EmpEmail;
                    mailto = "nanasaheb.mindnerves@suzlon.com";
                    this.SendMail(dr["Subject"].ToString(), mailBody, mailto, mailCC, mailBCC);
                }
            }

        }

        public void EightyGCertificateAlertSend(string CertificateGenEmpEmail)
        {
            string mailto = string.Empty;
            string mailCC = string.Empty;
            string mailBCC = string.Empty;
            string Status = string.Empty;

            DonateDAL objDal = new DonateDAL();
            DataTable dt = objDal.GetMailTemplates(Status = "3");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string Subject = dr["Subject"].ToString();
                    string mailBody = dr["MBody"].ToString();

                    //mailBCC = CertificateGenEmpEmail;
                    mailBCC = "nanasaheb.mindnerves@suzlon.com";
                    this.SendMail(dr["Subject"].ToString(), mailBody, mailto, mailCC, mailBCC);
                }
            }

        }

            public bool SendMail(string subject, string body, string mailTO, string mailCC,string mailBCC, string AttachmentFileName = null, byte[] attachmentStream = null)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertName"].ToString());
                // TO
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                // CC
                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }

                // BCC
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailbcc = mailBCC.Split(',');
                    for (int i = 0; i < mailbcc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailbcc[i]))
                            msg.Bcc.Add(Convert.ToString(mailbcc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }


                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(AttachmentFileName))
                {
                    msg.Attachments.Add(new System.Net.Mail.Attachment(new MemoryStream(attachmentStream), AttachmentFileName));
                }
                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //10 BE
        public bool SendEmailWithAttachment10BEUpload(string EmpName, string mailTO, string mailCC, string mailBCC, string filePath, string fileName, string panNumber, string FinancialYear, string StatusID)
        {
            try
            {
                string Status = string.Empty;
                string subject = string.Empty;
                string body = string.Empty;

                DonateDAL objDal = new DonateDAL();
                DataTable dt = objDal.GetMailTemplates(Status = StatusID);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        subject = dr["Subject"].ToString();
                        body = dr["MBody"].ToString();
                        body = body.Replace("#User#", EmpName);
                    }
                }
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(ConfigurationManager.AppSettings["AppAlertMailID"], ConfigurationManager.AppSettings["AppAlertName"]);

                // TO
                AddEmailAddresses(msg.To, mailTO);

                // CC
                AddEmailAddresses(msg.CC, mailCC);

                // BCC
                AddEmailAddresses(msg.Bcc, mailBCC);

                if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                {
                    msg.To.Clear();
                    msg.CC.Clear();
                    msg.Bcc.Clear();
                    msg.To.Add(Convert.ToString(ConfigurationManager.AppSettings["UATTestMailTo"].ToString()));
                    msg.CC.Add(Convert.ToString(ConfigurationManager.AppSettings["UATTestMailCC"].ToString()));
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(filePath);
                    msg.Attachments.Add(attachment);
                }

                SmtpClient client = new SmtpClient(ConfigurationManager.AppSettings["SMTPClient"])
                {
                    Port = 25,
                    Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SMTPUsername"], ConfigurationManager.AppSettings["SMTPPassword"]),
                    EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["SMTPEnableSSL"])
                };

                client.Send(msg);

                tenBEDal.UpdateMailStatus_10BE_Documents(fileName, panNumber, FinancialYear);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLog10BE errorLog10BE = new ErrorLog10BE();
                errorLog10BE.FileName = fileName;
                errorLog10BE.Pan_Number = panNumber;
                errorLog10BE.FinancialYear = FinancialYear;
                errorLog10BE.ErrorMessage = "Mail Not sent";
                errorLog10BE.StackTrace = ex.Message;
                tenBEDal.AddErrorLog(errorLog10BE);
                return false;
            }
        }


        private void AddEmailAddresses(MailAddressCollection collection, string emailAddresses)
        {
            if (!string.IsNullOrEmpty(emailAddresses))
            {
                string[] addresses = emailAddresses.Split(',');
                foreach (var address in addresses)
                {
                    if (!string.IsNullOrEmpty(address.Trim()))
                        collection.Add(address.Trim());
                }
            }
        }
    }
}