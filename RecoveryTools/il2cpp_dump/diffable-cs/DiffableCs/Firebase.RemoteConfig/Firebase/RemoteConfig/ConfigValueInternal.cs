namespace Firebase.RemoteConfig;

[Token(Token = "0x200000B")]
internal class ConfigValueInternal : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000020")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000021")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x1700000F")]
	public CharVector data
	{
		[Address(RVA = "0xEE8D44", Offset = "0xEE8D44", Length = "0x108")]
		[Token(Token = "0x6000040")]
		 get { } //Length: 264
	}

	[Token(Token = "0x17000010")]
	public ValueSource source
	{
		[Address(RVA = "0xEE8E4C", Offset = "0xEE8E4C", Length = "0xD0")]
		[Token(Token = "0x6000041")]
		 get { } //Length: 208
	}

	[Address(RVA = "0xEEA3C0", Offset = "0xEEA3C0", Length = "0x54")]
	[Token(Token = "0x600003C")]
	internal ConfigValueInternal(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xEE8F1C", Offset = "0xEE8F1C", Length = "0x6C")]
	[Token(Token = "0x600003E")]
	public override void Dispose() { }

	[Address(RVA = "0xEEA528", Offset = "0xEEA528", Length = "0x1A0")]
	[Token(Token = "0x600003F")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xEEA498", Offset = "0xEEA498", Length = "0x90")]
	[Token(Token = "0x600003D")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEE8D44", Offset = "0xEE8D44", Length = "0x108")]
	[Token(Token = "0x6000040")]
	public CharVector get_data() { }

	[Address(RVA = "0xEE8E4C", Offset = "0xEE8E4C", Length = "0xD0")]
	[Token(Token = "0x6000041")]
	public ValueSource get_source() { }

}

