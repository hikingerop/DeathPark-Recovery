namespace MoreMountains.NiceVibrations;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x2000012")]
public class MMNVInspectorButtonAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400003E")]
	public readonly string MethodName; //Field offset: 0x18

	[Address(RVA = "0x11251CC", Offset = "0x11251CC", Length = "0x28")]
	[Token(Token = "0x6000023")]
	public MMNVInspectorButtonAttribute(string MethodName) { }

}

