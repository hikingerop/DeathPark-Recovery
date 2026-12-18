namespace Firebase.RemoteConfig;

[Token(Token = "0x2000007")]
internal class ConfigUpdateInternal : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000016")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000017")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x1700000A")]
	public StringList updated_keys
	{
		[Address(RVA = "0xEE9084", Offset = "0xEE9084", Length = "0x108")]
		[Token(Token = "0x6000024")]
		 get { } //Length: 264
	}

	[Address(RVA = "0xEE918C", Offset = "0xEE918C", Length = "0x54")]
	[Token(Token = "0x6000020")]
	internal ConfigUpdateInternal(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xEE93F0", Offset = "0xEE93F0", Length = "0x6C")]
	[Token(Token = "0x6000022")]
	public override void Dispose() { }

	[Address(RVA = "0xEE945C", Offset = "0xEE945C", Length = "0x1A0")]
	[Token(Token = "0x6000023")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xEE9360", Offset = "0xEE9360", Length = "0x90")]
	[Token(Token = "0x6000021")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEE9084", Offset = "0xEE9084", Length = "0x108")]
	[Token(Token = "0x6000024")]
	public StringList get_updated_keys() { }

}

