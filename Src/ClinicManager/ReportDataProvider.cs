using System;
using System.ComponentModel;
using System.Linq;
using DevExpress.ExpressApp;
using ClinicManager.BO;

namespace ClinicManager;

public static class ReportDataProvider
{
    public static void Attach(XafApplication app)
    {
        app.ObjectSpaceCreated += (_, e) =>
        {
            if (e.ObjectSpace is NonPersistentObjectSpace space)
                space.ObjectsGetting += (s, args) => Load(app, args);
        };
    }

    static void Load(XafApplication app, ObjectsGettingEventArgs e)
    {
        if (e.ObjectType != typeof(ClinicKpiNPO) && e.ObjectType != typeof(DoctorWorkloadNPO) && e.ObjectType != typeof(PatientVisitSummaryNPO) && e.ObjectType != typeof(AccountStatementNPO) && e.ObjectType != typeof(DailyRevenueNPO) && e.ObjectType != typeof(OutstandingBalanceNPO) && e.ObjectType != typeof(StockAlertNPO) && e.ObjectType != typeof(ExpiringDrugNPO)) return;
        using var os = app.CreateObjectSpace(typeof(Patient));
        IQueryable<T> Q<T>() => os.GetObjectsQuery<T>();
        var today = DateTime.Today;
        if (e.ObjectType == typeof(ClinicKpiNPO))
            e.Objects = new BindingList<ClinicKpiNPO>(new[] { ("Visits", (decimal)Q<Visit>().Count(v => v.VisitDate >= today)), ("Revenue", Q<Payment>().ToList().Where(p => p.PaidOn >= today).Sum(p => p.Amount)) }
            .Select(k => new ClinicKpiNPO { Indicator = k.Item1, Value = k.Item2, Period = "Today" }).ToList());
        if (e.ObjectType == typeof(DoctorWorkloadNPO))
            e.Objects = new BindingList<DoctorWorkloadNPO>(Q<Doctor>().ToList().Select(d => new DoctorWorkloadNPO { Doctor = d.FullName, Specialty = d.Specialty,
            Today = d.Appointments.Count(a => a.StartsOn.Date == today),
            Completed = d.Appointments.Count(a => a.StartsOn.Date == today && a.Status == AppointmentStatus.Completed) }).ToList());
        if (e.ObjectType == typeof(PatientVisitSummaryNPO))
            e.Objects = new BindingList<PatientVisitSummaryNPO>(Q<Patient>().ToList().Where(p => p.Visits.Count > 0).Select(p => {
            var last = p.Visits.OrderByDescending(v => v.VisitDate).First();
            return new PatientVisitSummaryNPO { Patient = p.FullName, Visits = p.Visits.Count, LastVisit = last.VisitDate,
                LastReason = last.Reason.ToString() }; }).ToList());
        if (e.ObjectType == typeof(AccountStatementNPO))
            e.Objects = new BindingList<AccountStatementNPO>(Q<PatientAccount>().ToList().Select(a => new AccountStatementNPO { AccountNumber = a.AccountNumber, Owner = a.Owner?.FullName,
            Beneficiaries = a.Beneficiaries.Count(b => b.IsActive),
            Deposits = a.Transactions.Where(t => t.TransactionType == AccountTransactionType.Deposit).Sum(t => t.Amount),
            Charges = a.Transactions.Where(t => t.TransactionType == AccountTransactionType.Charge).Sum(t => -t.Amount), Balance = a.Balance }).ToList());
        if (e.ObjectType == typeof(DailyRevenueNPO))
            e.Objects = new BindingList<DailyRevenueNPO>(Q<Payment>().ToList().GroupBy(p => p.PaidOn.Date).Select(g => {
            decimal Sum(PaymentMethod m) => g.Where(p => p.Method == m).Sum(p => p.Amount);
            return new DailyRevenueNPO { Date = g.Key, Cash = Sum(PaymentMethod.Cash), MobileMoney = Sum(PaymentMethod.MobileMoney),
                CreditCard = Sum(PaymentMethod.CreditCard), PayPal = Sum(PaymentMethod.PayPal), Total = g.Sum(p => p.Amount) }; }).ToList());
        if (e.ObjectType == typeof(OutstandingBalanceNPO))
            e.Objects = new BindingList<OutstandingBalanceNPO>(Q<Invoice>().ToList().Where(i => i.Status != InvoiceStatus.Draft && i.Status != InvoiceStatus.Cancelled && i.Balance > 0)
            .GroupBy(i => i.Patient).Select(g => new OutstandingBalanceNPO { Patient = g.Key.FullName, Phone = g.Key.Phone, OpenInvoices = g.Count(), Balance = g.Sum(i => i.Balance) }).ToList());
        if (e.ObjectType == typeof(StockAlertNPO))
            e.Objects = new BindingList<StockAlertNPO>(Q<Drug>().ToList().Select(d => {
            var n = d.Batches.Where(b => b.ExpiryDate >= today).Sum(b => b.QuantityOnHand);
            return new StockAlertNPO { Drug = d.Name, OnHand = n, ReorderLevel = d.ReorderLevel, Shortfall = d.ReorderLevel - n }; })
            .Where(a => a.Shortfall >= 0).ToList());
        if (e.ObjectType == typeof(ExpiringDrugNPO))
            e.Objects = new BindingList<ExpiringDrugNPO>(Q<StockBatch>().ToList().Where(b => b.QuantityOnHand > 0 && b.ExpiryDate <= today.AddDays(90))
            .Select(b => new ExpiringDrugNPO { Drug = b.Drug?.Name, BatchNumber = b.BatchNumber, ExpiryDate = b.ExpiryDate,
                DaysLeft = (b.ExpiryDate.Date - today).Days, Quantity = b.QuantityOnHand, ValueAtRisk = b.QuantityOnHand * b.CostPrice }).ToList());
    }
}
