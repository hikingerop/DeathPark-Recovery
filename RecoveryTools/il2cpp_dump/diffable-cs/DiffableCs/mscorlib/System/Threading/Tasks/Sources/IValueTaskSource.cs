namespace System.Threading.Tasks.Sources;

[Token(Token = "0x2000269")]
public interface IValueTaskSource
{

	[Token(Token = "0x6001487")]
	public void GetResult(short token) { }

	[Token(Token = "0x6001485")]
	public ValueTaskSourceStatus GetStatus(short token) { }

	[Token(Token = "0x6001486")]
	public void OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

}

