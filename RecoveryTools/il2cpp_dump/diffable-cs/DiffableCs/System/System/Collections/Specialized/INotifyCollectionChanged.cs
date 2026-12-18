namespace System.Collections.Specialized;

[Token(Token = "0x200018A")]
public interface INotifyCollectionChanged
{

	[Token(Token = "0x14000009")]
	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x60009B2")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60009B3")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60009B2")]
	public void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	[Token(Token = "0x60009B3")]
	public void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

}

