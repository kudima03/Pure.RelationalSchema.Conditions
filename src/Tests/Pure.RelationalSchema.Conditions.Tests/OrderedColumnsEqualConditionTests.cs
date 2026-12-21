using Pure.Primitives.Abstractions.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.ColumnType;
using ColumnRecord = Pure.RelationalSchema.Column.Column;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Conditions.Tests;

public sealed record OrderedColumnsEqualConditionTests
{
    private static readonly IColumn A = new ColumnRecord(
        new String("A"),
        new IntColumnType()
    );

    private static readonly IColumn B = new ColumnRecord(
        new String("B"),
        new IntColumnType()
    );

    private static readonly IColumn C = new ColumnRecord(
        new String("C"),
        new IntColumnType()
    );

    [Fact]
    public void ReturnsTrueWhenColumnsAreEqualInSameOrder()
    {
        IBool condition = new OrderedColumnsEqualCondition(
            [A, B, C],
            [
                new ColumnRecord(new String("A"), new IntColumnType()),
                new ColumnRecord(new String("B"), new IntColumnType()),
                new ColumnRecord(new String("C"), new IntColumnType()),
            ]
        );

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenColumnOrderDiffers()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B], [B, A]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenOnlyFirstColumnDiffers()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B], [C, B]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenOnlyLastColumnDiffers()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B], [A, C]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenColumnTypeDiffers()
    {
        IBool condition = new OrderedColumnsEqualCondition(
            [A],
            [new ColumnRecord(new String("A"), new StringColumnType())]
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenFirstListIsLonger()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B], [A]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenFirstListIsShorter()
    {
        IBool condition = new OrderedColumnsEqualCondition([A], [A, B]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenDuplicatesArePlacedDifferently()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, A, B], [A, B, A]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueWhenDuplicatesArePlacedEqually()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B, A], [A, B, A]);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueOnThreeEqualLists()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B], [A, B], [A, B]);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsFalseWhenOnlyThirdListDiffers()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B], [A, B], [B, A]);

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueOnEmptyLists()
    {
        IBool condition = new OrderedColumnsEqualCondition([], []);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ReturnsTrueOnSingleList()
    {
        IBool condition = new OrderedColumnsEqualCondition([A, B]);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool condition = new OrderedColumnsEqualCondition();

        _ = Assert.Throws<ArgumentException>(() => condition.BoolValue);
    }
}
