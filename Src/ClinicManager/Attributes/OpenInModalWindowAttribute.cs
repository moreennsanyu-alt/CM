using System;

namespace ClinicManager.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class OpenInModalWindowAttribute : Attribute {
    public int WidthPercent { get; }
    public int HeightPercent { get; }

    public OpenInModalWindowAttribute(int widthPercent = 70, int heightPercent = 75) {
        WidthPercent = Clamp(widthPercent, 10, 100);
        HeightPercent = Clamp(heightPercent, 10, 100);
    }

    private static int Clamp(int value, int min, int max) =>
        value < min ? min : (value > max ? max : value);
}
