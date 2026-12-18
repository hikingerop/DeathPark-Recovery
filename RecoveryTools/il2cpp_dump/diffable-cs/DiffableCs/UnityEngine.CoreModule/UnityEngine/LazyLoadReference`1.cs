namespace UnityEngine;

[Token(Token = "0x200017E")]
public struct LazyLoadReference
{
	[Token(Token = "0x40005E1")]
	private const int kInstanceID_None = 0; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40005E2")]
	private int m_InstanceID; //Field offset: 0x0

	[Token(Token = "0x170001BE")]
	public T asset
	{
		[Address(RVA = "0x100D2A0", Offset = "0x100D2A0", Length = "0xCC")]
		[Token(Token = "0x6000A7D")]
		 get { } //Length: 204
		[Address(RVA = "0x100D36C", Offset = "0x100D36C", Length = "0xF0")]
		[Token(Token = "0x6000A7E")]
		 set { } //Length: 240
	}

	[Token(Token = "0x170001BD")]
	public bool isSet
	{
		[Address(RVA = "0x100D290", Offset = "0x100D290", Length = "0x10")]
		[Token(Token = "0x6000A7C")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x100D2A0", Offset = "0x100D2A0", Length = "0xCC")]
	[Token(Token = "0x6000A7D")]
	public T get_asset() { }

	[Address(RVA = "0x100D290", Offset = "0x100D290", Length = "0x10")]
	[Token(Token = "0x6000A7C")]
	public bool get_isSet() { }

	[Address(RVA = "0x100D45C", Offset = "0x100D45C", Length = "0x48")]
	[Token(Token = "0x6000A7F")]
	public static LazyLoadReference<T> op_Implicit(T asset) { }

	[Address(RVA = "0x100D36C", Offset = "0x100D36C", Length = "0xF0")]
	[Token(Token = "0x6000A7E")]
	public void set_asset(T value) { }

}

