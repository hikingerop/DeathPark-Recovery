namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200001A")]
public class FastAction
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000078")]
	private LinkedList<Action`1<A>> delegates; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000079")]
	private Dictionary<Action`1<A>, LinkedListNode`1<Action`1<A>>> lookup; //Field offset: 0x0

	[Address(RVA = "0xFE8760", Offset = "0xFE8760", Length = "0xA0")]
	[Token(Token = "0x6000035")]
	public FastAction`1() { }

}

