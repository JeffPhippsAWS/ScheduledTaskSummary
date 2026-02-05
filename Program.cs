using AmbitiousEmailerCore;
using AWSLibraryCore;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace AWSScheduledTaskSummary93
{
    internal class AWSScheduledTaskSummary93
    {
        public static string filePath = "D:\\AWS_DO_NOT_DELETE\\misc.txt";
        //private static readonly string filePath = "C:\\jeff\\AWS_DO_NOT_DELETE\\dev.txt";
        private static readonly string env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        private static bool sendEmail = true;

        static void Main(string[] args)
        {
            var generalSettings = Utilities.GetMiscSettings(filePath);
            string cn = generalSettings.Item1;
            string developerEmail = generalSettings.Item2;

            try
            {
                // xxxxxxxxxxxxxxxxxxxxxxxxxx
                //   get settings from file
                // xxxxxxxxxxxxxxxxxxxxxxxxxx
                if (string.IsNullOrEmpty(cn))
                {
                    Utilities.HandleError("Connection String Misc is empty or null", "AWSScheduledTaskSummary93", sendEmail, env, cn, developerEmail);
                    Environment.Exit(-1);
                }
                else
                {
                    List<ScheduledTask> _list = new List<ScheduledTask>();
                    using (SqlConnection conn = new SqlConnection(cn))
                    {
                        using (var cmd = new SqlCommand("GetScheduledTaskList", conn))
                        {
                            conn.Open();
                            cmd.CommandType = CommandType.StoredProcedure;
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    ScheduledTask scheduledTask = new ScheduledTask();
                                    scheduledTask.Name = (string)rdr["Name"];
                                    scheduledTask.LastDateRan = rdr[1] as DateTime?;
                                    scheduledTask.Frequency = (string)rdr["Frequency"];
                                    scheduledTask.RunTime = (string)rdr["RunTime"];
                                    scheduledTask.Platform = (string)rdr["Platform"];
                                    scheduledTask.Manager = (string)rdr["Manager"];
                                    scheduledTask.Site = (string)rdr["Site"];
                                    scheduledTask.Box = (string)rdr["Box"];
                                    _list.Add(scheduledTask);
                                }
                            }
                        }
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.Append("<table cellpadding='2' cellspacing='0' border='1' bordercolor='black' style='border-collapse:collapse'>");
                    sb.Append("<tr>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Box</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Site</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Name</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Last Date Ran</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Frequency</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Run Time</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Platform</font></th>");
                    sb.Append("<th bgcolor='#e3e3e3'><font face='verdana' size='2'>Manager</font></th>");
                    sb.Append("</tr>");

                    foreach (ScheduledTask sc in _list)
                    {
                        string scBox = sc.Box;
                        string scSite = sc.Site;
                        string scName = sc.Name;
                        string scLastDateRan = "";
                        DateTime? lastDateRan = sc.LastDateRan;
                        if (lastDateRan != null)
                        {
                            scLastDateRan = Convert.ToDateTime(lastDateRan).ToString("MM/dd/yyyy h:mm tt");
                        }
                        string scFrequency = sc.Frequency;
                        string scRunTime = sc.RunTime;
                        string scPlatform = sc.Platform;
                        string scManager = sc.Manager;
                        string displayLastDateRan = "";
                        DateTime curDate = System.DateTime.Now.Date;
                        displayLastDateRan = scLastDateRan;

                        if (!string.IsNullOrEmpty(scLastDateRan))
                        {
                            if (scFrequency.ToLower() == "daily")
                            {
                                int lastrunDay = Convert.ToDateTime(lastDateRan).Day;
                                int lastrunMonth = Convert.ToDateTime(lastDateRan).Month;
                                int curDay = curDate.Day;
                                int curMonth = curDate.Month;

                                if (lastrunDay != curDay || ((lastrunDay == curDay) && (lastrunMonth != curMonth)))
                                {
                                    displayLastDateRan = "<font color='red'><strong>" + scLastDateRan + "</strong></font>";
                                }
                            }
                            if (scFrequency == "Monthly (15th day of month)" && Convert.ToDateTime(scLastDateRan).Month != curDate.Month && Convert.ToDateTime(scLastDateRan).Day > 16)
                            {
                                displayLastDateRan = "<font color='red'><strong>" + scLastDateRan + "</strong></font>";
                            }
                            else if (scFrequency.ToLower().Contains("monthly") && Convert.ToDateTime(scLastDateRan).Month != curDate.Month)
                            {
                                displayLastDateRan = "<font color='red'><strong>" + scLastDateRan + "</strong></font>";
                            }

                            var dayLastRan = (int)CultureInfo.CurrentCulture.Calendar.GetDayOfWeek(Convert.ToDateTime(scLastDateRan));
                            int week1 = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(curDate.AddDays(4 - (dayLastRan == 0 ? 7 : dayLastRan)), CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            var dayNow = (int)CultureInfo.CurrentCulture.Calendar.GetDayOfWeek(curDate);
                            int week2 = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(curDate.AddDays(4 - (dayNow == 0 ? 7 : dayNow)), CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

                            if (scFrequency.ToLower().Contains("weekly") && week1 != week2)
                            {
                                displayLastDateRan = "<font color='red'><strong>" + scLastDateRan + "</strong></font>";
                            }
                        }

                        sb.Append("<tr>");
                        sb.Append("<td><font face='verdana' size='2'>" + scBox + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + scSite + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + scName + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + displayLastDateRan + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + scFrequency + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + scRunTime + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + scPlatform + "</font></td>");
                        sb.Append("<td><font face='verdana' size='2'>" + scManager + "</font></td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>");
                    string emailBody = sb.ToString();

                    Emailer.SendEmail("AWS Scheduled Task Summary - 93", "donotreply@ambitiousweb.com", "pro@ambitiousweb.com", "jeff@ambitiousweb.com", "", "", emailBody, "", "", "", env, filePath);
                    Environment.Exit(0);
                }
            }
            catch (Exception exception)
            {
                Utilities.HandleError(exception.Message, "AWSScheduledTaskSummary93", sendEmail, env, cn, developerEmail);
                Environment.Exit(-1);
            }
        }
    }

    public class ScheduledTask
    {
        public string Name { get; set; } = string.Empty;
        public DateTime? LastDateRan { get; set; }
        public string strLastDateRan { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string RunTime { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Manager { get; set; } = string.Empty;
        public string Site { get; set; } = string.Empty;
        public string Box { get; set; } = string.Empty;
        public List<ScheduledTask> ScheduledTaskList { get; set; }
    }
}
