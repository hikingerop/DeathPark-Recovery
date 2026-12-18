namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000019")]
public class FastAction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000076")]
	private LinkedList<Action> delegates; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000077")]
	private Dictionary<Action, LinkedListNode`1<Action>> lookup; //Field offset: 0x18

	[Address(RVA = "0x1AD065C", Offset = "0x1AD065C", Length = "0xC4")]
	[Token(Token = "0x6000034")]
	public FastAction() { }

}

