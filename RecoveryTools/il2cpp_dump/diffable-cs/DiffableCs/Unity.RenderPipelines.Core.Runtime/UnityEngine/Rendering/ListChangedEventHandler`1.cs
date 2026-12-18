namespace UnityEngine.Rendering;

[Token(Token = "0x200005D")]
public sealed class ListChangedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x10112EC", Offset = "0x10112EC", Length = "0x104")]
	[Token(Token = "0x60004BC")]
	public ListChangedEventHandler`1(object object, IntPtr method) { }

	[Address(RVA = "0x1011404", Offset = "0x1011404", Length = "0x28")]
	[Token(Token = "0x60004BE")]
	public override IAsyncResult BeginInvoke(ObservableList<T> sender, ListChangedEventArgs<T> e, AsyncCallback callback, object object) { }

	[Address(RVA = "0x101142C", Offset = "0x101142C", Length = "0xC")]
	[Token(Token = "0x60004BF")]
	public override void EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0x10113F0", Offset = "0x10113F0", Length = "0x14")]
	[Token(Token = "0x60004BD")]
	public override void Invoke(ObservableList<T> sender, ListChangedEventArgs<T> e) { }

}

