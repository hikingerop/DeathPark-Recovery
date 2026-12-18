namespace Unity.Properties;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200000B")]
public class DontCreatePropertyAttribute : Attribute
{

	[Address(RVA = "0x1AACFEC", Offset = "0x1AACFEC", Length = "0x8")]
	[Token(Token = "0x600001C")]
	public DontCreatePropertyAttribute() { }

}

