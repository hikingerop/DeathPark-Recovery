namespace System;

[Token(Token = "0x2000131")]
public interface IServiceProvider
{

	[Token(Token = "0x6000BBE")]
	public object GetService(Type serviceType) { }

}

