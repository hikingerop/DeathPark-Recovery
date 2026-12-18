namespace System;

[Token(Token = "0x20000C9")]
public interface IAsyncResult
{

	[Token(Token = "0x17000085")]
	public object AsyncState
	{
		[Token(Token = "0x6000747")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000084")]
	public WaitHandle AsyncWaitHandle
	{
		[Token(Token = "0x6000746")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000086")]
	public bool CompletedSynchronously
	{
		[Token(Token = "0x6000748")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000083")]
	public bool IsCompleted
	{
		[Token(Token = "0x6000745")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000747")]
	public object get_AsyncState() { }

	[Token(Token = "0x6000746")]
	public WaitHandle get_AsyncWaitHandle() { }

	[Token(Token = "0x6000748")]
	public bool get_CompletedSynchronously() { }

	[Token(Token = "0x6000745")]
	public bool get_IsCompleted() { }

}

