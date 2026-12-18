namespace Mono;

[Token(Token = "0x2000028")]
internal struct SafeStringMarshal : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BB")]
	private readonly string str; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000BC")]
	private IntPtr marshaled_string; //Field offset: 0x8

	[Token(Token = "0x1700000F")]
	public IntPtr Value
	{
		[Address(RVA = "0x1128348", Offset = "0x1128348", Length = "0x40")]
		[Token(Token = "0x600005F")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1128168", Offset = "0x1128168", Length = "0x8")]
	[Token(Token = "0x600005E")]
	public SafeStringMarshal(string str) { }

	[Address(RVA = "0x1128388", Offset = "0x1128388", Length = "0x20")]
	[Token(Token = "0x6000060")]
	public override void Dispose() { }

	[Address(RVA = "0x1128348", Offset = "0x1128348", Length = "0x40")]
	[Token(Token = "0x600005F")]
	public IntPtr get_Value() { }

	[Address(RVA = "0x1128344", Offset = "0x1128344", Length = "0x4")]
	[Token(Token = "0x600005D")]
	public static void GFree(IntPtr ptr) { }

	[Address(RVA = "0x1128330", Offset = "0x1128330", Length = "0x14")]
	[Token(Token = "0x600005C")]
	public static IntPtr StringToUtf8(string str) { }

	[Address(RVA = "0x112832C", Offset = "0x112832C", Length = "0x4")]
	[Token(Token = "0x600005B")]
	private static IntPtr StringToUtf8_icall(ref string str) { }

}

