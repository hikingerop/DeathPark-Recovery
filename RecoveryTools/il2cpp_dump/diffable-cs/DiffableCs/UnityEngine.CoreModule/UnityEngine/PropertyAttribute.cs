namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[Token(Token = "0x2000138")]
[UsedByNativeCode]
public abstract class PropertyAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000565")]
	private readonly bool <applyToCollection>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x1A2A250", Offset = "0x1A2A250", Length = "0x1C")]
	[Token(Token = "0x600094C")]
	protected PropertyAttribute() { }

	[Address(RVA = "0x1A2A26C", Offset = "0x1A2A26C", Length = "0x28")]
	[Token(Token = "0x600094D")]
	protected PropertyAttribute(bool applyToCollection) { }

}

