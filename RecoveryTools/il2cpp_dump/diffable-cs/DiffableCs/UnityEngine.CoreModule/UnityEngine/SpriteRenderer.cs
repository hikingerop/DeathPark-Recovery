namespace UnityEngine;

[NativeType("Runtime/Graphics/Mesh/SpriteRenderer.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x200007B")]
public sealed class SpriteRenderer : Renderer
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000116")]
	private UnityEvent<SpriteRenderer> m_SpriteChangeEvent; //Field offset: 0x18

	[Token(Token = "0x17000028")]
	public Sprite sprite
	{
		[Address(RVA = "0x19F10E8", Offset = "0x19F10E8", Length = "0x94")]
		[Token(Token = "0x6000140")]
		 get { } //Length: 148
		[Address(RVA = "0x19F11B8", Offset = "0x19F11B8", Length = "0xB4")]
		[Token(Token = "0x6000141")]
		 set { } //Length: 180
	}

	[Address(RVA = "0x19F12B0", Offset = "0x19F12B0", Length = "0x8")]
	[Token(Token = "0x6000142")]
	public SpriteRenderer() { }

	[Address(RVA = "0x19F10E8", Offset = "0x19F10E8", Length = "0x94")]
	[Token(Token = "0x6000140")]
	public Sprite get_sprite() { }

	[Address(RVA = "0x19F117C", Offset = "0x19F117C", Length = "0x3C")]
	[Token(Token = "0x6000143")]
	private static IntPtr get_sprite_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F0EE4", Offset = "0x19F0EE4", Length = "0xF0")]
	[RequiredByNativeCode]
	[Token(Token = "0x600013F")]
	private void InvokeSpriteChanged() { }

	[Address(RVA = "0x19F11B8", Offset = "0x19F11B8", Length = "0xB4")]
	[Token(Token = "0x6000141")]
	public void set_sprite(Sprite value) { }

	[Address(RVA = "0x19F126C", Offset = "0x19F126C", Length = "0x44")]
	[Token(Token = "0x6000144")]
	private static void set_sprite_Injected(IntPtr _unity_self, IntPtr value) { }

}

