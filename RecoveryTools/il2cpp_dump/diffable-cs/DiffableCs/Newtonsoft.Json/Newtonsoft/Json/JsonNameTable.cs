namespace Newtonsoft.Json;

[Token(Token = "0x200001F")]
public abstract class JsonNameTable
{

	[Address(RVA = "0x131B734", Offset = "0x131B734", Length = "0x8")]
	[Token(Token = "0x6000039")]
	protected JsonNameTable() { }

	[NullableContext(1)]
	[Token(Token = "0x6000038")]
	public abstract string Get(Char[] key, int start, int length) { }

}

