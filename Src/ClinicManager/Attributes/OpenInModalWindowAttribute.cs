using System;

namespace ClinicManager.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class OpenInModalWindowAttribute : Attribute {
    /// <summary>Width as a percentage of the primary screen working area (10–100).</summary>
    public int WidthPercent { get; }

    /// <summary>Height as a percentage of the primary screen working area (10–100).</summary>
    public int HeightPercent { get; }

    public OpenInModalWindowAttribute(int widthPercent = 70, int heightPercent = 75) {
        WidthPercent = Math.Clamp(widthPercent, 10, 100);
        HeightPercent = Math.Clamp(heightPercent, 10, 100);
    }
}
