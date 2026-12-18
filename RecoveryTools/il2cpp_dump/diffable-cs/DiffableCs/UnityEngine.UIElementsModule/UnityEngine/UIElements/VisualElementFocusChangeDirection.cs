namespace UnityEngine.UIElements;

[Token(Token = "0x20004EE")]
public class VisualElementFocusChangeDirection : FocusChangeDirection
{
	[Token(Token = "0x4001033")]
	private static readonly VisualElementFocusChangeDirection s_Left; //Field offset: 0x0
	[Token(Token = "0x4001034")]
	private static readonly VisualElementFocusChangeDirection s_Right; //Field offset: 0x8

	[Token(Token = "0x1700095E")]
	public static FocusChangeDirection left
	{
		[Address(RVA = "0x1BBB824", Offset = "0x1BBB824", Length = "0x58")]
		[Token(Token = "0x600239D")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700095F")]
	public static FocusChangeDirection right
	{
		[Address(RVA = "0x1BBB87C", Offset = "0x1BBB87C", Length = "0x58")]
		[Token(Token = "0x600239E")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1BBB93C", Offset = "0x1BBB93C", Length = "0x13C")]
	[Token(Token = "0x60023A0")]
	private static VisualElementFocusChangeDirection() { }

	[Address(RVA = "0x1BBB8D4", Offset = "0x1BBB8D4", Length = "0x68")]
	[Token(Token = "0x600239F")]
	protected VisualElementFocusChangeDirection(int value) { }

	[Address(RVA = "0x1BBB824", Offset = "0x1BBB824", Length = "0x58")]
	[Token(Token = "0x600239D")]
	public static FocusChangeDirection get_left() { }

	[Address(RVA = "0x1BBB87C", Offset = "0x1BBB87C", Length = "0x58")]
	[Token(Token = "0x600239E")]
	public static FocusChangeDirection get_right() { }

}

