namespace UnityEngine.InputForUI;

[Token(Token = "0x200000B")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct EventModifiers
{
	[Flags]
	[Token(Token = "0x200000C")]
	internal enum Modifiers
	{
		LeftShift = 1,
		RightShift = 2,
		Shift = 3,
		LeftCtrl = 4,
		RightCtrl = 8,
		Ctrl = 12,
		LeftAlt = 16,
		RightAlt = 32,
		Alt = 48,
		LeftMeta = 64,
		RightMeta = 128,
		Meta = 192,
		CapsLock = 256,
		Numlock = 512,
		FunctionKey = 1024,
		Numeric = 2048,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000033")]
	private uint _state; //Field offset: 0x0

	[Token(Token = "0x17000011")]
	public bool isAltPressed
	{
		[Address(RVA = "0x1A9A4D8", Offset = "0x1A9A4D8", Length = "0x10")]
		[Token(Token = "0x6000024")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000013")]
	public bool isCapsLockEnabled
	{
		[Address(RVA = "0x1A9A4F8", Offset = "0x1A9A4F8", Length = "0xC")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000010")]
	public bool isCtrlPressed
	{
		[Address(RVA = "0x1A9A4C8", Offset = "0x1A9A4C8", Length = "0x10")]
		[Token(Token = "0x6000023")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000014")]
	public bool isFunctionKeyPressed
	{
		[Address(RVA = "0x1A9A504", Offset = "0x1A9A504", Length = "0xC")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000012")]
	public bool isMetaPressed
	{
		[Address(RVA = "0x1A9A4E8", Offset = "0x1A9A4E8", Length = "0x10")]
		[Token(Token = "0x6000025")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000015")]
	public bool isNumericPressed
	{
		[Address(RVA = "0x1A9A510", Offset = "0x1A9A510", Length = "0xC")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700000F")]
	public bool isShiftPressed
	{
		[Address(RVA = "0x1A9A4B8", Offset = "0x1A9A4B8", Length = "0x10")]
		[Token(Token = "0x6000022")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1A9A540", Offset = "0x1A9A540", Length = "0x70")]
	[Token(Token = "0x600002B")]
	private static void Append(ref string str, string value) { }

	[Address(RVA = "0x1A9A4D8", Offset = "0x1A9A4D8", Length = "0x10")]
	[Token(Token = "0x6000024")]
	public bool get_isAltPressed() { }

	[Address(RVA = "0x1A9A4F8", Offset = "0x1A9A4F8", Length = "0xC")]
	[Token(Token = "0x6000026")]
	public bool get_isCapsLockEnabled() { }

	[Address(RVA = "0x1A9A4C8", Offset = "0x1A9A4C8", Length = "0x10")]
	[Token(Token = "0x6000023")]
	public bool get_isCtrlPressed() { }

	[Address(RVA = "0x1A9A504", Offset = "0x1A9A504", Length = "0xC")]
	[Token(Token = "0x6000027")]
	public bool get_isFunctionKeyPressed() { }

	[Address(RVA = "0x1A9A4E8", Offset = "0x1A9A4E8", Length = "0x10")]
	[Token(Token = "0x6000025")]
	public bool get_isMetaPressed() { }

	[Address(RVA = "0x1A9A510", Offset = "0x1A9A510", Length = "0xC")]
	[Token(Token = "0x6000028")]
	public bool get_isNumericPressed() { }

	[Address(RVA = "0x1A9A4B8", Offset = "0x1A9A4B8", Length = "0x10")]
	[Token(Token = "0x6000022")]
	public bool get_isShiftPressed() { }

	[Address(RVA = "0x1A9A4A8", Offset = "0x1A9A4A8", Length = "0x10")]
	[Token(Token = "0x6000021")]
	public bool IsPressed(Modifiers mod) { }

	[Address(RVA = "0x1A9A538", Offset = "0x1A9A538", Length = "0x8")]
	[Token(Token = "0x600002A")]
	public void Reset() { }

	[Address(RVA = "0x1A9A51C", Offset = "0x1A9A51C", Length = "0x1C")]
	[Token(Token = "0x6000029")]
	public void SetPressed(Modifiers modifier, bool pressed) { }

	[Address(RVA = "0x1A99BC4", Offset = "0x1A99BC4", Length = "0x258")]
	[Token(Token = "0x600002C")]
	public virtual string ToString() { }

}

