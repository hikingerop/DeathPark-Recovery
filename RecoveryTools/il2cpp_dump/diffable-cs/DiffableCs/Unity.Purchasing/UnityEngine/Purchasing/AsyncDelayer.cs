namespace UnityEngine.Purchasing;

[Token(Token = "0x200007F")]
internal class AsyncDelayer : IAsyncDelayer
{

	[Address(RVA = "0x188DC24", Offset = "0x188DC24", Length = "0x8")]
	[Token(Token = "0x600019B")]
	public AsyncDelayer() { }

	[Address(RVA = "0x188DBCC", Offset = "0x188DBCC", Length = "0x58")]
	[NullableContext(1)]
	[Token(Token = "0x600019A")]
	public override Task Delay(int delayMilliseconds) { }

}

