namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000532")]
internal class BasicNodePool : LinkedPool<BasicNode`1<T>>
{

	[Address(RVA = "0xF9F99C", Offset = "0xF9F99C", Length = "0xC4")]
	[Token(Token = "0x600251B")]
	public BasicNodePool`1() { }

	[Address(RVA = "0xF9F91C", Offset = "0xF9F91C", Length = "0x80")]
	[Token(Token = "0x600251A")]
	private static BasicNode<T> Create() { }

	[Address(RVA = "0xF9F858", Offset = "0xF9F858", Length = "0xC4")]
	[Token(Token = "0x6002519")]
	private static void Reset(BasicNode<T> node) { }

}

