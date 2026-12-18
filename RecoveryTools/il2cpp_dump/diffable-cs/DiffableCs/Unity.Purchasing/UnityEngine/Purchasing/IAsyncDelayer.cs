namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000080")]
internal interface IAsyncDelayer
{

	[Token(Token = "0x600019C")]
	public Task Delay(int delayMilliseconds) { }

}

