namespace UnityEngine.U2D;

[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlasManager.h")]
[StaticAccessor("GetSpriteAtlasManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x200038F")]
public class SpriteAtlasManager
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000CA2")]
	private static Action<String, Action`1<SpriteAtlas>> atlasRequested; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000CA3")]
	private static Action<SpriteAtlas> atlasRegistered; //Field offset: 0x8

	[Token(Token = "0x14000008")]
	public static event Action<SpriteAtlas> atlasRegistered
	{
		[Address(RVA = "0x1A70B54", Offset = "0x1A70B54", Length = "0xD0")]
		[CompilerGenerated]
		[Token(Token = "0x6001316")]
		 add { } //Length: 208
		[Address(RVA = "0x1A70C24", Offset = "0x1A70C24", Length = "0xD0")]
		[CompilerGenerated]
		[Token(Token = "0x6001317")]
		 remove { } //Length: 208
	}

	[Address(RVA = "0x1A70B54", Offset = "0x1A70B54", Length = "0xD0")]
	[CompilerGenerated]
	[Token(Token = "0x6001316")]
	public static void add_atlasRegistered(Action<SpriteAtlas> value) { }

	[Address(RVA = "0x1A70CF4", Offset = "0x1A70CF4", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001318")]
	private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas) { }

	[Address(RVA = "0x1A70D60", Offset = "0x1A70D60", Length = "0x7C")]
	[Token(Token = "0x6001319")]
	internal static void Register(SpriteAtlas spriteAtlas) { }

	[Address(RVA = "0x1A70DDC", Offset = "0x1A70DDC", Length = "0x3C")]
	[Token(Token = "0x600131A")]
	private static void Register_Injected(IntPtr spriteAtlas) { }

	[Address(RVA = "0x1A70C24", Offset = "0x1A70C24", Length = "0xD0")]
	[CompilerGenerated]
	[Token(Token = "0x6001317")]
	public static void remove_atlasRegistered(Action<SpriteAtlas> value) { }

	[Address(RVA = "0x1A70AA0", Offset = "0x1A70AA0", Length = "0xB4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001315")]
	private static bool RequestAtlas(string tag) { }

}

