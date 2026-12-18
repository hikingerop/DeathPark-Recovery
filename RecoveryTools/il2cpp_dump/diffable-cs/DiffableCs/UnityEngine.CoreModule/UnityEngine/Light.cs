namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
[NativeHeader("Runtime/Camera/Light.h")]
[RequireComponent(typeof(Transform))]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x20000DC")]
public sealed class Light : Behaviour
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000271")]
	private LightShape <shape>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000272")]
	private int m_BakedIndex; //Field offset: 0x1C

	[Token(Token = "0x170000FA")]
	public Vector2 areaSize
	{
		[Address(RVA = "0x1A0DA90", Offset = "0x1A0DA90", Length = "0x88")]
		[Token(Token = "0x6000511")]
		 get { } //Length: 136
	}

	[Token(Token = "0x170000F6")]
	public LightBakingOutput bakingOutput
	{
		[Address(RVA = "0x1A0D6AC", Offset = "0x1A0D6AC", Length = "0xA4")]
		[Token(Token = "0x600050C")]
		 get { } //Length: 164
	}

	[Token(Token = "0x170000F1")]
	public float bounceIntensity
	{
		[Address(RVA = "0x1A0D254", Offset = "0x1A0D254", Length = "0x78")]
		[Token(Token = "0x6000506")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000ED")]
	public Color color
	{
		[Address(RVA = "0x1A0CDB8", Offset = "0x1A0CDB8", Length = "0x94")]
		[Token(Token = "0x6000500")]
		 get { } //Length: 148
		[Address(RVA = "0x1A0CE90", Offset = "0x1A0CE90", Length = "0x90")]
		[Token(Token = "0x6000501")]
		 set { } //Length: 144
	}

	[Token(Token = "0x170000EE")]
	public float colorTemperature
	{
		[Address(RVA = "0x1A0CF64", Offset = "0x1A0CF64", Length = "0x78")]
		[Token(Token = "0x6000502")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000F9")]
	public Texture cookie
	{
		[Address(RVA = "0x1A0D9C0", Offset = "0x1A0D9C0", Length = "0x94")]
		[Token(Token = "0x6000510")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170000F8")]
	public float cookieSize
	{
		[Address(RVA = "0x1A0D90C", Offset = "0x1A0D90C", Length = "0x78")]
		[Token(Token = "0x600050F")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000F5")]
	public float dilatedRange
	{
		[Address(RVA = "0x1A0D5F8", Offset = "0x1A0D5F8", Length = "0x78")]
		[Token(Token = "0x600050B")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000F3")]
	public bool enableSpotReflector
	{
		[Address(RVA = "0x1A0D3BC", Offset = "0x1A0D3BC", Length = "0x78")]
		[Token(Token = "0x6000508")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000F0")]
	public float intensity
	{
		[Address(RVA = "0x1A0D0CC", Offset = "0x1A0D0CC", Length = "0x78")]
		[Token(Token = "0x6000504")]
		 get { } //Length: 120
		[Address(RVA = "0x1A0D180", Offset = "0x1A0D180", Length = "0x88")]
		[Token(Token = "0x6000505")]
		 set { } //Length: 136
	}

	[Token(Token = "0x170000F2")]
	public float luxAtDistance
	{
		[Address(RVA = "0x1A0D308", Offset = "0x1A0D308", Length = "0x78")]
		[Token(Token = "0x6000507")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000F4")]
	public float range
	{
		[Address(RVA = "0x1A0D470", Offset = "0x1A0D470", Length = "0x78")]
		[Token(Token = "0x6000509")]
		 get { } //Length: 120
		[Address(RVA = "0x1A0D524", Offset = "0x1A0D524", Length = "0x88")]
		[Token(Token = "0x600050A")]
		 set { } //Length: 136
	}

	[Token(Token = "0x170000F7")]
	public LightShadows shadows
	{
		[Address(RVA = "0x1A0D794", Offset = "0x1A0D794", Length = "0x78")]
		[NativeMethod("GetShadowType")]
		[Token(Token = "0x600050D")]
		 get { } //Length: 120
		[Address(RVA = "0x1A0D848", Offset = "0x1A0D848", Length = "0x80")]
		[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = True, ThrowsException = True)]
		[Token(Token = "0x600050E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170000EC")]
	public float spotAngle
	{
		[Address(RVA = "0x1A0CD04", Offset = "0x1A0CD04", Length = "0x78")]
		[Token(Token = "0x60004FF")]
		 get { } //Length: 120
	}

	[NativeProperty("LightType")]
	[Token(Token = "0x170000EB")]
	public LightType type
	{
		[Address(RVA = "0x1A0CC50", Offset = "0x1A0CC50", Length = "0x78")]
		[Token(Token = "0x60004FE")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000EF")]
	public bool useColorTemperature
	{
		[Address(RVA = "0x1A0D018", Offset = "0x1A0D018", Length = "0x78")]
		[Token(Token = "0x6000503")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A0DB5C", Offset = "0x1A0DB5C", Length = "0x8")]
	[Token(Token = "0x6000512")]
	public Light() { }

	[Address(RVA = "0x1A0DA90", Offset = "0x1A0DA90", Length = "0x88")]
	[Token(Token = "0x6000511")]
	public Vector2 get_areaSize() { }

	[Address(RVA = "0x1A0DB18", Offset = "0x1A0DB18", Length = "0x44")]
	[Token(Token = "0x6000526")]
	private static void get_areaSize_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A0D6AC", Offset = "0x1A0D6AC", Length = "0xA4")]
	[Token(Token = "0x600050C")]
	public LightBakingOutput get_bakingOutput() { }

	[Address(RVA = "0x1A0D750", Offset = "0x1A0D750", Length = "0x44")]
	[Token(Token = "0x6000521")]
	private static void get_bakingOutput_Injected(IntPtr _unity_self, out LightBakingOutput ret) { }

	[Address(RVA = "0x1A0D254", Offset = "0x1A0D254", Length = "0x78")]
	[Token(Token = "0x6000506")]
	public float get_bounceIntensity() { }

	[Address(RVA = "0x1A0D2CC", Offset = "0x1A0D2CC", Length = "0x3C")]
	[Token(Token = "0x600051B")]
	private static float get_bounceIntensity_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0CDB8", Offset = "0x1A0CDB8", Length = "0x94")]
	[Token(Token = "0x6000500")]
	public Color get_color() { }

	[Address(RVA = "0x1A0CE4C", Offset = "0x1A0CE4C", Length = "0x44")]
	[Token(Token = "0x6000515")]
	private static void get_color_Injected(IntPtr _unity_self, out Color ret) { }

	[Address(RVA = "0x1A0CF64", Offset = "0x1A0CF64", Length = "0x78")]
	[Token(Token = "0x6000502")]
	public float get_colorTemperature() { }

	[Address(RVA = "0x1A0CFDC", Offset = "0x1A0CFDC", Length = "0x3C")]
	[Token(Token = "0x6000517")]
	private static float get_colorTemperature_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D9C0", Offset = "0x1A0D9C0", Length = "0x94")]
	[Token(Token = "0x6000510")]
	public Texture get_cookie() { }

	[Address(RVA = "0x1A0DA54", Offset = "0x1A0DA54", Length = "0x3C")]
	[Token(Token = "0x6000525")]
	private static IntPtr get_cookie_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D90C", Offset = "0x1A0D90C", Length = "0x78")]
	[Token(Token = "0x600050F")]
	public float get_cookieSize() { }

	[Address(RVA = "0x1A0D984", Offset = "0x1A0D984", Length = "0x3C")]
	[Token(Token = "0x6000524")]
	private static float get_cookieSize_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D5F8", Offset = "0x1A0D5F8", Length = "0x78")]
	[Token(Token = "0x600050B")]
	public float get_dilatedRange() { }

	[Address(RVA = "0x1A0D670", Offset = "0x1A0D670", Length = "0x3C")]
	[Token(Token = "0x6000520")]
	private static float get_dilatedRange_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D3BC", Offset = "0x1A0D3BC", Length = "0x78")]
	[Token(Token = "0x6000508")]
	public bool get_enableSpotReflector() { }

	[Address(RVA = "0x1A0D434", Offset = "0x1A0D434", Length = "0x3C")]
	[Token(Token = "0x600051D")]
	private static bool get_enableSpotReflector_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D0CC", Offset = "0x1A0D0CC", Length = "0x78")]
	[Token(Token = "0x6000504")]
	public float get_intensity() { }

	[Address(RVA = "0x1A0D144", Offset = "0x1A0D144", Length = "0x3C")]
	[Token(Token = "0x6000519")]
	private static float get_intensity_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D308", Offset = "0x1A0D308", Length = "0x78")]
	[Token(Token = "0x6000507")]
	public float get_luxAtDistance() { }

	[Address(RVA = "0x1A0D380", Offset = "0x1A0D380", Length = "0x3C")]
	[Token(Token = "0x600051C")]
	private static float get_luxAtDistance_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D470", Offset = "0x1A0D470", Length = "0x78")]
	[Token(Token = "0x6000509")]
	public float get_range() { }

	[Address(RVA = "0x1A0D4E8", Offset = "0x1A0D4E8", Length = "0x3C")]
	[Token(Token = "0x600051E")]
	private static float get_range_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D794", Offset = "0x1A0D794", Length = "0x78")]
	[NativeMethod("GetShadowType")]
	[Token(Token = "0x600050D")]
	public LightShadows get_shadows() { }

	[Address(RVA = "0x1A0D80C", Offset = "0x1A0D80C", Length = "0x3C")]
	[Token(Token = "0x6000522")]
	private static LightShadows get_shadows_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0CD04", Offset = "0x1A0CD04", Length = "0x78")]
	[Token(Token = "0x60004FF")]
	public float get_spotAngle() { }

	[Address(RVA = "0x1A0CD7C", Offset = "0x1A0CD7C", Length = "0x3C")]
	[Token(Token = "0x6000514")]
	private static float get_spotAngle_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0CC50", Offset = "0x1A0CC50", Length = "0x78")]
	[Token(Token = "0x60004FE")]
	public LightType get_type() { }

	[Address(RVA = "0x1A0CCC8", Offset = "0x1A0CCC8", Length = "0x3C")]
	[Token(Token = "0x6000513")]
	private static LightType get_type_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0D018", Offset = "0x1A0D018", Length = "0x78")]
	[Token(Token = "0x6000503")]
	public bool get_useColorTemperature() { }

	[Address(RVA = "0x1A0D090", Offset = "0x1A0D090", Length = "0x3C")]
	[Token(Token = "0x6000518")]
	private static bool get_useColorTemperature_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0CE90", Offset = "0x1A0CE90", Length = "0x90")]
	[Token(Token = "0x6000501")]
	public void set_color(Color value) { }

	[Address(RVA = "0x1A0CF20", Offset = "0x1A0CF20", Length = "0x44")]
	[Token(Token = "0x6000516")]
	private static void set_color_Injected(IntPtr _unity_self, in Color value) { }

	[Address(RVA = "0x1A0D180", Offset = "0x1A0D180", Length = "0x88")]
	[Token(Token = "0x6000505")]
	public void set_intensity(float value) { }

	[Address(RVA = "0x1A0D208", Offset = "0x1A0D208", Length = "0x4C")]
	[Token(Token = "0x600051A")]
	private static void set_intensity_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1A0D524", Offset = "0x1A0D524", Length = "0x88")]
	[Token(Token = "0x600050A")]
	public void set_range(float value) { }

	[Address(RVA = "0x1A0D5AC", Offset = "0x1A0D5AC", Length = "0x4C")]
	[Token(Token = "0x600051F")]
	private static void set_range_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1A0D848", Offset = "0x1A0D848", Length = "0x80")]
	[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x600050E")]
	public void set_shadows(LightShadows value) { }

	[Address(RVA = "0x1A0D8C8", Offset = "0x1A0D8C8", Length = "0x44")]
	[Token(Token = "0x6000523")]
	private static void set_shadows_Injected(IntPtr _unity_self, LightShadows value) { }

}

