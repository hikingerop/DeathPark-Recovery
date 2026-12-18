namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200005B")]
public sealed class PostProcessBundle
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000161")]
	private PostProcessAttribute <attribute>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000162")]
	private PostProcessEffectSettings <settings>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000163")]
	private PostProcessEffectRenderer m_Renderer; //Field offset: 0x20

	[Token(Token = "0x17000004")]
	public private PostProcessAttribute attribute
	{
		[Address(RVA = "0x17C07F0", Offset = "0x17C07F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E6")]
		 get { } //Length: 8
		[Address(RVA = "0x17C07F8", Offset = "0x17C07F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E7")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	internal PostProcessEffectRenderer renderer
	{
		[Address(RVA = "0x17C0810", Offset = "0x17C0810", Length = "0xE8")]
		[Token(Token = "0x60000EA")]
		internal get { } //Length: 232
	}

	[Token(Token = "0x17000005")]
	public private PostProcessEffectSettings settings
	{
		[Address(RVA = "0x17C0800", Offset = "0x17C0800", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E8")]
		 get { } //Length: 8
		[Address(RVA = "0x17C0808", Offset = "0x17C0808", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E9")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17C08F8", Offset = "0x17C08F8", Length = "0xAC")]
	[Token(Token = "0x60000EB")]
	internal PostProcessBundle(PostProcessEffectSettings settings) { }

	[Address(RVA = "0xF4745C", Offset = "0xF4745C", Length = "0x80")]
	[Token(Token = "0x60000EF")]
	internal T CastRenderer() { }

	[Address(RVA = "0xF474DC", Offset = "0xF474DC", Length = "0x74")]
	[Token(Token = "0x60000EE")]
	internal T CastSettings() { }

	[Address(RVA = "0x17C07F0", Offset = "0x17C07F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E6")]
	public PostProcessAttribute get_attribute() { }

	[Address(RVA = "0x17C0810", Offset = "0x17C0810", Length = "0xE8")]
	[Token(Token = "0x60000EA")]
	internal PostProcessEffectRenderer get_renderer() { }

	[Address(RVA = "0x17C0800", Offset = "0x17C0800", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E8")]
	public PostProcessEffectSettings get_settings() { }

	[Address(RVA = "0x17C09A4", Offset = "0x17C09A4", Length = "0x6C")]
	[Token(Token = "0x60000EC")]
	internal void Release() { }

	[Address(RVA = "0x17C0A10", Offset = "0x17C0A10", Length = "0x18")]
	[Token(Token = "0x60000ED")]
	internal void ResetHistory() { }

	[Address(RVA = "0x17C07F8", Offset = "0x17C07F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E7")]
	private void set_attribute(PostProcessAttribute value) { }

	[Address(RVA = "0x17C0808", Offset = "0x17C0808", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E9")]
	private void set_settings(PostProcessEffectSettings value) { }

}

