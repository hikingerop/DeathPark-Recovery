namespace System.ComponentModel;

[Token(Token = "0x200014C")]
public interface INotifyPropertyChanged
{

	[Token(Token = "0x14000001")]
	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x60007E6")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60007E7")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60007E6")]
	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	[Token(Token = "0x60007E7")]
	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

}

