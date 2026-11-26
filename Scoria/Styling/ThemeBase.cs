using System.Runtime.CompilerServices;

namespace Scoria.Styling;

/// <summary>
/// Base class for theme objects that store named values and support cloning.
/// </summary>
/// <typeparam name="T">The concrete theme type.</typeparam>
public abstract class ThemeBase<T> : ICloneable
    where T : ThemeBase<T>
{
    private readonly Dictionary<string, object> _map = [];

    /// <summary>Initializes a new empty instance.</summary>
    protected ThemeBase()
    {

    }

    /// <summary>Initializes a new instance with values copied from <paramref name="original"/>.</summary>
    /// <param name="original">The instance whose values are copied.</param>
    protected ThemeBase(ThemeBase<T> original)
    {
        foreach ((string key, object value) in original._map)
        {
            _map[key] = value is ICloneable cloneable ? cloneable.Clone() : value;
        }
    }

    internal TValue Get<TValue>(TValue defaultValue, bool addIfNotFound = false, [CallerMemberName] string memberName = "")
        where TValue : notnull
    {
        return Get(() => defaultValue, addIfNotFound, memberName);
    }

    internal TValue Get<TValue>(Func<TValue> defaultFactory, bool addIfNotFound = false, [CallerMemberName] string memberName = "")
        where TValue : notnull
    {
        return Get($"{nameof(Scoria)}.{memberName}", defaultFactory, addIfNotFound);
    }

    /// <summary>Gets a named value, returning <paramref name="defaultValue"/> when it is not set.</summary>
    /// <typeparam name="TValue">The type of the stored value.</typeparam>
    /// <param name="name">The name the value is stored under.</param>
    /// <param name="defaultValue">The value returned when nothing is stored under <paramref name="name"/>.</param>
    /// <param name="addIfNotFound">When <see langword="true"/>, stores <paramref name="defaultValue"/> under <paramref name="name"/> if it is missing.</param>
    public TValue Get<TValue>(string name, TValue defaultValue, bool addIfNotFound = false)
        where TValue : notnull
    {
        return Get(name, () => defaultValue, addIfNotFound);
    }

    /// <summary>Gets a named value, creating it from <paramref name="defaultFactory"/> when it is not set.</summary>
    /// <typeparam name="TValue">The type of the stored value.</typeparam>
    /// <param name="name">The name the value is stored under.</param>
    /// <param name="defaultFactory">Creates the value returned when nothing is stored under <paramref name="name"/>.</param>
    /// <param name="addIfNotFound">When <see langword="true"/>, stores the created value under <paramref name="name"/> if it is missing.</param>
    public TValue Get<TValue>(string name, Func<TValue> defaultFactory, bool addIfNotFound = false)
        where TValue : notnull
    {
        if (_map.TryGetValue(GetFullName<TValue>(name), out object? value) && value is TValue typedValue)
        {
            return typedValue;
        }
        TValue defaultValue = defaultFactory();
        if (addIfNotFound)
            _map[GetFullName<TValue>(name)] = defaultValue;
        return defaultValue;
    }

    internal void Set<TValue>(TValue value, [CallerMemberName] string memberName = "")
        where TValue : notnull
    {
        Set($"{nameof(Scoria)}.{memberName}", value);
    }

    /// <summary>Stores a named value.</summary>
    /// <typeparam name="TValue">The type of the stored value.</typeparam>
    /// <param name="name">The name the value is stored under.</param>
    /// <param name="value">The value to store.</param>
    public void Set<TValue>(string name, TValue value)
        where TValue : notnull
    {
        _map[GetFullName<TValue>(name)] = value;
    }

    private string GetFullName<TValue>(string name)
    {
        return typeof(TValue).FullName + " " + name;
    }

    /// <summary>Creates a copy of this theme instance.</summary>
    public abstract T Clone();

    object ICloneable.Clone()
    {
        return Clone();
    }
}

