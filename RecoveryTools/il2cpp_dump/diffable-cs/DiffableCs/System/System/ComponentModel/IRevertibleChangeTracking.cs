namespace System.ComponentModel;

[Token(Token = "0x200014B")]
public interface IRevertibleChangeTracking : IChangeTracking
{

	[Token(Token = "0x60007E5")]
	public void RejectChanges() { }

}

