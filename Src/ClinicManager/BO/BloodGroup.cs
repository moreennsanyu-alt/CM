using System;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using L = DevExpress.Persistent.Base.LayoutColumnPosition;
using G = DevExpress.Persistent.Base.LayoutGroupType;

namespace ClinicManager.BO
{
    public enum BloodGroup { Unknown, APos, ANeg, BPos, BNeg, ABPos, ABNeg, OPos, ONeg }
}
