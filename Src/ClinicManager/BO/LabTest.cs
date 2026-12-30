using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class LabTest : EntityBase
{
    public LabTest(Session session) : base(session) { }

    string codeValue;
    [RuleRequiredField]
    public string Code
    {
        get => codeValue;
        set => SetPropertyValue(nameof(Code), ref codeValue, value);
    }
    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    string sampleTypeValue;
    public string SampleType
    {
        get => sampleTypeValue;
        set => SetPropertyValue(nameof(SampleType), ref sampleTypeValue, value);
    }
    string referenceRangeValue;
    public string ReferenceRange
    {
        get => referenceRangeValue;
        set => SetPropertyValue(nameof(ReferenceRange), ref referenceRangeValue, value);
    }
    decimal priceValue;
    public decimal Price
    {
        get => priceValue;
        set => SetPropertyValue(nameof(Price), ref priceValue, value);
    }
    [Association("LabTest-Orders")]
    public XPCollection<LabOrder> Orders => GetCollection<LabOrder>(nameof(Orders));
}
