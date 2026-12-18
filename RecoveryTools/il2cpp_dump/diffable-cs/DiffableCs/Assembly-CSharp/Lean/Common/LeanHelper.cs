namespace Lean.Common;

[Token(Token = "0x20002A1")]
public static class LeanHelper
{
	[Token(Token = "0x4000ADC")]
	public const string HelpUrlPrefix = "http://carloswilkes.github.io/Documentation/"; //Field offset: 0x0
	[Token(Token = "0x4000ADD")]
	public const string ComponentPathPrefix = "Lean/"; //Field offset: 0x0

	[Address(RVA = "0xE9A39C", Offset = "0xE9A39C", Length = "0x2C")]
	[Token(Token = "0x6000E76")]
	public static float DampenFactor(float dampening, float elapsed) { }

	[Address(RVA = "0xF2D9C4", Offset = "0xF2D9C4", Length = "0x84")]
	[Token(Token = "0x6000E77")]
	public static T Destroy(T o) { }

}

