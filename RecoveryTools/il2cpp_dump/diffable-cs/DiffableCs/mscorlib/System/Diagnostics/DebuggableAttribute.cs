namespace System.Diagnostics;

[AttributeUsage(3, AllowMultiple = False)]
[ComVisible(True)]
[Token(Token = "0x200055A")]
public sealed class DebuggableAttribute : Attribute
{
	[ComVisible(True)]
	[Flags]
	[Token(Token = "0x200055B")]
	internal enum DebuggingModes
	{
		None = 0,
		Default = 1,
		DisableOptimizations = 256,
		IgnoreSymbolStoreSequencePoints = 2,
		EnableEditAndContinue = 4,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016B3")]
	private DebuggingModes m_debuggingModes; //Field offset: 0x10

	[Address(RVA = "0x1242864", Offset = "0x1242864", Length = "0x28")]
	[Token(Token = "0x600280D")]
	public DebuggableAttribute(DebuggingModes modes) { }

}

