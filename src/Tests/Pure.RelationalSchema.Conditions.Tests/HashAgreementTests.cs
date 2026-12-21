using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.HashCodes;
using ColumnRecord = Pure.RelationalSchema.Column.Column;
using ForeignKeyRecord = Pure.RelationalSchema.ForeignKey.ForeignKey;
using IndexRecord = Pure.RelationalSchema.Index.Index;
using SchemaRecord = Pure.RelationalSchema.Schema.Schema;
using String = Pure.Primitives.String.String;
using TableRecord = Pure.RelationalSchema.Table.Table;

namespace Pure.RelationalSchema.Conditions.Tests;

public sealed record HashAgreementTests
{
    private static readonly IColumn A = Column("A");

    private static readonly IColumn B = Column("B");

    private static readonly IColumn C = Column("C");

    private static readonly IColumn X = Column("X");

    private static readonly IColumn Y = Column("Y");

    private static readonly IColumn TextA = new ColumnRecord(
        new String("A"),
        new StringColumnType()
    );

    private static readonly ITable Referencing = new TableRecord(
        new String("Orders"),
        [A, B, C],
        []
    );

    private static readonly ITable Referenced = new TableRecord(
        new String("Users"),
        [X, Y],
        []
    );

    private static readonly IReadOnlyList<IIndex> Indexes =
    [
        new IndexRecord(new False(), [A]),
        new IndexRecord(new False(), [TextA]),
        new IndexRecord(new True(), [A]),
        new IndexRecord(new False(), [A, B]),
        new IndexRecord(new False(), [B, A]),
        new IndexRecord(new True(), [A, B]),
        new IndexRecord(new False(), [A, A]),
        new IndexRecord(new False(), [A, A, B]),
        new IndexRecord(new False(), [A, B, A]),
        new IndexRecord(new False(), [A, B, C]),
        new IndexRecord(new False(), [A, C, B]),
        new IndexRecord(new False(), [B, A, C]),
        new IndexRecord(new False(), [B, C, A]),
        new IndexRecord(new False(), [C, A, B]),
        new IndexRecord(new False(), [C, B, A]),
    ];

    private static readonly IReadOnlyList<IForeignKey> ForeignKeys =
    [
        new ForeignKeyRecord(Referencing, [A], Referenced, [X]),
        new ForeignKeyRecord(Referencing, [A], Referenced, [Y]),
        new ForeignKeyRecord(Referencing, [B], Referenced, [X]),
        new ForeignKeyRecord(Referencing, [A, B], Referenced, [X, Y]),
        new ForeignKeyRecord(Referencing, [B, A], Referenced, [X, Y]),
        new ForeignKeyRecord(Referencing, [A, B], Referenced, [Y, X]),
        new ForeignKeyRecord(Referencing, [B, A], Referenced, [Y, X]),
        new ForeignKeyRecord(Referenced, [X, Y], Referencing, [A, B]),
        new ForeignKeyRecord(Referencing, [A, B, C], Referenced, [X, Y, X]),
        new ForeignKeyRecord(Referencing, [C, A, B], Referenced, [X, X, Y]),
    ];

    private static readonly IReadOnlyList<ITable> Tables =
    [
        new TableRecord(new String("T"), [A, B], []),
        new TableRecord(new String("T"), [B, A], []),
        new TableRecord(new String("T"), [A, B], [Indexes[3], Indexes[0]]),
        new TableRecord(new String("T"), [B, A], [Indexes[0], Indexes[3]]),
        new TableRecord(new String("T"), [A, B], [Indexes[4], Indexes[0]]),
        new TableRecord(new String("T"), [A, B], [Indexes[5]]),
        new TableRecord(new String("U"), [A, B], []),
    ];

    private static readonly IReadOnlyList<ISchema> Schemas =
    [
        new SchemaRecord(new String("S"), [Referencing, Referenced], []),
        new SchemaRecord(new String("S"), [Referenced, Referencing], []),
        new SchemaRecord(
            new String("S"),
            [Referencing, Referenced],
            [ForeignKeys[3], ForeignKeys[0]]
        ),
        new SchemaRecord(
            new String("S"),
            [Referenced, Referencing],
            [ForeignKeys[0], ForeignKeys[3]]
        ),
        new SchemaRecord(
            new String("S"),
            [Referencing, Referenced],
            [ForeignKeys[6], ForeignKeys[0]]
        ),
        new SchemaRecord(
            new String("S"),
            [Referencing, Referenced],
            [ForeignKeys[5], ForeignKeys[0]]
        ),
        new SchemaRecord(new String("R"), [Referencing, Referenced], []),
    ];

    [Fact]
    public void IndexConditionAgreesWithIndexHash()
    {
        IEnumerable<string> mismatches = Mismatches(
            Indexes,
            (left, right) => new IndexEqualCondition(left, right).BoolValue,
            (left, right) => new IndexHash(left).SequenceEqual(new IndexHash(right))
        );

        Assert.Empty(mismatches);
    }

    [Fact]
    public void ForeignKeyConditionAgreesWithForeignKeyHash()
    {
        IEnumerable<string> mismatches = Mismatches(
            ForeignKeys,
            (left, right) => new ForeignKeyEqualCondition(left, right).BoolValue,
            (left, right) =>
                new ForeignKeyHash(left).SequenceEqual(new ForeignKeyHash(right))
        );

        Assert.Empty(mismatches);
    }

    [Fact]
    public void TableConditionAgreesWithTableHash()
    {
        IEnumerable<string> mismatches = Mismatches(
            Tables,
            (left, right) => new TableEqualCondition(left, right).BoolValue,
            (left, right) => new TableHash(left).SequenceEqual(new TableHash(right))
        );

        Assert.Empty(mismatches);
    }

    [Fact]
    public void SchemaConditionAgreesWithSchemaHash()
    {
        IEnumerable<string> mismatches = Mismatches(
            Schemas,
            (left, right) => new SchemaEqualCondition(left, right).BoolValue,
            (left, right) => new SchemaHash(left).SequenceEqual(new SchemaHash(right))
        );

        Assert.Empty(mismatches);
    }

    private static IEnumerable<string> Mismatches<T>(
        IReadOnlyList<T> cases,
        Func<T, T, bool> condition,
        Func<T, T, bool> hashesEqual
    )
    {
        return
        [
            .. Enumerable
                .Range(0, cases.Count)
                .SelectMany(left =>
                    Enumerable.Range(0, cases.Count).Select(right => (left, right))
                )
                .Where(pair =>
                    condition(cases[pair.left], cases[pair.right])
                    != hashesEqual(cases[pair.left], cases[pair.right])
                )
                .Select(pair => $"{pair.left} vs {pair.right}"),
        ];
    }

    private static IColumn Column(string name)
    {
        return new ColumnRecord(new String(name), new IntColumnType());
    }
}
