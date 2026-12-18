namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200001C")]
public class FastAction
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400007C")]
	private LinkedList<Action`3<A, B, C>> delegates; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400007D")]
	private Dictionary<Action`3<A, B, C>, LinkedListNode`1<Action`3<A, B, C>>> lookup; //Field offset: 0x0

	[Address(RVA = "0xFE8A64", Offset = "0xFE8A64", Length = "0xA0")]
	[Token(Token = "0x6000038")]
	public FastAction`3() { }

}

