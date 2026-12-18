namespace Uniject;

[Token(Token = "0x2000005")]
internal interface IThreadUtils
{

	[Token(Token = "0x17000001")]
	public bool IsRunningOnMainThread
	{
		[Token(Token = "0x6000005")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000005")]
	public bool get_IsRunningOnMainThread() { }

	[Token(Token = "0x6000006")]
	public Task PostAsync(Action action) { }

}

