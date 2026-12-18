namespace Mono;

[Token(Token = "0x2000014")]
internal struct RuntimeRemoteClassHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008C")]
	private RemoteClass* value; //Field offset: 0x0

	[Token(Token = "0x17000006")]
	internal RuntimeClassHandle ProxyClass
	{
		[Address(RVA = "0x1127C3C", Offset = "0x1127C3C", Length = "0x18")]
		[Token(Token = "0x600003D")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x1127C3C", Offset = "0x1127C3C", Length = "0x18")]
	[Token(Token = "0x600003D")]
	internal RuntimeClassHandle get_ProxyClass() { }

}

