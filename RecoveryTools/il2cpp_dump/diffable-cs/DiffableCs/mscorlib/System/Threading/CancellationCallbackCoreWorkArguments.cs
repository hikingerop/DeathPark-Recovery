namespace System.Threading;

[Token(Token = "0x20001E2")]
internal struct CancellationCallbackCoreWorkArguments
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000914")]
	internal SparselyPopulatedArrayFragment<CancellationCallbackInfo> _currArrayFragment; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000915")]
	internal int _currArrayIndex; //Field offset: 0x8

	[Address(RVA = "0x12FA47C", Offset = "0x12FA47C", Length = "0xC")]
	[Token(Token = "0x600114F")]
	public CancellationCallbackCoreWorkArguments(SparselyPopulatedArrayFragment<CancellationCallbackInfo> currArrayFragment, int currArrayIndex) { }

}

