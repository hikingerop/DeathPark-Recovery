namespace UnityEngine.Rendering;

[Token(Token = "0x200001D")]
public class BaseCommandBuffer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009A")]
	protected private CommandBuffer m_WrappedCommandBuffer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009B")]
	internal RenderGraphPass m_ExecutingPass; //Field offset: 0x18

	[Token(Token = "0x17000027")]
	public string name
	{
		[Address(RVA = "0x18DCAEC", Offset = "0x18DCAEC", Length = "0x18")]
		[Token(Token = "0x60000BC")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000028")]
	public int sizeInBytes
	{
		[Address(RVA = "0x18DCB04", Offset = "0x18DCB04", Length = "0x18")]
		[Token(Token = "0x60000BD")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x18DCA8C", Offset = "0x18DCA8C", Length = "0x60")]
	[Token(Token = "0x60000BB")]
	internal BaseCommandBuffer(CommandBuffer wrapped, RenderGraphPass executingPass, bool isAsync) { }

	[Address(RVA = "0x18DCAEC", Offset = "0x18DCAEC", Length = "0x18")]
	[Token(Token = "0x60000BC")]
	public string get_name() { }

	[Address(RVA = "0x18DCB04", Offset = "0x18DCB04", Length = "0x18")]
	[Token(Token = "0x60000BD")]
	public int get_sizeInBytes() { }

	[Address(RVA = "0x18DCB1C", Offset = "0x18DCB1C", Length = "0x88")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60000BE")]
	protected private void ThrowIfGlobalStateNotAllowed() { }

	[Address(RVA = "0x18DCBA4", Offset = "0x18DCBA4", Length = "0x94")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60000BF")]
	protected private void ThrowIfRasterNotAllowed() { }

	[Address(RVA = "0x18DCC38", Offset = "0x18DCC38", Length = "0x1E8")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60000C0")]
	protected private void ValidateTextureHandle(TextureHandle h) { }

	[Address(RVA = "0x18DCE20", Offset = "0x18DCE20", Length = "0x190")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60000C1")]
	protected private void ValidateTextureHandleRead(TextureHandle h) { }

	[Address(RVA = "0x18DCFB0", Offset = "0x18DCFB0", Length = "0x1FC")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60000C2")]
	protected private void ValidateTextureHandleWrite(TextureHandle h) { }

}

