# Granite Payroll

Monthly payroll export for Granite Works: reads salaries from SQL Server, writes payslips and the bank file.

**This is a sample legacy application for assessment demos. It is insecure on purpose. Never deploy it.**

## How it runs today

- Windows Server 2012 R2 (`GW-PAY-01`), .NET Framework 4.6.1, started by Task Scheduler.
- SQL Server 2014 on `GW-SQL-01`.
- Payslips and the bank file are written to `C:\Payroll\Exports` and copied to a file share.
- Settings are read from the Windows registry.
