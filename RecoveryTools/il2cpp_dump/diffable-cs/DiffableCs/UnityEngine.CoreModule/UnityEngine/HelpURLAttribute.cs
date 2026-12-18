namespace UnityEngine;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
[Token(Token = "0x200015A")]
[UsedByNativeCode]
public class HelpURLAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000594")]
	internal readonly string m_Url; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000595")]
	internal readonly bool m_Dispatcher; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000596")]
	internal readonly string m_DispatchingFieldName; //Field offset: 0x20

	[Token(Token = "0x170001A2")]
	public override string URL
	{
		[Address(RVA = "0x1A2C95C", Offset = "0x1A2C95C", Length = "0x8")]
		[Token(Token = "0x60009BE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A2C8F4", Offset = "0x1A2C8F4", Length = "0x68")]
	[Token(Token = "0x60009BD")]
	public HelpURLAttribute(string url) { }

	[Address(RVA = "0x1A2C95C", Offset = "0x1A2C95C", Length = "0x8")]
	[Token(Token = "0x60009BE")]
	public override string get_URL() { }

}

