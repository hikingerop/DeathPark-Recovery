namespace UnityEngine.UIElements;

[AttributeUsage(AttributeTargets::Method (64), AllowMultiple = True)]
[Token(Token = "0x20004EB")]
public class EventInterestAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001030")]
	internal Type[] eventTypes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001031")]
	internal EventCategoryFlags categoryFlags; //Field offset: 0x18

	[Address(RVA = "0x1BBB778", Offset = "0x1BBB778", Length = "0x2C")]
	[Token(Token = "0x6002398")]
	public EventInterestAttribute(Type[] eventTypes) { }

	[Address(RVA = "0x1BBB7A4", Offset = "0x1BBB7A4", Length = "0x2C")]
	[Token(Token = "0x6002399")]
	public EventInterestAttribute(EventInterestOptions interests) { }

	[Address(RVA = "0x1BBB7D0", Offset = "0x1BBB7D0", Length = "0x2C")]
	[Token(Token = "0x600239A")]
	internal EventInterestAttribute(EventInterestOptionsInternal interests) { }

}

