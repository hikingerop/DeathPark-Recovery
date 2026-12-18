namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200001B")]
public class FastAction
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400007A")]
	private LinkedList<Action`2<A, B>> delegates; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400007B")]
	private Dictionary<Action`2<A, B>, LinkedListNode`1<Action`2<A, B>>> lookup; //Field offset: 0x0

	[Address(RVA = "0xFE89C4", Offset = "0xFE89C4", Length = "0xA0")]
	[Token(Token = "0x6000037")]
	public FastAction`2() { }

	[Address(RVA = "0xFE8800", Offset = "0xFE8800", Length = "0x1C4")]
	[Token(Token = "0x6000036")]
	public void Call(A a, B b) { }

}

