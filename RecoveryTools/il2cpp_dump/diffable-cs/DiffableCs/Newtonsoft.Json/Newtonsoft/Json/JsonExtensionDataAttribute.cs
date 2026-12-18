namespace Newtonsoft.Json;

[AttributeUsage(384, AllowMultiple = False)]
[Token(Token = "0x200001D")]
public class JsonExtensionDataAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003C")]
	private bool <WriteData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x400003D")]
	private bool <ReadData>k__BackingField; //Field offset: 0x11

	[Token(Token = "0x1700000E")]
	public bool ReadData
	{
		[Address(RVA = "0x131C920", Offset = "0x131C920", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000036")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public bool WriteData
	{
		[Address(RVA = "0x131C918", Offset = "0x131C918", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000035")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131C920", Offset = "0x131C920", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000036")]
	public bool get_ReadData() { }

	[Address(RVA = "0x131C918", Offset = "0x131C918", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000035")]
	public bool get_WriteData() { }

}

