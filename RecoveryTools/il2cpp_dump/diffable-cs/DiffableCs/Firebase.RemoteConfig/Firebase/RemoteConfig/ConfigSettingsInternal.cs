namespace Firebase.RemoteConfig;

[Token(Token = "0x2000009")]
internal class ConfigSettingsInternal : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001C")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001D")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x1700000B")]
	public ulong fetch_timeout_in_milliseconds
	{
		[Address(RVA = "0xEE6788", Offset = "0xEE6788", Length = "0xD4")]
		[Token(Token = "0x600002A")]
		 set { } //Length: 212
	}

	[Token(Token = "0x1700000C")]
	public ulong minimum_fetch_interval_in_milliseconds
	{
		[Address(RVA = "0xEE685C", Offset = "0xEE685C", Length = "0xD4")]
		[Token(Token = "0x600002B")]
		 set { } //Length: 212
	}

	[Address(RVA = "0xEE96F4", Offset = "0xEE96F4", Length = "0x54")]
	[Token(Token = "0x6000025")]
	internal ConfigSettingsInternal(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xEE6690", Offset = "0xEE6690", Length = "0xF8")]
	[Token(Token = "0x600002C")]
	internal ConfigSettingsInternal() { }

	[Address(RVA = "0xEE981C", Offset = "0xEE981C", Length = "0x6C")]
	[Token(Token = "0x6000028")]
	public override void Dispose() { }

	[Address(RVA = "0xEE9888", Offset = "0xEE9888", Length = "0x1A0")]
	[Token(Token = "0x6000029")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xEE978C", Offset = "0xEE978C", Length = "0x90")]
	[Token(Token = "0x6000027")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEE9748", Offset = "0xEE9748", Length = "0x44")]
	[Token(Token = "0x6000026")]
	internal static HandleRef getCPtr(ConfigSettingsInternal obj) { }

	[Address(RVA = "0xEE6788", Offset = "0xEE6788", Length = "0xD4")]
	[Token(Token = "0x600002A")]
	public void set_fetch_timeout_in_milliseconds(ulong value) { }

	[Address(RVA = "0xEE685C", Offset = "0xEE685C", Length = "0xD4")]
	[Token(Token = "0x600002B")]
	public void set_minimum_fetch_interval_in_milliseconds(ulong value) { }

}

