using System.Linq.Expressions;
using System.Reflection;

namespace ClinicManager.Model.Layout;

public static class FluentDetailViewLayout {
    public static DetailViewLayoutBuilder<T> For<T>() => new();
}

public sealed class DetailViewLayoutBuilder<T> {
    private readonly List<HorizontalGroupDefinition> groups = new();
    private readonly HashSet<string> memberNames = new(StringComparer.Ordinal);

    public DetailViewLayoutBuilder<T> HorizontalGroup(
        string id,
        Action<HorizontalGroupBuilder<T>> configure) {
        ValidateName(id, nameof(id));
        if (configure is null) throw new ArgumentNullException(nameof(configure));
        if (groups.Any(group => group.Id == id)) {
            throw new ArgumentException($"A horizontal group named '{id}' is already defined.", nameof(id));
        }

        var group = new HorizontalGroupBuilder<T>(memberNames);
        configure(group);
        if (group.Columns.Count == 0) {
            throw new InvalidOperationException($"Horizontal group '{id}' must contain at least one column.");
        }

        groups.Add(new HorizontalGroupDefinition(id, group.Columns.ToArray()));
        return this;
    }

    public DetailViewLayoutDefinition Build() {
        if (groups.Count == 0) {
            throw new InvalidOperationException("A detail view layout must contain at least one horizontal group.");
        }

        return new DetailViewLayoutDefinition(typeof(T), groups.ToArray(), memberNames.ToArray());
    }

    internal static void ValidateName(string name, string parameterName) {
        if (string.IsNullOrWhiteSpace(name)) {
            throw new ArgumentException("A name is required.", parameterName);
        }
    }
}

public sealed class HorizontalGroupBuilder<T> {
    private readonly HashSet<string> memberNames;
    private readonly HashSet<string> columnIds = new(StringComparer.Ordinal);
    internal List<LayoutColumnDefinition> Columns { get; } = new();

    internal HorizontalGroupBuilder(HashSet<string> memberNames) {
        this.memberNames = memberNames;
    }

    public HorizontalGroupBuilder<T> Column(string id, Action<LayoutColumnBuilder<T>> configure) =>
        Column(id, null, configure);

    public HorizontalGroupBuilder<T> Column(
        string id,
        double relativeSize,
        Action<LayoutColumnBuilder<T>> configure) =>
        Column(id, (double?)relativeSize, configure);

    private HorizontalGroupBuilder<T> Column(
        string id,
        double? relativeSize,
        Action<LayoutColumnBuilder<T>> configure) {
        DetailViewLayoutBuilder<T>.ValidateName(id, nameof(id));
        if (configure is null) throw new ArgumentNullException(nameof(configure));
        if (!columnIds.Add(id)) {
            throw new ArgumentException($"A column named '{id}' is already defined in this group.", nameof(id));
        }
        if (relativeSize is <= 0 || double.IsNaN(relativeSize ?? 0) || double.IsInfinity(relativeSize ?? 0)) {
            throw new ArgumentOutOfRangeException(nameof(relativeSize), "Column size must be a positive finite number.");
        }

        var column = new LayoutColumnBuilder<T>(memberNames);
        configure(column);
        if (column.MemberNames.Count == 0) {
            throw new InvalidOperationException($"Column '{id}' must contain at least one property.");
        }

        Columns.Add(new LayoutColumnDefinition(id, relativeSize, column.MemberNames.ToArray()));
        return this;
    }
}

public sealed class LayoutColumnBuilder<T> {
    private readonly HashSet<string> assignedMemberNames;
    internal List<string> MemberNames { get; } = new();

    internal LayoutColumnBuilder(HashSet<string> assignedMemberNames) {
        this.assignedMemberNames = assignedMemberNames;
    }

    public LayoutColumnBuilder<T> Property<TValue>(Expression<Func<T, TValue>> propertyExpression) {
        if (propertyExpression is null) throw new ArgumentNullException(nameof(propertyExpression));

        Expression body = propertyExpression.Body;
        while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } conversion) {
            body = conversion.Operand;
        }

        if (body is not MemberExpression { Member: PropertyInfo property, Expression: ParameterExpression }) {
            throw new ArgumentException("Select a property directly from the layout's object type.", nameof(propertyExpression));
        }
        if (!assignedMemberNames.Add(property.Name)) {
            throw new ArgumentException($"Property '{property.Name}' is assigned to more than one layout column.", nameof(propertyExpression));
        }

        MemberNames.Add(property.Name);
        return this;
    }
}

public sealed class DetailViewLayoutDefinition {
    public Type ObjectType { get; }
    internal HorizontalGroupDefinition[] Groups { get; }
    internal string[] MemberNames { get; }

    internal DetailViewLayoutDefinition(Type objectType, HorizontalGroupDefinition[] groups, string[] memberNames) {
        ObjectType = objectType;
        Groups = groups;
        MemberNames = memberNames;
    }
}

internal sealed class HorizontalGroupDefinition {
    public string Id { get; }
    public LayoutColumnDefinition[] Columns { get; }

    public HorizontalGroupDefinition(string id, LayoutColumnDefinition[] columns) {
        Id = id;
        Columns = columns;
    }
}

internal sealed class LayoutColumnDefinition {
    public string Id { get; }
    public double? RelativeSize { get; }
    public string[] MemberNames { get; }

    public LayoutColumnDefinition(string id, double? relativeSize, string[] memberNames) {
        Id = id;
        RelativeSize = relativeSize;
        MemberNames = memberNames;
    }
}
