namespace UnityEngine.Rendering;

[RequiredByNativeCode]
[Token(Token = "0x20002F9")]
public class OnDemandRendering
{
	[Token(Token = "0x40008A6")]
	private static int m_RenderFrameInterval; //Field offset: 0x0

	[Token(Token = "0x17000288")]
	public static int renderFrameInterval
	{
		[Address(RVA = "0x1A4F42C", Offset = "0x1A4F42C", Length = "0x58")]
		[Token(Token = "0x6000F1B")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A4F4DC", Offset = "0x1A4F4DC", Length = "0x4C")]
	[Token(Token = "0x6000F1D")]
	private static OnDemandRendering() { }

	[Address(RVA = "0x1A4F42C", Offset = "0x1A4F42C", Length = "0x58")]
	[Token(Token = "0x6000F1B")]
	public static int get_renderFrameInterval() { }

	[Address(RVA = "0x1A4F484", Offset = "0x1A4F484", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000F1C")]
	internal static void GetRenderFrameInterval(out int frameInterval) { }

}

