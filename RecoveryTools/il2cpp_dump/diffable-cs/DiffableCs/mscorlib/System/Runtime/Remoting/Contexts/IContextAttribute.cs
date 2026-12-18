namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000350")]
public interface IContextAttribute
{

	[Token(Token = "0x6001B28")]
	public void GetPropertiesForNewContext(IConstructionCallMessage msg) { }

	[Token(Token = "0x6001B29")]
	public bool IsContextOK(Context ctx, IConstructionCallMessage msg) { }

}

