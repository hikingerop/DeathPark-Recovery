namespace UnityEngine.Rendering;

[Token(Token = "0x20000D2")]
public class MousePositionDebug
{
	[Token(Token = "0x400028C")]
	private static MousePositionDebug s_Instance; //Field offset: 0x0

	[Token(Token = "0x170000AE")]
	public static MousePositionDebug instance
	{
		[Address(RVA = "0x18F9088", Offset = "0x18F9088", Length = "0x78")]
		[Token(Token = "0x60006F3")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x18F9100", Offset = "0x18F9100", Length = "0x8")]
	[Token(Token = "0x60006F9")]
	public MousePositionDebug() { }

	[Address(RVA = "0x18F9108", Offset = "0x18F9108", Length = "0x4")]
	[Token(Token = "0x60006F4")]
	public void Build() { }

	[Address(RVA = "0x18F910C", Offset = "0x18F910C", Length = "0x4")]
	[Token(Token = "0x60006F5")]
	public void Cleanup() { }

	[Address(RVA = "0x18F9088", Offset = "0x18F9088", Length = "0x78")]
	[Token(Token = "0x60006F3")]
	public static MousePositionDebug get_instance() { }

	[Address(RVA = "0x18F9118", Offset = "0x18F9118", Length = "0x8")]
	[Token(Token = "0x60006F7")]
	private Vector2 GetInputMousePosition() { }

	[Address(RVA = "0x18F9120", Offset = "0x18F9120", Length = "0x40")]
	[Token(Token = "0x60006F8")]
	public Vector2 GetMouseClickPosition(float ScreenHeight) { }

	[Address(RVA = "0x18F9110", Offset = "0x18F9110", Length = "0x8")]
	[Token(Token = "0x60006F6")]
	public Vector2 GetMousePosition(float ScreenHeight, bool sceneView) { }

}

