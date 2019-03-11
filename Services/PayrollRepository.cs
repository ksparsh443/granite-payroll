using System.Collections.Generic;
using System.Data.SqlClient;

namespace GranitePayroll.Services
{
    public class Payslip
    {
        public int EmployeeId;
        public string EmployeeName;
        public string NationalId;
        public string Iban;
        public string DateOfBirth;
        public decimal Salary;
    }

    public class PayrollRepository
    {
        private const string ConnectionString =
            "Server=GW-SQL-01;Database=Payroll;User Id=payroll_svc;Password=Gr4nite-Pay-2016!;Encrypt=False";

        public List<Payslip> PayslipsFor(string month)
        {
            var list = new List<Payslip>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT employee_id, employee_name, national_id, iban, date_of_birth, salary FROM payslips WHERE pay_month = '" + month + "'", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Payslip
                        {
                            EmployeeId = r.GetInt32(0), EmployeeName = r.GetString(1), NationalId = r.GetString(2),
                            Iban = r.GetString(3), DateOfBirth = r.GetString(4), Salary = r.GetDecimal(5),
                        });
                    }
                }
            }
            return list;
        }

        public void MarkPaid(string employeeId, string month)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                new SqlCommand("UPDATE payslips SET paid = 1 WHERE employee_id = " + employeeId + " AND pay_month = '" + month + "'", conn)
                    .ExecuteNonQuery();
            }
        }
    }
}
