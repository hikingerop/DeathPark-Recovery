namespace Firebase.RemoteConfig;

[Token(Token = "0x2000005")]
public sealed class FirebaseRemoteConfig
{
	[Token(Token = "0x4000009")]
	private static readonly Dictionary<String, FirebaseRemoteConfig> remoteConfigByInstanceKey; //Field offset: 0x0
	[Token(Token = "0x400000D")]
	private static ConfigUpdateDelegate configUpdateDelegate; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000A")]
	private FirebaseRemoteConfigInternal remoteConfigInternal; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000B")]
	private readonly FirebaseApp firebaseApp; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000C")]
	private string instanceKey; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000E")]
	private EventHandler<ConfigUpdateEventArgs> ConfigUpdateListenerImpl; //Field offset: 0x28

	[Token(Token = "0x17000009")]
	public static FirebaseRemoteConfig DefaultInstance
	{
		[Address(RVA = "0xEE7884", Offset = "0xEE7884", Length = "0x84")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 132
	}

	[Address(RVA = "0xEE91E0", Offset = "0xEE91E0", Length = "0xE0")]
	[Token(Token = "0x600001F")]
	private static FirebaseRemoteConfig() { }

	[Address(RVA = "0xEE6D80", Offset = "0xEE6D80", Length = "0xCC")]
	[Token(Token = "0x6000010")]
	private FirebaseRemoteConfig(FirebaseRemoteConfigInternal remoteConfig, FirebaseApp app) { }

	[Address(RVA = "0xEE7908", Offset = "0xEE7908", Length = "0x20")]
	[Token(Token = "0x6000018")]
	public Task<Boolean> ActivateAsync() { }

	[Address(RVA = "0xEE6C78", Offset = "0xEE6C78", Length = "0x108")]
	[MonoPInvokeCallback(typeof(ConfigUpdateDelegate))]
	[Token(Token = "0x600001E")]
	private static void ConfigUpdateMethod(string appName, IntPtr configUpdatePtr, int error) { }

	[Address(RVA = "0xEE6EF4", Offset = "0xEE6EF4", Length = "0x218")]
	[Token(Token = "0x6000012")]
	private void Dispose() { }

	[Address(RVA = "0xEE7A3C", Offset = "0xEE7A3C", Length = "0x94")]
	[Token(Token = "0x6000019")]
	public Task FetchAsync(TimeSpan cacheExpiration) { }

	[Address(RVA = "0xEE6E70", Offset = "0xEE6E70", Length = "0x84")]
	[Token(Token = "0x6000011")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEE76A4", Offset = "0xEE76A4", Length = "0x1E0")]
	[Token(Token = "0x6000016")]
	private static FirebaseRemoteConfig FindByKey(string instanceKey) { }

	[Address(RVA = "0xEE7884", Offset = "0xEE7884", Length = "0x84")]
	[Token(Token = "0x6000017")]
	public static FirebaseRemoteConfig get_DefaultInstance() { }

	[Address(RVA = "0xEE7284", Offset = "0xEE7284", Length = "0x2C0")]
	[Token(Token = "0x6000015")]
	public static FirebaseRemoteConfig GetInstance(FirebaseApp app) { }

	[Address(RVA = "0xEE8B0C", Offset = "0xEE8B0C", Length = "0x100")]
	[Token(Token = "0x600001C")]
	public ConfigValue GetValue(string key) { }

	[Address(RVA = "0xEE71BC", Offset = "0xEE71BC", Length = "0x78")]
	[Token(Token = "0x6000013")]
	private void OnAppDisposed(object sender, EventArgs eventArgs) { }

	[Address(RVA = "0xEE8F88", Offset = "0xEE8F88", Length = "0xFC")]
	[Token(Token = "0x600001D")]
	internal void OnConfigUpdate(ConfigUpdateInternal configUpdate, RemoteConfigError error) { }

	[Address(RVA = "0xEE89F4", Offset = "0xEE89F4", Length = "0x44")]
	[Token(Token = "0x600001B")]
	public Task SetConfigSettingsAsync(ConfigSettings settings) { }

	[Address(RVA = "0xEE7B90", Offset = "0xEE7B90", Length = "0x3C")]
	[Token(Token = "0x600001A")]
	public Task SetDefaultsAsync(IDictionary<String, Object> defaults) { }

	[Address(RVA = "0xEE7234", Offset = "0xEE7234", Length = "0x50")]
	[Token(Token = "0x6000014")]
	private void ThrowIfNull() { }

}

