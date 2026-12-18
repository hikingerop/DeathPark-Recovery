namespace System.Threading.Tasks.Sources;

[Token(Token = "0x200026A")]
public interface IValueTaskSource
{

	[Token(Token = "0x600148A")]
	public TResult GetResult(short token) { }

	[Token(Token = "0x6001488")]
	public ValueTaskSourceStatus GetStatus(short token) { }

	[Token(Token = "0x6001489")]
	public void OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

}

