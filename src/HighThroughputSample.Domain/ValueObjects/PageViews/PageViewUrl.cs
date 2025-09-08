using HighThroughputSample.Domain.Exceptions.PageViews;

namespace HighThroughputSample.Domain.ValueObjects.PageViews;

public record PageViewUrl
{
    public string Value { get; }

    public PageViewUrl(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PageViewUrlException();
        }

        Value = value.Trim();
    }

    public static implicit operator string(PageViewUrl name)
            => name.Value;

    public static implicit operator PageViewUrl(string name)
        => new(name);
}
