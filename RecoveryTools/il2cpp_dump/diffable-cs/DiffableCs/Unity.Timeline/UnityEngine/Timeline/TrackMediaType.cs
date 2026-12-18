namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4))]
[Obsolete("TrackMediaType has been deprecated. It is no longer required, and will be removed in a future release.", False)]
[Token(Token = "0x2000062")]
public class TrackMediaType : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000162")]
	public readonly MediaType m_MediaType; //Field offset: 0x10

	[Address(RVA = "0x19C3630", Offset = "0x19C3630", Length = "0x28")]
	[Token(Token = "0x6000324")]
	public TrackMediaType(MediaType mt) { }

}

