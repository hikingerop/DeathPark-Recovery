namespace UnityEngine.UIElements;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x20004EC")]
internal class EventCategoryAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001032")]
	internal EventCategory category; //Field offset: 0x10

	[Address(RVA = "0x1BBB7FC", Offset = "0x1BBB7FC", Length = "0x28")]
	[Token(Token = "0x600239B")]
	public EventCategoryAttribute(EventCategory category) { }

}

