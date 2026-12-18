namespace System.Collections.Specialized;

[Token(Token = "0x200018D")]
public sealed class NotifyCollectionChangedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x17465FC", Offset = "0x17465FC", Length = "0x104")]
	[Token(Token = "0x60009BC")]
	public NotifyCollectionChangedEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1746700", Offset = "0x1746700", Length = "0x14")]
	[Token(Token = "0x60009BD")]
	public override void Invoke(object sender, NotifyCollectionChangedEventArgs e) { }

}

