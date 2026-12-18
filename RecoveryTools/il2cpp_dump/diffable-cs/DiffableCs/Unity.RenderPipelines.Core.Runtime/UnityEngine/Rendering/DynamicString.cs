namespace UnityEngine.Rendering;

[DebuggerDisplay("Size = {size} Capacity = {capacity}")]
[Token(Token = "0x2000048")]
public class DynamicString : DynamicArray<Char>
{

	[Address(RVA = "0x18E5A48", Offset = "0x18E5A48", Length = "0x48")]
	[Token(Token = "0x600047C")]
	public DynamicString() { }

	[Address(RVA = "0x18E5A90", Offset = "0x18E5A90", Length = "0xB8")]
	[Token(Token = "0x600047D")]
	public DynamicString(string s) { }

	[Address(RVA = "0x18E5B48", Offset = "0x18E5B48", Length = "0x5C")]
	[Token(Token = "0x600047E")]
	public DynamicString(int capacity) { }

	[Address(RVA = "0x18E5BA4", Offset = "0x18E5BA4", Length = "0x118")]
	[Token(Token = "0x600047F")]
	public void Append(string s) { }

	[Address(RVA = "0x18E5CBC", Offset = "0x18E5CBC", Length = "0x58")]
	[Token(Token = "0x6000480")]
	public void Append(DynamicString s) { }

	[Address(RVA = "0x18E5D14", Offset = "0x18E5D14", Length = "0x4C")]
	[Token(Token = "0x6000481")]
	public virtual string ToString() { }

}

