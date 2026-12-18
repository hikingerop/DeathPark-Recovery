namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
[Token(Token = "0x20004A0")]
public sealed class AssemblyDelaySignAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001249")]
	private readonly bool <DelaySign>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x11E3710", Offset = "0x11E3710", Length = "0x28")]
	[Token(Token = "0x600212F")]
	public AssemblyDelaySignAttribute(bool delaySign) { }

}

