namespace UnityEngine.UIElements;

[Token(Token = "0x2000250")]
public class FocusChangeDirection : IDisposable
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000906")]
	private static readonly FocusChangeDirection <unspecified>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000907")]
	private static readonly FocusChangeDirection <none>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000908")]
	private static readonly FocusChangeDirection <lastValue>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000909")]
	private readonly int m_Value; //Field offset: 0x10

	[Token(Token = "0x170002F3")]
	protected static FocusChangeDirection lastValue
	{
		[Address(RVA = "0x1C94A28", Offset = "0x1C94A28", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6001015")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170002F2")]
	public static FocusChangeDirection none
	{
		[Address(RVA = "0x1C949D0", Offset = "0x1C949D0", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6001014")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170002F1")]
	public static FocusChangeDirection unspecified
	{
		[Address(RVA = "0x1C94978", Offset = "0x1C94978", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6001013")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1C94EF0", Offset = "0x1C94EF0", Length = "0xC4")]
	[Token(Token = "0x600101B")]
	private static FocusChangeDirection() { }

	[Address(RVA = "0x1C94A80", Offset = "0x1C94A80", Length = "0x28")]
	[Token(Token = "0x6001016")]
	protected FocusChangeDirection(int value) { }

	[Address(RVA = "0x1C94AC4", Offset = "0x1C94AC4", Length = "0x28")]
	[Token(Token = "0x600101A")]
	internal override void ApplyTo(FocusController focusController, Focusable f) { }

	[Address(RVA = "0x1C94AC0", Offset = "0x1C94AC0", Length = "0x4")]
	[Token(Token = "0x6001019")]
	protected override void Dispose() { }

	[Address(RVA = "0x1C94A28", Offset = "0x1C94A28", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6001015")]
	protected static FocusChangeDirection get_lastValue() { }

	[Address(RVA = "0x1C949D0", Offset = "0x1C949D0", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6001014")]
	public static FocusChangeDirection get_none() { }

	[Address(RVA = "0x1C94978", Offset = "0x1C94978", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6001013")]
	public static FocusChangeDirection get_unspecified() { }

	[Address(RVA = "0x1C94AA8", Offset = "0x1C94AA8", Length = "0xC")]
	[Token(Token = "0x6001017")]
	public static int op_Implicit(FocusChangeDirection fcd) { }

	[Address(RVA = "0x1C94AB4", Offset = "0x1C94AB4", Length = "0xC")]
	[Token(Token = "0x6001018")]
	private override void System.IDisposable.Dispose() { }

}

