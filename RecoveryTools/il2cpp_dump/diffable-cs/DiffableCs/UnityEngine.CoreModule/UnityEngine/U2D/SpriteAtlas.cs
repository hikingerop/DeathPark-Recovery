namespace UnityEngine.U2D;

[NativeHeader("Runtime/Graphics/SpriteFrame.h")]
[NativeType(Header = "Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
[Token(Token = "0x2000390")]
public class SpriteAtlas : object
{

	[Address(RVA = "0x1A70E18", Offset = "0x1A70E18", Length = "0xE4")]
	[Token(Token = "0x600131B")]
	public bool CanBindTo(Sprite sprite) { }

	[Address(RVA = "0x1A70EFC", Offset = "0x1A70EFC", Length = "0x23C")]
	[Token(Token = "0x600131C")]
	private static bool CanBindTo_Injected(IntPtr _unity_self, IntPtr sprite) { }

}

