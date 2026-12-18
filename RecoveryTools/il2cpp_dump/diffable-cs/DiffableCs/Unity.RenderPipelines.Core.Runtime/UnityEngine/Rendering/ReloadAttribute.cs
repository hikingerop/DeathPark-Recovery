namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200005F")]
public sealed class ReloadAttribute : Attribute
{
	[Token(Token = "0x2000060")]
	internal enum Package
	{
		Builtin = 0,
		Root = 1,
		BuiltinExtra = 2,
	}


	[Address(RVA = "0x18E5D60", Offset = "0x18E5D60", Length = "0x8")]
	[Token(Token = "0x60004D8")]
	public ReloadAttribute(String[] paths, Package package = 1) { }

	[Address(RVA = "0x18E5D68", Offset = "0x18E5D68", Length = "0x7C")]
	[Token(Token = "0x60004D9")]
	public ReloadAttribute(string path, Package package = 1) { }

	[Address(RVA = "0x18E5DE4", Offset = "0x18E5DE4", Length = "0x8")]
	[Token(Token = "0x60004DA")]
	public ReloadAttribute(string pathFormat, int rangeMin, int rangeMax, Package package = 1) { }

}

