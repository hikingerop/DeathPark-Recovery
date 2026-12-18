namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x2000066")]
public class TrackBindingTypeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000169")]
	public readonly Type type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016A")]
	public readonly TrackBindingFlags flags; //Field offset: 0x18

	[Address(RVA = "0x19C36B8", Offset = "0x19C36B8", Length = "0x30")]
	[Token(Token = "0x6000328")]
	public TrackBindingTypeAttribute(Type type) { }

	[Address(RVA = "0x19C36E8", Offset = "0x19C36E8", Length = "0x30")]
	[Token(Token = "0x6000329")]
	public TrackBindingTypeAttribute(Type type, TrackBindingFlags flags) { }

}

