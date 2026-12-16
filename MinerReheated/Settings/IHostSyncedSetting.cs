namespace MinerReheated.Settings;

internal interface IHostSyncedSetting
{
    string Name { get; }
    int SyncKey { get; }
    string SerializedLocalValue { get; }

    void UseHostValue(string serializedValue);
    void UseDefaultValue();
    void UseLocalValue();
}
