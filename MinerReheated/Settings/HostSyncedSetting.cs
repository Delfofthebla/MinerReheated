using BepInEx.Configuration;

namespace MinerReheated.Settings;

internal sealed class HostSyncedSetting<T>(ConfigEntry<T> entry) : IHostSyncedSetting
{
    private bool _hasHostValue;
    private T _hostValue;

    public T Value => _hasHostValue ? _hostValue : entry.Value;
    public string Name => $"{entry.Definition.Section}/{entry.Definition.Key}";
    public int SyncKey { get; } = StableHash($"{entry.Definition.Section}\n{entry.Definition.Key}\n{typeof(T).FullName}");
    public string SerializedLocalValue => TomlTypeConverter.ConvertToString(entry.Value, typeof(T));

    public void UseHostValue(string serializedValue) => SetHostValue(TomlTypeConverter.ConvertToValue<T>(serializedValue));

    public void UseDefaultValue() => SetHostValue((T)entry.DefaultValue);

    public void UseLocalValue() => _hasHostValue = false;

    private void SetHostValue(T value)
    {
        _hostValue = value;
        _hasHostValue = true;
    }

    private static int StableHash(string text)
    {
        var hash = 2166136261u;

        foreach (var character in text)
            hash = (hash ^ character) * 16777619u;

        return (int)hash;
    }
}
