namespace UnityEngine.Rendering;

[Token(Token = "0x200005C")]
public sealed class ListChangedEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000138")]
	public readonly int index; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000139")]
	public readonly T item; //Field offset: 0x0

	[Address(RVA = "0x10111A8", Offset = "0x10111A8", Length = "0x144")]
	[Token(Token = "0x60004BB")]
	public ListChangedEventArgs`1(int index, T item) { }

}

