namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000062")]
public abstract class PostProcessEffectRenderer : PostProcessEffectRenderer
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018E")]
	private T <settings>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700000A")]
	public internal T settings
	{
		[Address(RVA = "0x1033184", Offset = "0x1033184", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000113")]
		 get { } //Length: 8
		[Address(RVA = "0x103318C", Offset = "0x103318C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000114")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x10331FC", Offset = "0x10331FC", Length = "0x8")]
	[Token(Token = "0x6000116")]
	protected PostProcessEffectRenderer`1() { }

	[Address(RVA = "0x1033184", Offset = "0x1033184", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000113")]
	public T get_settings() { }

	[Address(RVA = "0x103318C", Offset = "0x103318C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000114")]
	internal void set_settings(T value) { }

	[Address(RVA = "0x1033194", Offset = "0x1033194", Length = "0x68")]
	[Token(Token = "0x6000115")]
	internal virtual void SetSettings(PostProcessEffectSettings settings) { }

}

