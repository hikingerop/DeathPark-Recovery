namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
[Token(Token = "0x2000063")]
public class TrackClipTypeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000163")]
	public readonly Type inspectedType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000164")]
	public readonly bool allowAutoCreate; //Field offset: 0x18

	[Address(RVA = "0x19C3658", Offset = "0x19C3658", Length = "0x30")]
	[Token(Token = "0x6000325")]
	public TrackClipTypeAttribute(Type clipClass) { }

	[Address(RVA = "0x19C3688", Offset = "0x19C3688", Length = "0x28")]
	[Token(Token = "0x6000326")]
	public TrackClipTypeAttribute(Type clipClass, bool allowAutoCreate) { }

}

