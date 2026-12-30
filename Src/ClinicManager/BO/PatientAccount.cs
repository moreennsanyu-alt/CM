using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("AccountNumber")]
public class PatientAccount : EntityBase
{
    public PatientAccount(Session session) : base(session) { }

    string accountNumberValue;
    [RuleRequiredField]
    public string AccountNumber
    {
        get => accountNumberValue;
        set => SetPropertyValue(nameof(AccountNumber), ref accountNumberValue, value);
    }
    Patient ownerValue;
    [RuleRequiredField]
    [Association("Patient-OwnedAccounts")]
    public Patient Owner
    {
        get => ownerValue;
        set => SetPropertyValue(nameof(Owner), ref ownerValue, value);
    }
    AccountStatus statusValue;
    public AccountStatus Status
    {
        get => statusValue;
        set => SetPropertyValue(nameof(Status), ref statusValue, value);
    }
    DateTime openedOnValue;
    public DateTime OpenedOn
    {
        get => openedOnValue;
        set => SetPropertyValue(nameof(OpenedOn), ref openedOnValue, value);
    }
    decimal creditLimitValue;
    public decimal CreditLimit
    {
        get => creditLimitValue;
        set => SetPropertyValue(nameof(CreditLimit), ref creditLimitValue, value);
    }
    [Association("PatientAccount-Invoices")]
    public XPCollection<Invoice> Invoices => GetCollection<Invoice>(nameof(Invoices));
    [Association("PatientAccount-Beneficiaries"), Aggregated]
    public XPCollection<AccountBeneficiary> Beneficiaries => GetCollection<AccountBeneficiary>(nameof(Beneficiaries));
    [Association("PatientAccount-Transactions"), Aggregated]
    public XPCollection<AccountTransaction> Transactions => GetCollection<AccountTransaction>(nameof(Transactions));
    [PersistentAlias("Iif(Transactions.Count = 0, 0, Transactions.Sum(Amount))")]
    public decimal Balance => Convert.ToDecimal(EvaluateAlias(nameof(Balance)) ?? 0m);
}
