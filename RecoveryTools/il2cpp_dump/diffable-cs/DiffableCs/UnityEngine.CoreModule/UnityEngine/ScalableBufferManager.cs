namespace UnityEngine;

[NativeHeader("Runtime/GfxDevice/ScalableBufferManager.h")]
[StaticAccessor("ScalableBufferManager::GetInstance()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20000C0")]
public static class ScalableBufferManager
{

	[Token(Token = "0x170000B4")]
	public static float heightScaleFactor
	{
		[Address(RVA = "0x1A03D14", Offset = "0x1A03D14", Length = "0x28")]
		[Token(Token = "0x60003B6")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000B3")]
	public static float widthScaleFactor
	{
		[Address(RVA = "0x1A03CEC", Offset = "0x1A03CEC", Length = "0x28")]
		[Token(Token = "0x60003B5")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1A03D14", Offset = "0x1A03D14", Length = "0x28")]
	[Token(Token = "0x60003B6")]
	public static float get_heightScaleFactor() { }

	[Address(RVA = "0x1A03CEC", Offset = "0x1A03CEC", Length = "0x28")]
	[Token(Token = "0x60003B5")]
	public static float get_widthScaleFactor() { }

	[Address(RVA = "0x1A03D3C", Offset = "0x1A03D3C", Length = "0x40")]
	[Token(Token = "0x60003B7")]
	public static void ResizeBuffers(float widthScale, float heightScale) { }

}

