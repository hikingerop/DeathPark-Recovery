namespace UnityEngine.Rendering.PostProcessing;

[AttributeUsage(AttributeTargets::Field (256), AllowMultiple = False)]
[Token(Token = "0x2000004")]
public sealed class DisplayNameAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	public readonly string displayName; //Field offset: 0x10

	[Address(RVA = "0x17AC74C", Offset = "0x17AC74C", Length = "0x28")]
	[Token(Token = "0x6000003")]
	public DisplayNameAttribute(string displayName) { }

}

