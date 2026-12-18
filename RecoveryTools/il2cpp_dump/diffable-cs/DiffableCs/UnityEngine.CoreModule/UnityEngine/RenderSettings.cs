namespace UnityEngine;

[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
[NativeHeader("Runtime/Camera/RenderSettings.h")]
[StaticAccessor("GetRenderSettings()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20000D1")]
public sealed class RenderSettings : object
{

	[Token(Token = "0x170000DB")]
	public static SphericalHarmonicsL2 ambientProbe
	{
		[Address(RVA = "0x1A073D8", Offset = "0x1A073D8", Length = "0x6C")]
		[NativeMethod("GetFinalAmbientProbe")]
		[Token(Token = "0x6000456")]
		 get { } //Length: 108
	}

	[NativeProperty("UseFog")]
	[Token(Token = "0x170000D5")]
	public static bool fog
	{
		[Address(RVA = "0x1A07100", Offset = "0x1A07100", Length = "0x28")]
		[Token(Token = "0x600044C")]
		 get { } //Length: 40
		[Address(RVA = "0x1A07128", Offset = "0x1A07128", Length = "0x3C")]
		[Token(Token = "0x600044D")]
		 set { } //Length: 60
	}

	[Token(Token = "0x170000D8")]
	public static Color fogColor
	{
		[Address(RVA = "0x1A07224", Offset = "0x1A07224", Length = "0x48")]
		[Token(Token = "0x6000452")]
		 get { } //Length: 72
		[Address(RVA = "0x1A072A8", Offset = "0x1A072A8", Length = "0x44")]
		[Token(Token = "0x6000453")]
		 set { } //Length: 68
	}

	[Token(Token = "0x170000D9")]
	public static float fogDensity
	{
		[Address(RVA = "0x1A07328", Offset = "0x1A07328", Length = "0x28")]
		[Token(Token = "0x6000454")]
		 get { } //Length: 40
	}

	[NativeProperty("LinearFogEnd")]
	[Token(Token = "0x170000D7")]
	public static float fogEndDistance
	{
		[Address(RVA = "0x1A071C4", Offset = "0x1A071C4", Length = "0x28")]
		[Token(Token = "0x6000450")]
		 get { } //Length: 40
		[Address(RVA = "0x1A071EC", Offset = "0x1A071EC", Length = "0x38")]
		[Token(Token = "0x6000451")]
		 set { } //Length: 56
	}

	[NativeProperty("LinearFogStart")]
	[Token(Token = "0x170000D6")]
	public static float fogStartDistance
	{
		[Address(RVA = "0x1A07164", Offset = "0x1A07164", Length = "0x28")]
		[Token(Token = "0x600044E")]
		 get { } //Length: 40
		[Address(RVA = "0x1A0718C", Offset = "0x1A0718C", Length = "0x38")]
		[Token(Token = "0x600044F")]
		 set { } //Length: 56
	}

	[NativeProperty("SkyboxMaterial")]
	[Token(Token = "0x170000DA")]
	public static Material skybox
	{
		[Address(RVA = "0x1A07350", Offset = "0x1A07350", Length = "0x60")]
		[Token(Token = "0x6000455")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x1A073D8", Offset = "0x1A073D8", Length = "0x6C")]
	[NativeMethod("GetFinalAmbientProbe")]
	[Token(Token = "0x6000456")]
	public static SphericalHarmonicsL2 get_ambientProbe() { }

	[Address(RVA = "0x1A07444", Offset = "0x1A07444", Length = "0x3C")]
	[Token(Token = "0x600045A")]
	private static void get_ambientProbe_Injected(out SphericalHarmonicsL2 ret) { }

	[Address(RVA = "0x1A07100", Offset = "0x1A07100", Length = "0x28")]
	[Token(Token = "0x600044C")]
	public static bool get_fog() { }

	[Address(RVA = "0x1A07224", Offset = "0x1A07224", Length = "0x48")]
	[Token(Token = "0x6000452")]
	public static Color get_fogColor() { }

	[Address(RVA = "0x1A0726C", Offset = "0x1A0726C", Length = "0x3C")]
	[Token(Token = "0x6000457")]
	private static void get_fogColor_Injected(out Color ret) { }

	[Address(RVA = "0x1A07328", Offset = "0x1A07328", Length = "0x28")]
	[Token(Token = "0x6000454")]
	public static float get_fogDensity() { }

	[Address(RVA = "0x1A071C4", Offset = "0x1A071C4", Length = "0x28")]
	[Token(Token = "0x6000450")]
	public static float get_fogEndDistance() { }

	[Address(RVA = "0x1A07164", Offset = "0x1A07164", Length = "0x28")]
	[Token(Token = "0x600044E")]
	public static float get_fogStartDistance() { }

	[Address(RVA = "0x1A07350", Offset = "0x1A07350", Length = "0x60")]
	[Token(Token = "0x6000455")]
	public static Material get_skybox() { }

	[Address(RVA = "0x1A073B0", Offset = "0x1A073B0", Length = "0x28")]
	[Token(Token = "0x6000459")]
	private static IntPtr get_skybox_Injected() { }

	[Address(RVA = "0x1A07128", Offset = "0x1A07128", Length = "0x3C")]
	[Token(Token = "0x600044D")]
	public static void set_fog(bool value) { }

	[Address(RVA = "0x1A072A8", Offset = "0x1A072A8", Length = "0x44")]
	[Token(Token = "0x6000453")]
	public static void set_fogColor(Color value) { }

	[Address(RVA = "0x1A072EC", Offset = "0x1A072EC", Length = "0x3C")]
	[Token(Token = "0x6000458")]
	private static void set_fogColor_Injected(in Color value) { }

	[Address(RVA = "0x1A071EC", Offset = "0x1A071EC", Length = "0x38")]
	[Token(Token = "0x6000451")]
	public static void set_fogEndDistance(float value) { }

	[Address(RVA = "0x1A0718C", Offset = "0x1A0718C", Length = "0x38")]
	[Token(Token = "0x600044F")]
	public static void set_fogStartDistance(float value) { }

}

