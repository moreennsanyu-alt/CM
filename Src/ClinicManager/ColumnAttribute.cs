
namespace ClinicManager.Attributes; 

[AttributeUsage(AttributeTargets.Property)]
public class ColumnAttribute : Attribute {
    public int Column { get; }
    public double Size { get; set; }
    public ColumnAttribute(int column) => Column = column;
}
