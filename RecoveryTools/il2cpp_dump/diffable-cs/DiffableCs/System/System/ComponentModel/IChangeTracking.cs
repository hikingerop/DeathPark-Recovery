namespace System.ComponentModel;

[Token(Token = "0x200014A")]
public interface IChangeTracking
{

	[Token(Token = "0x17000195")]
	public bool IsChanged
	{
		[Token(Token = "0x60007E3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60007E4")]
	public void AcceptChanges() { }

	[Token(Token = "0x60007E3")]
	public bool get_IsChanged() { }

}

