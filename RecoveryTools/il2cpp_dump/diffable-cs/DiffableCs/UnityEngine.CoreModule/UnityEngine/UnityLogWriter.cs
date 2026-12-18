namespace UnityEngine;

[NativeHeader("Runtime/Export/Logging/UnityLogWriter.bindings.h")]
[Token(Token = "0x200011D")]
internal class UnityLogWriter : TextWriter
{

	[Token(Token = "0x17000156")]
	public virtual Encoding Encoding
	{
		[Address(RVA = "0x1A1E530", Offset = "0x1A1E530", Length = "0x8")]
		[Token(Token = "0x600077D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A1E4D8", Offset = "0x1A1E4D8", Length = "0x58")]
	[Token(Token = "0x6000781")]
	public UnityLogWriter() { }

	[Address(RVA = "0x1A1E530", Offset = "0x1A1E530", Length = "0x8")]
	[Token(Token = "0x600077D")]
	public virtual Encoding get_Encoding() { }

	[Address(RVA = "0x1A1E41C", Offset = "0x1A1E41C", Length = "0xBC")]
	[Token(Token = "0x600077C")]
	public static void Init() { }

	[Address(RVA = "0x1A1E538", Offset = "0x1A1E538", Length = "0x3C")]
	[Token(Token = "0x600077E")]
	public virtual void Write(char value) { }

	[Address(RVA = "0x1A1E574", Offset = "0x1A1E574", Length = "0x10")]
	[Token(Token = "0x600077F")]
	public virtual void Write(string s) { }

	[Address(RVA = "0x1A1E584", Offset = "0x1A1E584", Length = "0x18")]
	[Token(Token = "0x6000780")]
	public virtual void Write(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1A1E26C", Offset = "0x1A1E26C", Length = "0xC")]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x600077A")]
	public static void WriteStringToUnityLog(string s) { }

	[Address(RVA = "0x1A1E278", Offset = "0x1A1E278", Length = "0x168")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600077B")]
	private static void WriteStringToUnityLogImpl(string s) { }

	[Address(RVA = "0x1A1E3E0", Offset = "0x1A1E3E0", Length = "0x3C")]
	[Token(Token = "0x6000782")]
	private static void WriteStringToUnityLogImpl_Injected(ref ManagedSpanWrapper s) { }

}

