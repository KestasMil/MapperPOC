namespace MapperFramework;

public class InputField<T>
{
    public bool Exists { get; }
    public string? Raw { get; }
    public T? Value { get; }

    public InputField(bool exists, string? raw, T? value)
    {
        Exists = exists;
        Raw = raw;
        Value = value;
    }

    public static InputField<T> Missing() => new InputField<T>(false, null, default);

    public static InputField<T> FromRaw(string raw, Func<string, T> converter) =>
        new InputField<T>(true, raw, converter(raw));

    public static InputField<T> FromValue(T value) =>
        new InputField<T>(true, null, value);
}