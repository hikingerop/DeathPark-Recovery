namespace Firebase.RemoteConfig;

[Token(Token = "0x200000A")]
internal class FirebaseRemoteConfigInternal : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001E")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001F")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x1700000E")]
	public FirebaseApp App
	{
		[Address(RVA = "0xEE9F20", Offset = "0xEE9F20", Length = "0x108")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 264
	}

	[Token(Token = "0x1700000D")]
	internal string InstanceKey
	{
		[Address(RVA = "0xEE6E54", Offset = "0xEE6E54", Length = "0x1C")]
		[Token(Token = "0x6000032")]
		internal get { } //Length: 28
	}

	[Address(RVA = "0xEE9C10", Offset = "0xEE9C10", Length = "0x54")]
	[Token(Token = "0x600002D")]
	internal FirebaseRemoteConfigInternal(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xEE7928", Offset = "0xEE7928", Length = "0x114")]
	[Token(Token = "0x6000034")]
	public Task<Boolean> ActivateAsync() { }

	[Address(RVA = "0xEE7150", Offset = "0xEE7150", Length = "0x6C")]
	[Token(Token = "0x6000030")]
	public override void Dispose() { }

	[Address(RVA = "0xEE9CF4", Offset = "0xEE9CF4", Length = "0x15C")]
	[Token(Token = "0x6000031")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xEE7AD0", Offset = "0xEE7AD0", Length = "0xC0")]
	[Token(Token = "0x6000035")]
	public Task FetchAsync(ulong cacheExpirationInSeconds) { }

	[Address(RVA = "0xEE9C64", Offset = "0xEE9C64", Length = "0x90")]
	[Token(Token = "0x600002F")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEE9F20", Offset = "0xEE9F20", Length = "0x108")]
	[Token(Token = "0x6000037")]
	public FirebaseApp get_App() { }

	[Address(RVA = "0xEE6E54", Offset = "0xEE6E54", Length = "0x1C")]
	[Token(Token = "0x6000032")]
	internal string get_InstanceKey() { }

	[Address(RVA = "0xEE710C", Offset = "0xEE710C", Length = "0x44")]
	[Token(Token = "0x600002E")]
	internal static HandleRef getCPtr(FirebaseRemoteConfigInternal obj) { }

	[Address(RVA = "0xEE7544", Offset = "0xEE7544", Length = "0x160")]
	[Token(Token = "0x6000038")]
	internal static FirebaseRemoteConfigInternal GetInstanceInternal(FirebaseApp app) { }

	[Address(RVA = "0xEE8C0C", Offset = "0xEE8C0C", Length = "0x138")]
	[Token(Token = "0x600003A")]
	internal ConfigValueInternal GetValueInternal(string key) { }

	[Address(RVA = "0xEE9E50", Offset = "0xEE9E50", Length = "0xD0")]
	[Token(Token = "0x6000039")]
	internal static void ReleaseReferenceInternal(FirebaseRemoteConfigInternal rc) { }

	[Address(RVA = "0xEE8A38", Offset = "0xEE8A38", Length = "0xD4")]
	[Token(Token = "0x6000036")]
	internal Task SetConfigSettingsAsync(ConfigSettingsInternal settings) { }

	[Address(RVA = "0xEE891C", Offset = "0xEE891C", Length = "0xD8")]
	[Token(Token = "0x600003B")]
	internal Task SetDefaultsInternalAsync(StringStringMap default_dict) { }

	[Address(RVA = "0xEE6E4C", Offset = "0xEE6E4C", Length = "0x8")]
	[Token(Token = "0x6000033")]
	internal void SetSwigCMemOwn(bool ownership) { }

}

