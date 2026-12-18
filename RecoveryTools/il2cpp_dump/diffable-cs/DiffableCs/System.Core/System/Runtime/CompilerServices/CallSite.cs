namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000249")]
public class CallSite
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400041A")]
	internal readonly CallSiteBinder _binder; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400041B")]
	internal bool _match; //Field offset: 0x18

	[Token(Token = "0x17000247")]
	public CallSiteBinder Binder
	{
		[Address(RVA = "0x1415B90", Offset = "0x1415B90", Length = "0x8")]
		[Token(Token = "0x6000B21")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1415B68", Offset = "0x1415B68", Length = "0x28")]
	[Token(Token = "0x6000B20")]
	internal CallSite(CallSiteBinder binder) { }

	[Address(RVA = "0x1415B90", Offset = "0x1415B90", Length = "0x8")]
	[Token(Token = "0x6000B21")]
	public CallSiteBinder get_Binder() { }

}

