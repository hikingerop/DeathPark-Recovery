namespace UnityEngine;

[Token(Token = "0x200011A")]
public interface ILogHandler
{

	[Token(Token = "0x6000759")]
	public void LogException(Exception exception, object context) { }

	[Token(Token = "0x6000758")]
	public void LogFormat(LogType logType, object context, string format, Object[] args) { }

}

