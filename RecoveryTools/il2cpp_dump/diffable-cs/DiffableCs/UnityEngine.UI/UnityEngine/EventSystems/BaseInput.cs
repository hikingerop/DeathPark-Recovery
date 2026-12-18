namespace UnityEngine.EventSystems;

[Token(Token = "0x20000B9")]
public class BaseInput : UIBehaviour
{

	[Token(Token = "0x170001D7")]
	public override Vector2 compositionCursorPos
	{
		[Address(RVA = "0x1D080C8", Offset = "0x1D080C8", Length = "0x8")]
		[Token(Token = "0x60006C9")]
		 get { } //Length: 8
		[Address(RVA = "0x1D080D0", Offset = "0x1D080D0", Length = "0x8")]
		[Token(Token = "0x60006CA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001D5")]
	public override string compositionString
	{
		[Address(RVA = "0x1D080AC", Offset = "0x1D080AC", Length = "0x8")]
		[Token(Token = "0x60006C6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001D6")]
	public override IMECompositionMode imeCompositionMode
	{
		[Address(RVA = "0x1D080B4", Offset = "0x1D080B4", Length = "0x8")]
		[Token(Token = "0x60006C7")]
		 get { } //Length: 8
		[Address(RVA = "0x1D080BC", Offset = "0x1D080BC", Length = "0xC")]
		[Token(Token = "0x60006C8")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001D9")]
	public override Vector2 mousePosition
	{
		[Address(RVA = "0x1D08104", Offset = "0x1D08104", Length = "0x8")]
		[Token(Token = "0x60006CF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001D8")]
	public override bool mousePresent
	{
		[Address(RVA = "0x1D080D8", Offset = "0x1D080D8", Length = "0x8")]
		[Token(Token = "0x60006CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DA")]
	public override Vector2 mouseScrollDelta
	{
		[Address(RVA = "0x1D0810C", Offset = "0x1D0810C", Length = "0x8")]
		[Token(Token = "0x60006D0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DB")]
	public override float mouseScrollDeltaPerTick
	{
		[Address(RVA = "0x1D08114", Offset = "0x1D08114", Length = "0x8")]
		[Token(Token = "0x60006D1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DD")]
	public override int touchCount
	{
		[Address(RVA = "0x1D08124", Offset = "0x1D08124", Length = "0x8")]
		[Token(Token = "0x60006D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DC")]
	public override bool touchSupported
	{
		[Address(RVA = "0x1D0811C", Offset = "0x1D0811C", Length = "0x8")]
		[Token(Token = "0x60006D2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1D0817C", Offset = "0x1D0817C", Length = "0x8")]
	[Token(Token = "0x60006D7")]
	public BaseInput() { }

	[Address(RVA = "0x1D080C8", Offset = "0x1D080C8", Length = "0x8")]
	[Token(Token = "0x60006C9")]
	public override Vector2 get_compositionCursorPos() { }

	[Address(RVA = "0x1D080AC", Offset = "0x1D080AC", Length = "0x8")]
	[Token(Token = "0x60006C6")]
	public override string get_compositionString() { }

	[Address(RVA = "0x1D080B4", Offset = "0x1D080B4", Length = "0x8")]
	[Token(Token = "0x60006C7")]
	public override IMECompositionMode get_imeCompositionMode() { }

	[Address(RVA = "0x1D08104", Offset = "0x1D08104", Length = "0x8")]
	[Token(Token = "0x60006CF")]
	public override Vector2 get_mousePosition() { }

	[Address(RVA = "0x1D080D8", Offset = "0x1D080D8", Length = "0x8")]
	[Token(Token = "0x60006CB")]
	public override bool get_mousePresent() { }

	[Address(RVA = "0x1D0810C", Offset = "0x1D0810C", Length = "0x8")]
	[Token(Token = "0x60006D0")]
	public override Vector2 get_mouseScrollDelta() { }

	[Address(RVA = "0x1D08114", Offset = "0x1D08114", Length = "0x8")]
	[Token(Token = "0x60006D1")]
	public override float get_mouseScrollDeltaPerTick() { }

	[Address(RVA = "0x1D08124", Offset = "0x1D08124", Length = "0x8")]
	[Token(Token = "0x60006D3")]
	public override int get_touchCount() { }

	[Address(RVA = "0x1D0811C", Offset = "0x1D0811C", Length = "0x8")]
	[Token(Token = "0x60006D2")]
	public override bool get_touchSupported() { }

	[Address(RVA = "0x1D08164", Offset = "0x1D08164", Length = "0xC")]
	[Token(Token = "0x60006D5")]
	public override float GetAxisRaw(string axisName) { }

	[Address(RVA = "0x1D08170", Offset = "0x1D08170", Length = "0xC")]
	[Token(Token = "0x60006D6")]
	public override bool GetButtonDown(string buttonName) { }

	[Address(RVA = "0x1D080F8", Offset = "0x1D080F8", Length = "0xC")]
	[Token(Token = "0x60006CE")]
	public override bool GetMouseButton(int button) { }

	[Address(RVA = "0x1D080E0", Offset = "0x1D080E0", Length = "0xC")]
	[Token(Token = "0x60006CC")]
	public override bool GetMouseButtonDown(int button) { }

	[Address(RVA = "0x1D080EC", Offset = "0x1D080EC", Length = "0xC")]
	[Token(Token = "0x60006CD")]
	public override bool GetMouseButtonUp(int button) { }

	[Address(RVA = "0x1D0812C", Offset = "0x1D0812C", Length = "0x38")]
	[Token(Token = "0x60006D4")]
	public override Touch GetTouch(int index) { }

	[Address(RVA = "0x1D080D0", Offset = "0x1D080D0", Length = "0x8")]
	[Token(Token = "0x60006CA")]
	public override void set_compositionCursorPos(Vector2 value) { }

	[Address(RVA = "0x1D080BC", Offset = "0x1D080BC", Length = "0xC")]
	[Token(Token = "0x60006C8")]
	public override void set_imeCompositionMode(IMECompositionMode value) { }

}

