namespace UnityEngine;

[Token(Token = "0x200011B")]
public interface ILogger : ILogHandler
{

	[Token(Token = "0x17000152")]
	public bool logEnabled
	{
		[Token(Token = "0x600075B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000151")]
	public ILogHandler logHandler
	{
		[Token(Token = "0x600075A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600075B")]
	public bool get_logEnabled() { }

	[Token(Token = "0x600075A")]
	public ILogHandler get_logHandler() { }

	[Token(Token = "0x600075C")]
	public bool IsLogTypeAllowed(LogType logType) { }

	[Token(Token = "0x600075D")]
	public void Log(LogType logType, object message) { }

	[Token(Token = "0x600075E")]
	public void Log(LogType logType, object message, object context) { }

	[Token(Token = "0x600075F")]
	public void Log(LogType logType, string tag, object message) { }

	[Token(Token = "0x6000760")]
	public void Log(object message) { }

	[Token(Token = "0x6000761")]
	public void Log(string tag, object message) { }

	[Token(Token = "0x6000763")]
	public void LogError(string tag, object message) { }

	[Token(Token = "0x6000765")]
	public void LogException(Exception exception) { }

	[Token(Token = "0x6000764")]
	public void LogFormat(LogType logType, string format, Object[] args) { }

	[Token(Token = "0x6000762")]
	public void LogWarning(string tag, object message) { }

}

