namespace Uniject;

[Token(Token = "0x2000006")]
internal interface IUtil
{

	[Token(Token = "0x6000007")]
	public void RunOnMainThread(Action runnable) { }

}

