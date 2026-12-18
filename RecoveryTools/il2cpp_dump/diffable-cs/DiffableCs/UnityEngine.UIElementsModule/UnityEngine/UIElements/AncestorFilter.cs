namespace UnityEngine.UIElements;

[Token(Token = "0x2000179")]
internal class AncestorFilter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000743")]
	private CountingBloomFilter m_CountingBloomFilter; //Field offset: 0x10
	[FieldOffset(Offset = "0x4010")]
	[Token(Token = "0x4000744")]
	private Stack<Int32> m_HashStack; //Field offset: 0x4010

	[Address(RVA = "0x1C6E6A8", Offset = "0x1C6E6A8", Length = "0x80")]
	[Token(Token = "0x6000B3D")]
	public AncestorFilter() { }

	[Address(RVA = "0x1C6E728", Offset = "0x1C6E728", Length = "0xA0")]
	[Token(Token = "0x6000B3E")]
	private void AddHash(int hash) { }

	[Address(RVA = "0x1C6E7C8", Offset = "0x1C6E7C8", Length = "0x58")]
	[Token(Token = "0x6000B3F")]
	public bool IsCandidate(StyleComplexSelector complexSel) { }

	[Address(RVA = "0x1C6E9B4", Offset = "0x1C6E9B4", Length = "0x104")]
	[Token(Token = "0x6000B41")]
	public void PopElement() { }

	[Address(RVA = "0x1C6E820", Offset = "0x1C6E820", Length = "0x194")]
	[Token(Token = "0x6000B40")]
	public void PushElement(VisualElement element) { }

}

