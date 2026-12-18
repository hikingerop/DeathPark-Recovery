namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Method (64), Inherited = False, AllowMultiple = False)]
[Token(Token = "0x200045E")]
public class StateMachineAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011B4")]
	private readonly Type <StateMachineType>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170003FF")]
	public Type StateMachineType
	{
		[Address(RVA = "0x11DA904", Offset = "0x11DA904", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002026")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA344", Offset = "0x11DA344", Length = "0x28")]
	[Token(Token = "0x6002025")]
	public StateMachineAttribute(Type stateMachineType) { }

	[Address(RVA = "0x11DA904", Offset = "0x11DA904", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002026")]
	public Type get_StateMachineType() { }

}

