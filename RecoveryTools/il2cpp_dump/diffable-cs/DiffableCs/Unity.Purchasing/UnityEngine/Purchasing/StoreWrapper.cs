namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000AD")]
internal class StoreWrapper : IStoreWrapper
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000111")]
	private InternalStore m_InternalStore; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000112")]
	private readonly string <name>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700004A")]
	public override Store instance
	{
		[Address(RVA = "0x18908C8", Offset = "0x18908C8", Length = "0x8")]
		[Token(Token = "0x6000211")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	public override string name
	{
		[Address(RVA = "0x18908C0", Offset = "0x18908C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000210")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18908E4", Offset = "0x18908E4", Length = "0x2C")]
	[Token(Token = "0x6000213")]
	public StoreWrapper(string name, InternalStore instance) { }

	[Address(RVA = "0x18908C8", Offset = "0x18908C8", Length = "0x8")]
	[Token(Token = "0x6000211")]
	public override Store get_instance() { }

	[Address(RVA = "0x18908C0", Offset = "0x18908C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000210")]
	public override string get_name() { }

	[Address(RVA = "0x18908D0", Offset = "0x18908D0", Length = "0x14")]
	[Token(Token = "0x6000212")]
	public override ConnectionState GetStoreConnectionState() { }

}

