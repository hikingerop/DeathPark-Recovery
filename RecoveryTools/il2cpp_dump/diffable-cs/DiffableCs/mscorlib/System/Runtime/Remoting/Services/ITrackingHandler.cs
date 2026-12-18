namespace System.Runtime.Remoting.Services;

[ComVisible(True)]
[Token(Token = "0x200033B")]
public interface ITrackingHandler
{

	[Token(Token = "0x6001AA0")]
	public void DisconnectedObject(object obj) { }

	[Token(Token = "0x6001AA1")]
	public void MarshaledObject(object obj, ObjRef or) { }

	[Token(Token = "0x6001AA2")]
	public void UnmarshaledObject(object obj, ObjRef or) { }

}

