using Pure.Primitives.Abstractions.Bool;
using Pure.RelationalSchema.Abstractions.Column;

namespace Pure.RelationalSchema.Conditions;

internal sealed record OrderedColumnsEqualCondition : IBool
{
    private readonly IEnumerable<IEnumerable<IColumn>> _columnLists;

    public OrderedColumnsEqualCondition(
        params IEnumerable<IEnumerable<IColumn>> columnLists
    )
    {
        _columnLists = columnLists;
    }

    public bool BoolValue
    {
        get
        {
            IColumn[][] lists = [.. _columnLists.Select(columns => columns.ToArray())];

            return lists.Length == 0
                ? throw new ArgumentException()
                : lists.Select(columns => columns.Length).Distinct().Count() == 1
                    && Enumerable
                        .Range(0, lists[0].Length)
                        .All(position =>
                            new ColumnEqualCondition(
                                lists.Select(columns => columns[position])
                            ).BoolValue
                        );
        }
    }
}
