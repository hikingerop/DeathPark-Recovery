namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200002B")]
public class TrackColorAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D4")]
	private Color m_Color; //Field offset: 0x10

	[Token(Token = "0x1700008A")]
	public Color color
	{
		[Address(RVA = "0x19B746C", Offset = "0x19B746C", Length = "0xC")]
		[Token(Token = "0x60001C1")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x19B7478", Offset = "0x19B7478", Length = "0x44")]
	[Token(Token = "0x60001C2")]
	public TrackColorAttribute(float r, float g, float b) { }

	[Address(RVA = "0x19B746C", Offset = "0x19B746C", Length = "0xC")]
	[Token(Token = "0x60001C1")]
	public Color get_color() { }

}

