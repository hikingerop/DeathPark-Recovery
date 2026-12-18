namespace System.Threading;

[Token(Token = "0x20001C4")]
internal interface IAsyncLocal
{

	[Token(Token = "0x60010D1")]
	public void OnValueChanged(object previousValue, object currentValue, bool contextChanged) { }

}

