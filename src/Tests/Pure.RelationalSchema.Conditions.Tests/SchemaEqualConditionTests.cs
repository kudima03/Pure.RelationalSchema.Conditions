using Pure.Primitives.Abstractions.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using ColumnRecord = Pure.RelationalSchema.Column.Column;
using ForeignKeyRecord = Pure.RelationalSchema.ForeignKey.ForeignKey;
using SchemaRecord = Pure.RelationalSchema.Schema.Schema;
using String = Pure.Primitives.String.String;
using TableRecord = Pure.RelationalSchema.Table.Table;

namespace Pure.RelationalSchema.Conditions.Tests;

public sealed record SchemaEqualConditionTests
{
    [Fact]
    public void ReturnsTrueWhenSchemasAreStructurallyEqual()
    {
        ITable table = new TableRecord(
            new String("Users"),
            [new ColumnRecord(new String("Id"), new IntColumnType())],
            []
        );

        ISchema first = new SchemaRecord(new String("Schema1"), [table], []);
        ISchema second = new SchemaRecord(new String("Schema1"), [table], []);

        IBool condition = new SchemaEqualCondition(first, second);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenSchemasDiffer()
    {
        ITable table = new TableRecord(
            new String("Users"),
            [new ColumnRecord(new String("Id"), new IntColumnType())],
            []
        );

        ISchema first = new SchemaRecord(new String("Schema1"), [table], []);
        ISchema second = new SchemaRecord(new String("Schema2"), [table], []);

        IBool condition = new SchemaEqualCondition(first, second);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueWhenTablesAreInOtherOrder()
    {
        ITable users = new TableRecord(new String("Users"), [Column("Id")], []);
        ITable orders = new TableRecord(new String("Orders"), [Column("Id")], []);

        ISchema first = new SchemaRecord(new String("Shop"), [users, orders], []);
        ISchema second = new SchemaRecord(new String("Shop"), [orders, users], []);

        IBool condition = new SchemaEqualCondition(first, second);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueWhenForeignKeysAreInOtherOrder()
    {
        ITable orders = new TableRecord(
            new String("Orders"),
            [Column("A"), Column("B")],
            []
        );
        ITable users = new TableRecord(
            new String("Users"),
            [Column("X"), Column("Y")],
            []
        );
        IForeignKey composite = new ForeignKeyRecord(
            orders,
            [Column("A"), Column("B")],
            users,
            [Column("X"), Column("Y")]
        );
        IForeignKey single = new ForeignKeyRecord(
            orders,
            [Column("A")],
            users,
            [Column("X")]
        );

        ISchema first = new SchemaRecord(
            new String("Shop"),
            [orders, users],
            [composite, single]
        );
        ISchema second = new SchemaRecord(
            new String("Shop"),
            [orders, users],
            [single, composite]
        );

        IBool condition = new SchemaEqualCondition(first, second);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenForeignKeyColumnOrderDiffers()
    {
        ITable orders = new TableRecord(
            new String("Orders"),
            [Column("A"), Column("B")],
            []
        );
        ITable users = new TableRecord(
            new String("Users"),
            [Column("X"), Column("Y")],
            []
        );

        ISchema first = new SchemaRecord(
            new String("Shop"),
            [orders, users],
            [
                new ForeignKeyRecord(
                    orders,
                    [Column("A"), Column("B")],
                    users,
                    [Column("X"), Column("Y")]
                ),
            ]
        );
        ISchema second = new SchemaRecord(
            new String("Shop"),
            [orders, users],
            [
                new ForeignKeyRecord(
                    orders,
                    [Column("B"), Column("A")],
                    users,
                    [Column("Y"), Column("X")]
                ),
            ]
        );

        IBool condition = new SchemaEqualCondition(first, second);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueOnSingleSchema()
    {
        ISchema schema = new SchemaRecord(new String("Schema1"), [], []);

        IBool condition = new SchemaEqualCondition(schema);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool condition = new SchemaEqualCondition();

        _ = Assert.Throws<ArgumentException>(() => condition.BoolValue);
    }

    private static IColumn Column(string name)
    {
        return new ColumnRecord(new String(name), new IntColumnType());
    }
}
