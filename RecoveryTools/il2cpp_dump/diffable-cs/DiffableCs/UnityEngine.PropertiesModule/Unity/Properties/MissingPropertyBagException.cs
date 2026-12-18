namespace Unity.Properties;

[Token(Token = "0x200000E")]
public class MissingPropertyBagException : Exception
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400001D")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x90

	[Address(RVA = "0x1AAD0D0", Offset = "0x1AAD0D0", Length = "0x80")]
	[Token(Token = "0x600001E")]
	public MissingPropertyBagException(Type type) { }

	[Address(RVA = "0x1AAD150", Offset = "0x1AAD150", Length = "0x84")]
	[Token(Token = "0x600001F")]
	private static string GetMessageForType(Type type) { }

}

