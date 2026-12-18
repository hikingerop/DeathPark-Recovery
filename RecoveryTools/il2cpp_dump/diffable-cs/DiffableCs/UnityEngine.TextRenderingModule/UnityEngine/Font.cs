namespace UnityEngine;

[NativeClass("TextRendering::Font")]
[NativeHeader("Modules/TextRendering/Public/Font.h")]
[NativeHeader("Modules/TextRendering/Public/FontImpl.h")]
[StaticAccessor("TextRenderingPrivate", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200000F")]
public sealed class Font : object
{
	[Token(Token = "0x2000010")]
	internal sealed class FontTextureRebuildCallback : MulticastDelegate
	{

		[Address(RVA = "0x1B0B1AC", Offset = "0x1B0B1AC", Length = "0x88")]
		[Token(Token = "0x6000042")]
		public FontTextureRebuildCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1B0B234", Offset = "0x1B0B234", Length = "0x9C")]
		[Token(Token = "0x6000043")]
		public override void Invoke() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400004C")]
	private static Action<Font> textureRebuilt; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004D")]
	private FontTextureRebuildCallback m_FontTextureRebuildCallback; //Field offset: 0x18

	[Token(Token = "0x14000001")]
	public static event Action<Font> textureRebuilt
	{
		[Address(RVA = "0x1B0AABC", Offset = "0x1B0AABC", Length = "0xCC")]
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		 add { } //Length: 204
		[Address(RVA = "0x1B0AB88", Offset = "0x1B0AB88", Length = "0xCC")]
		[CompilerGenerated]
		[Token(Token = "0x6000033")]
		 remove { } //Length: 204
	}

	[Token(Token = "0x1700000B")]
	public bool dynamic
	{
		[Address(RVA = "0x1B095D4", Offset = "0x1B095D4", Length = "0x78")]
		[Token(Token = "0x6000035")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000C")]
	public int fontSize
	{
		[Address(RVA = "0x1B0AD60", Offset = "0x1B0AD60", Length = "0x78")]
		[Token(Token = "0x6000036")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000A")]
	public Material material
	{
		[Address(RVA = "0x1B0AC54", Offset = "0x1B0AC54", Length = "0x94")]
		[Token(Token = "0x6000034")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1B0AE14", Offset = "0x1B0AE14", Length = "0x64")]
	[Token(Token = "0x6000037")]
	public Font() { }

	[Address(RVA = "0x1B0AABC", Offset = "0x1B0AABC", Length = "0xCC")]
	[CompilerGenerated]
	[Token(Token = "0x6000032")]
	public static void add_textureRebuilt(Action<Font> value) { }

	[Address(RVA = "0x1B095D4", Offset = "0x1B095D4", Length = "0x78")]
	[Token(Token = "0x6000035")]
	public bool get_dynamic() { }

	[Address(RVA = "0x1B0AD24", Offset = "0x1B0AD24", Length = "0x3C")]
	[Token(Token = "0x600003E")]
	private static bool get_dynamic_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1B0AD60", Offset = "0x1B0AD60", Length = "0x78")]
	[Token(Token = "0x6000036")]
	public int get_fontSize() { }

	[Address(RVA = "0x1B0ADD8", Offset = "0x1B0ADD8", Length = "0x3C")]
	[Token(Token = "0x600003F")]
	private static int get_fontSize_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1B0AC54", Offset = "0x1B0AC54", Length = "0x94")]
	[Token(Token = "0x6000034")]
	public Material get_material() { }

	[Address(RVA = "0x1B0ACE8", Offset = "0x1B0ACE8", Length = "0x3C")]
	[Token(Token = "0x600003D")]
	private static IntPtr get_material_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1B0B140", Offset = "0x1B0B140", Length = "0x28")]
	[Token(Token = "0x600003B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static String[] GetOSFallbacks() { }

	[Address(RVA = "0x1B0B074", Offset = "0x1B0B074", Length = "0x8")]
	[Token(Token = "0x6000039")]
	public bool HasCharacter(char c) { }

	[Address(RVA = "0x1B0B07C", Offset = "0x1B0B07C", Length = "0x80")]
	[Token(Token = "0x600003A")]
	private bool HasCharacter(int c) { }

	[Address(RVA = "0x1B0B0FC", Offset = "0x1B0B0FC", Length = "0x44")]
	[Token(Token = "0x6000040")]
	private static bool HasCharacter_Injected(IntPtr _unity_self, int c) { }

	[Address(RVA = "0x1B0AE78", Offset = "0x1B0AE78", Length = "0x170")]
	[Token(Token = "0x600003C")]
	private static void Internal_CreateFont(Font self, string name) { }

	[Address(RVA = "0x1B0B168", Offset = "0x1B0B168", Length = "0x44")]
	[Token(Token = "0x6000041")]
	private static void Internal_CreateFont_Injected(Font self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1B0AFE8", Offset = "0x1B0AFE8", Length = "0x8C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000038")]
	internal static void InvokeTextureRebuilt_Internal(Font font) { }

	[Address(RVA = "0x1B0AB88", Offset = "0x1B0AB88", Length = "0xCC")]
	[CompilerGenerated]
	[Token(Token = "0x6000033")]
	public static void remove_textureRebuilt(Action<Font> value) { }

}

