namespace System.Collections;

[Token(Token = "0x2000585")]
public class CaseInsensitiveComparer : IComparer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400171B")]
	private CompareInfo _compareInfo; //Field offset: 0x10

	[Address(RVA = "0x12468DC", Offset = "0x12468DC", Length = "0x7C")]
	[Token(Token = "0x60028AF")]
	public CaseInsensitiveComparer() { }

	[Address(RVA = "0x1246958", Offset = "0x1246958", Length = "0x84")]
	[Token(Token = "0x60028B0")]
	public CaseInsensitiveComparer(CultureInfo culture) { }

	[Address(RVA = "0x12469DC", Offset = "0x12469DC", Length = "0xE0")]
	[Token(Token = "0x60028B1")]
	public override int Compare(object a, object b) { }

}

