using HighThroughputSample.Domain.Exceptions.PageViews;

namespace HighThroughputSample.Domain.ValueObjects.PageViews;

public record PageViewId
{
    public Guid Value { get; }

    public PageViewId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new PageViewIdException();
        }

        Value = value;
    }

    public static implicit operator Guid(PageViewId id)
          => id.Value;

    public static implicit operator PageViewId(Guid id)
        => new(id);
}
