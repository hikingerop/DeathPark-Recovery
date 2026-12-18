namespace UnityEngine.Rendering;

[Token(Token = "0x2000017")]
public interface ICameraHistoryWriteAccess
{

	[Token(Token = "0x600009A")]
	public Type GetHistoryForWrite() { }

	[Token(Token = "0x6000099")]
	public bool IsAccessRequested() { }

	[Token(Token = "0x600009B")]
	public bool IsWritten() { }

}

