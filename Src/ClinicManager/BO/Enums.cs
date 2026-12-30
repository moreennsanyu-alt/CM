namespace ClinicManager.BO;

public enum Gender { Female, Male, Other }
public enum AppointmentStatus { Scheduled, CheckedIn, InConsultation, Completed, Cancelled, NoShow }
public enum LabStatus { Ordered, SampleCollected, InProgress, Completed }
public enum InvoiceStatus { Draft, Issued, PartlyPaid, Paid, Cancelled }
public enum PaymentMethod { Cash, MobileMoney, CreditCard, PayPal }
public enum Severity { Mild, Moderate, Severe }
public enum VisitReason { Consultation, LabTests, PrescriptionFilling, Treatment, Other }
public enum AccountStatus { Active, Suspended, Closed }
public enum Relationship { Spouse, Child, Parent, Sibling, Employee, Other }
public enum AccountTransactionType { Deposit, Charge, Refund, Adjustment }
public enum StockTransactionType { Received, Dispensed, Returned, Expired, Adjustment }
public enum TreatmentStatus { Planned, Active, Completed, Discontinued }
