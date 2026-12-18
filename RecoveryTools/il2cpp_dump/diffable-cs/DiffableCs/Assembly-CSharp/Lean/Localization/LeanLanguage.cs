namespace Lean.Localization;

[Token(Token = "0x2000291")]
public class LeanLanguage
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000A9D")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000A9E")]
	private List<String> cultures; //Field offset: 0x18

	[Token(Token = "0x170002A8")]
	public List<String> Cultures
	{
		[Address(RVA = "0xE95384", Offset = "0xE95384", Length = "0x78")]
		[Token(Token = "0x6000E14")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170002A7")]
	public string Name
	{
		[Address(RVA = "0xE9537C", Offset = "0xE9537C", Length = "0x8")]
		[Token(Token = "0x6000E13")]
		 get { } //Length: 8
		[Address(RVA = "0xE95374", Offset = "0xE95374", Length = "0x8")]
		[Token(Token = "0x6000E12")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE953FC", Offset = "0xE953FC", Length = "0x8")]
	[Token(Token = "0x6000E15")]
	public LeanLanguage() { }

	[Address(RVA = "0xE95384", Offset = "0xE95384", Length = "0x78")]
	[Token(Token = "0x6000E14")]
	public List<String> get_Cultures() { }

	[Address(RVA = "0xE9537C", Offset = "0xE9537C", Length = "0x8")]
	[Token(Token = "0x6000E13")]
	public string get_Name() { }

	[Address(RVA = "0xE95374", Offset = "0xE95374", Length = "0x8")]
	[Token(Token = "0x6000E12")]
	public void set_Name(string value) { }

}

