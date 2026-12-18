namespace Newtonsoft.Json.Serialization;

[NullableContext(1)]
[Token(Token = "0x20000B0")]
public interface ITraceWriter
{

	[Token(Token = "0x1700009E")]
	public TraceLevel LevelFilter
	{
		[Token(Token = "0x6000465")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000465")]
	public TraceLevel get_LevelFilter() { }

	[Token(Token = "0x6000466")]
	public void Trace(TraceLevel level, string message, Exception ex) { }

}

