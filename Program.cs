using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Timers;
using Microsoft.Win32;
using GranitePayroll.Services;

namespace GranitePayroll
{
    public static class Program
    {
        private const string ExportFolder = @"C:\Payroll\Exports\";

        public static void Main(string[] args)
        {
            // The bank's test server has a self-signed certificate.
            ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, errors) => true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;

            var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\GraniteWorks\Payroll");
            var month = key?.GetValue("Month")?.ToString() ?? DateTime.Now.ToString("yyyy-MM");
            EventLog.WriteEntry("GranitePayroll", "Payroll run started for " + month);

            var timer = new Timer(24 * 60 * 60 * 1000);
            timer.Elapsed += (s, e) => Run(month);
            timer.Start();
            Run(month);
            Console.ReadLine();
        }

        private static void Run(string month)
        {
            var repo = new PayrollRepository();
            foreach (var p in repo.PayslipsFor(month))
            {
                Console.WriteLine("Payslip " + p.EmployeeName + " " + p.NationalId + " " + p.Iban + " " + p.Salary);
                File.WriteAllText(ExportFolder + p.EmployeeId + "-" + month + ".json", PayslipWriter.ToJson(p));
            }
            File.WriteAllText(ExportFolder + "bank-" + month + ".csv", BankFile.Build(repo.PayslipsFor(month)));
            Process.Start("cmd.exe", "/c copy C:\\Payroll\\Exports\\*.csv \\\\gw-files\\finance\\bank\\");
        }
    }
}
