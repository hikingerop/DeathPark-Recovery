namespace UnityEngine.Rendering.PostProcessing;

[AttributeUsage(AttributeTargets::Field (256), AllowMultiple = False)]
[Token(Token = "0x2000005")]
public sealed class MaxAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000007")]
	public readonly float max; //Field offset: 0x10

	[Address(RVA = "0x17AC774", Offset = "0x17AC774", Length = "0x28")]
	[Token(Token = "0x6000004")]
	public MaxAttribute(float max) { }

}

