namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000063")]
public class PostProcessEffectSettings : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x2000064")]
	private sealed class <>c
	{
		[Token(Token = "0x4000192")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000193")]
		public static Func<FieldInfo, Boolean> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x4000194")]
		public static Func<FieldInfo, Int32> <>9__3_1; //Field offset: 0x10

		[Address(RVA = "0x17C3408", Offset = "0x17C3408", Length = "0x5C")]
		[Token(Token = "0x600011E")]
		private static <>c() { }

		[Address(RVA = "0x17C3464", Offset = "0x17C3464", Length = "0x8")]
		[Token(Token = "0x600011F")]
		public <>c() { }

		[Address(RVA = "0x17C346C", Offset = "0x17C346C", Length = "0xA4")]
		[Token(Token = "0x6000120")]
		internal bool <OnEnable>b__3_0(FieldInfo t) { }

		[Address(RVA = "0x17C3510", Offset = "0x17C3510", Length = "0x24")]
		[Token(Token = "0x6000121")]
		internal int <OnEnable>b__3_1(FieldInfo t) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400018F")]
	public bool active; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000190")]
	public BoolParameter enabled; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000191")]
	internal ReadOnlyCollection<ParameterOverride> parameters; //Field offset: 0x28

	[Address(RVA = "0x17C3300", Offset = "0x17C3300", Length = "0x70")]
	[Token(Token = "0x600011C")]
	public PostProcessEffectSettings() { }

	[Address(RVA = "0x17C3370", Offset = "0x17C3370", Length = "0x98")]
	[CompilerGenerated]
	[Token(Token = "0x600011D")]
	private ParameterOverride <OnEnable>b__3_2(FieldInfo t) { }

	[Address(RVA = "0x17C3088", Offset = "0x17C3088", Length = "0x278")]
	[Token(Token = "0x600011B")]
	public int GetHash() { }

	[Address(RVA = "0x17C3070", Offset = "0x17C3070", Length = "0x18")]
	[Token(Token = "0x600011A")]
	public override bool IsEnabledAndSupported(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C2BAC", Offset = "0x17C2BAC", Length = "0x24C")]
	[Token(Token = "0x6000118")]
	private void OnDisable() { }

	[Address(RVA = "0x17C26E4", Offset = "0x17C26E4", Length = "0x4C8")]
	[Token(Token = "0x6000117")]
	private void OnEnable() { }

	[Address(RVA = "0x17C2DF8", Offset = "0x17C2DF8", Length = "0x278")]
	[Token(Token = "0x6000119")]
	public void SetAllOverridesTo(bool state, bool excludeEnabled = true) { }

}

