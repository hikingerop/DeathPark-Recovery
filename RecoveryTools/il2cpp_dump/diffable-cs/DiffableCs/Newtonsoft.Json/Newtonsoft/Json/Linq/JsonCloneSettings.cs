namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20000EB")]
public class JsonCloneSettings
{
	[Nullable(1)]
	[Token(Token = "0x400034E")]
	internal static readonly JsonCloneSettings SkipCopyAnnotations; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400034F")]
	private bool <CopyAnnotations>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700013A")]
	public bool CopyAnnotations
	{
		[Address(RVA = "0x137BB18", Offset = "0x137BB18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000717")]
		 get { } //Length: 8
		[Address(RVA = "0x137BB20", Offset = "0x137BB20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000718")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x137BB28", Offset = "0x137BB28", Length = "0x60")]
	[Token(Token = "0x6000719")]
	private static JsonCloneSettings() { }

	[Address(RVA = "0x137BAF8", Offset = "0x137BAF8", Length = "0x20")]
	[Token(Token = "0x6000716")]
	public JsonCloneSettings() { }

	[Address(RVA = "0x137BB18", Offset = "0x137BB18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000717")]
	public bool get_CopyAnnotations() { }

	[Address(RVA = "0x137BB20", Offset = "0x137BB20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000718")]
	public void set_CopyAnnotations(bool value) { }

}

