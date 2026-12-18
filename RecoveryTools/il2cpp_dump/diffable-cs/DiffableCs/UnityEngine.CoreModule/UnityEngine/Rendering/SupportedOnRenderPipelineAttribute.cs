namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
[Token(Token = "0x2000303")]
public class SupportedOnRenderPipelineAttribute : Attribute
{
	[CompilerGenerated]
	[Token(Token = "0x2000305")]
	private sealed class <>c
	{
		[Token(Token = "0x40008B3")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40008B4")]
		public static Func<Type, String> <>9__6_0; //Field offset: 0x8

		[Address(RVA = "0x1A60BE4", Offset = "0x1A60BE4", Length = "0x5C")]
		[Token(Token = "0x6001147")]
		private static <>c() { }

		[Address(RVA = "0x1A60C40", Offset = "0x1A60C40", Length = "0x8")]
		[Token(Token = "0x6001148")]
		public <>c() { }

		[Address(RVA = "0x1A60C68", Offset = "0x1A60C68", Length = "0xD0")]
		[Token(Token = "0x600114A")]
		internal Type[] <.cctor>b__12_0() { }

		[Address(RVA = "0x1A60C48", Offset = "0x1A60C48", Length = "0x20")]
		[Token(Token = "0x6001149")]
		internal string <.ctor>b__6_0(Type t) { }

	}

	[Token(Token = "0x2000304")]
	internal enum SupportedMode
	{
		Unsupported = 0,
		Supported = 1,
		SupportedByBaseClass = 2,
	}

	[Token(Token = "0x40008AD")]
	private static readonly Lazy<Type[]> k_DefaultRenderPipelineAsset; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008AE")]
	private readonly Type[] <renderPipelineTypes>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700028E")]
	public Type[] renderPipelineTypes
	{
		[Address(RVA = "0x1A605A0", Offset = "0x1A605A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001141")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A60AD8", Offset = "0x1A60AD8", Length = "0x10C")]
	[Token(Token = "0x6001146")]
	private static SupportedOnRenderPipelineAttribute() { }

	[Address(RVA = "0x1A605A8", Offset = "0x1A605A8", Length = "0x2F4")]
	[Token(Token = "0x6001142")]
	public SupportedOnRenderPipelineAttribute(Type[] renderPipeline) { }

	[Address(RVA = "0x1A605A0", Offset = "0x1A605A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001141")]
	public Type[] get_renderPipelineTypes() { }

	[Address(RVA = "0x1A6089C", Offset = "0x1A6089C", Length = "0x68")]
	[Token(Token = "0x6001143")]
	public SupportedMode GetSupportedMode(Type renderPipelineAssetType) { }

	[Address(RVA = "0x1A60904", Offset = "0x1A60904", Length = "0x160")]
	[Token(Token = "0x6001144")]
	internal static SupportedMode GetSupportedMode(Type[] renderPipelineTypes, Type renderPipelineAssetType) { }

	[Address(RVA = "0x1A60A64", Offset = "0x1A60A64", Length = "0x74")]
	[Token(Token = "0x6001145")]
	public static bool IsTypeSupportedOnRenderPipeline(Type type, Type renderPipelineAssetType) { }

}

