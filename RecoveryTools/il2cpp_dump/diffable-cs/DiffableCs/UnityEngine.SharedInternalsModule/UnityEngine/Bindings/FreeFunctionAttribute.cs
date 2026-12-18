namespace UnityEngine.Bindings;

[AttributeUsage(AttributeTargets::Method (64))]
[Token(Token = "0x2000015")]
[VisibleToOtherModules]
internal class FreeFunctionAttribute : NativeMethodAttribute
{

	[Address(RVA = "0x1AC416C", Offset = "0x1AC416C", Length = "0x20")]
	[Token(Token = "0x600002B")]
	public FreeFunctionAttribute() { }

	[Address(RVA = "0x1AC418C", Offset = "0x1AC418C", Length = "0x1C")]
	[Token(Token = "0x600002C")]
	public FreeFunctionAttribute(string name) { }

	[Address(RVA = "0x1AC41A8", Offset = "0x1AC41A8", Length = "0x2C")]
	[Token(Token = "0x600002D")]
	public FreeFunctionAttribute(string name, bool isThreadSafe) { }

}

