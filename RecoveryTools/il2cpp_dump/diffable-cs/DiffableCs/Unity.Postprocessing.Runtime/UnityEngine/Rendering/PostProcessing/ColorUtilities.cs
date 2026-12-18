namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200007A")]
public static class ColorUtilities
{
	[Token(Token = "0x4000230")]
	private const float logC_cut = 0.011361; //Field offset: 0x0
	[Token(Token = "0x4000231")]
	private const float logC_a = 5.555556; //Field offset: 0x0
	[Token(Token = "0x4000232")]
	private const float logC_b = 0.047996; //Field offset: 0x0
	[Token(Token = "0x4000233")]
	private const float logC_c = 0.244161; //Field offset: 0x0
	[Token(Token = "0x4000234")]
	private const float logC_d = 0.386036; //Field offset: 0x0
	[Token(Token = "0x4000235")]
	private const float logC_e = 5.301883; //Field offset: 0x0
	[Token(Token = "0x4000236")]
	private const float logC_f = 0.092819; //Field offset: 0x0

	[Address(RVA = "0x17CEFA4", Offset = "0x17CEFA4", Length = "0x90")]
	[Token(Token = "0x60001C4")]
	public static Vector3 CIExyToLMS(float x, float y) { }

	[Address(RVA = "0x17CF1F0", Offset = "0x17CF1F0", Length = "0x50")]
	[Token(Token = "0x60001C8")]
	public static Vector3 ColorToGain(Vector4 color) { }

	[Address(RVA = "0x17CF180", Offset = "0x17CF180", Length = "0x70")]
	[Token(Token = "0x60001C7")]
	public static Vector3 ColorToInverseGamma(Vector4 color) { }

	[Address(RVA = "0x17CF138", Offset = "0x17CF138", Length = "0x48")]
	[Token(Token = "0x60001C6")]
	public static Vector3 ColorToLift(Vector4 color) { }

	[Address(RVA = "0x17CF034", Offset = "0x17CF034", Length = "0x104")]
	[Token(Token = "0x60001C5")]
	public static Vector3 ComputeColorBalance(float temperature, float tint) { }

	[Address(RVA = "0x17CF2B0", Offset = "0x17CF2B0", Length = "0x6C")]
	[Token(Token = "0x60001CA")]
	public static float LinearToLogC(float x) { }

	[Address(RVA = "0x17CF240", Offset = "0x17CF240", Length = "0x70")]
	[Token(Token = "0x60001C9")]
	public static float LogCToLinear(float x) { }

	[Address(RVA = "0x17CEF78", Offset = "0x17CEF78", Length = "0x2C")]
	[Token(Token = "0x60001C3")]
	public static float StandardIlluminantY(float x) { }

	[Address(RVA = "0x17CF31C", Offset = "0x17CF31C", Length = "0x70")]
	[Token(Token = "0x60001CB")]
	public static uint ToHex(Color c) { }

	[Address(RVA = "0x17CF38C", Offset = "0x17CF38C", Length = "0x4C")]
	[Token(Token = "0x60001CC")]
	public static Color ToRGBA(uint hex) { }

}

