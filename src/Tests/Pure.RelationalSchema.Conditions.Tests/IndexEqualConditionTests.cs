using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.ColumnType;
using ColumnRecord = Pure.RelationalSchema.Column.Column;
using IndexRecord = Pure.RelationalSchema.Index.Index;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Conditions.Tests;

public sealed record IndexEqualConditionTests
{
    [Fact]
    public void ReturnsTrueWhenIndexesAreStructurallyEqual()
    {
        IColumn column = new ColumnRecord(new String("Id"), new IntColumnType());

        IIndex first = new IndexRecord(new True(), [column]);
        IIndex second = new IndexRecord(new True(), [column]);

        IBool condition = new IndexEqualCondition(first, second);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenIndexesDiffer()
    {
        IColumn column = new ColumnRecord(new String("Id"), new IntColumnType());

        IIndex first = new IndexRecord(new True(), [column]);
        IIndex second = new IndexRecord(new False(), [column]);

        IBool condition = new IndexEqualCondition(first, second);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueWhenCompositeIndexesHaveSameColumnOrder()
    {
        IIndex first = new IndexRecord(new False(), [Column("A"), Column("B")]);
        IIndex second = new IndexRecord(new False(), [Column("A"), Column("B")]);

        IBool condition = new IndexEqualCondition(first, second);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenIndexColumnOrderDiffers()
    {
        IIndex first = new IndexRecord(new False(), [Column("A"), Column("B")]);
        IIndex second = new IndexRecord(new False(), [Column("B"), Column("A")]);

        IBool condition = new IndexEqualCondition(first, second);

        Assert.False(condition.BoolValue);
    }

    [Theory]
    [InlineData("A", "C", "B")]
    [InlineData("B", "A", "C")]
    [InlineData("B", "C", "A")]
    [InlineData("C", "A", "B")]
    [InlineData("C", "B", "A")]
    public void ReturnsFalseOnPermutedThreeColumnIndex(
        string first,
        string second,
        string third
    )
    {
        IIndex index = new IndexRecord(
            new True(),
            [Column("A"), Column("B"), Column("C")]
        );
        IIndex permuted = new IndexRecord(
            new True(),
            [Column(first), Column(second), Column(third)]
        );

        IBool condition = new IndexEqualCondition(index, permuted);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenDuplicateIndexColumnIsPlacedDifferently()
    {
        IIndex first = new IndexRecord(
            new False(),
            [Column("A"), Column("A"), Column("B")]
        );
        IIndex second = new IndexRecord(
            new False(),
            [Column("A"), Column("B"), Column("A")]
        );

        IBool condition = new IndexEqualCondition(first, second);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenIndexColumnCountDiffers()
    {
        IIndex first = new IndexRecord(new False(), [Column("A"), Column("B")]);
        IIndex second = new IndexRecord(new False(), [Column("A")]);

        IBool condition = new IndexEqualCondition(first, second);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenThirdIndexColumnOrderDiffers()
    {
        IIndex first = new IndexRecord(new False(), [Column("A"), Column("B")]);
        IIndex second = new IndexRecord(new False(), [Column("A"), Column("B")]);
        IIndex third = new IndexRecord(new False(), [Column("B"), Column("A")]);

        IBool condition = new IndexEqualCondition(first, second, third);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueOnSingleIndex()
    {
        IColumn column = new ColumnRecord(new String("Id"), new IntColumnType());

        IIndex index = new IndexRecord(new True(), [column]);

        IBool condition = new IndexEqualCondition(index);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool condition = new IndexEqualCondition();

        _ = Assert.Throws<ArgumentException>(() => condition.BoolValue);
    }

    private static IColumn Column(string name)
    {
        return new ColumnRecord(new String(name), new IntColumnType());
    }
}
