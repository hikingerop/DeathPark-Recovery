namespace System.Runtime.Remoting.Lifetime;

[ComVisible(True)]
[Token(Token = "0x2000342")]
public interface ISponsor
{

	[Token(Token = "0x6001AD0")]
	public TimeSpan Renewal(ILease lease) { }

}

