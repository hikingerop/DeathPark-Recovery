namespace System.Text.RegularExpressions;

[Token(Token = "0x200009D")]
public class Group : Capture
{
	[Token(Token = "0x400026E")]
	internal static readonly Group s_emptyGroup; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400026F")]
	internal readonly Int32[] _caps; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000270")]
	internal int _capcount; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000271")]
	internal CaptureCollection _capcoll; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000272")]
	private readonly string <Name>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x17000094")]
	public bool Success
	{
		[Address(RVA = "0x16E5678", Offset = "0x16E5678", Length = "0x10")]
		[Token(Token = "0x60002D7")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x16E5688", Offset = "0x16E5688", Length = "0x100")]
	[Token(Token = "0x60002D8")]
	private static Group() { }

	[Address(RVA = "0x16E55DC", Offset = "0x16E55DC", Length = "0x9C")]
	[Token(Token = "0x60002D6")]
	internal Group(string text, Int32[] caps, int capcount, string name) { }

	[Address(RVA = "0x16E5788", Offset = "0x16E5788", Length = "0x38")]
	[Token(Token = "0x60002D9")]
	internal Group() { }

	[Address(RVA = "0x16E5678", Offset = "0x16E5678", Length = "0x10")]
	[Token(Token = "0x60002D7")]
	public bool get_Success() { }

}

