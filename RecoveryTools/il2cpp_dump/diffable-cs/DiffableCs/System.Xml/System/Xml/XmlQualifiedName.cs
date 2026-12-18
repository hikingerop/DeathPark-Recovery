namespace System.Xml;

[Token(Token = "0x20000E0")]
public class XmlQualifiedName
{
	[Token(Token = "0x20000E1")]
	private sealed class HashCodeOfStringDelegate : MulticastDelegate
	{

		[Address(RVA = "0x165C220", Offset = "0x165C220", Length = "0xA0")]
		[Token(Token = "0x6000B87")]
		public HashCodeOfStringDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x165C67C", Offset = "0x165C67C", Length = "0x14")]
		[Token(Token = "0x6000B88")]
		public override int Invoke(string s, int sLen, long additionalEntropy) { }

	}

	[Token(Token = "0x400059D")]
	private static HashCodeOfStringDelegate hashCodeDelegate; //Field offset: 0x0
	[Token(Token = "0x40005A1")]
	public static readonly XmlQualifiedName Empty; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400059E")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400059F")]
	private string ns; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005A0")]
	private int hash; //Field offset: 0x20

	[Token(Token = "0x170002E0")]
	public bool IsEmpty
	{
		[Address(RVA = "0x165BF44", Offset = "0x165BF44", Length = "0x3C")]
		[Token(Token = "0x6000B77")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170002DF")]
	public string Name
	{
		[Address(RVA = "0x165BD10", Offset = "0x165BD10", Length = "0x8")]
		[Token(Token = "0x6000B75")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DE")]
	public string Namespace
	{
		[Address(RVA = "0x165BD08", Offset = "0x165BD08", Length = "0x8")]
		[Token(Token = "0x6000B74")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x165C5F4", Offset = "0x165C5F4", Length = "0x88")]
	[Token(Token = "0x6000B86")]
	private static XmlQualifiedName() { }

	[Address(RVA = "0x165BC88", Offset = "0x165BC88", Length = "0x68")]
	[Token(Token = "0x6000B73")]
	public XmlQualifiedName(string name, string ns) { }

	[Address(RVA = "0x165BC6C", Offset = "0x165BC6C", Length = "0x1C")]
	[Token(Token = "0x6000B71")]
	public XmlQualifiedName() { }

	[Address(RVA = "0x165BCF0", Offset = "0x165BCF0", Length = "0x18")]
	[Token(Token = "0x6000B72")]
	public XmlQualifiedName(string name) { }

	[Address(RVA = "0x165C37C", Offset = "0x165C37C", Length = "0x54")]
	[Token(Token = "0x6000B83")]
	internal void Atomize(XmlNameTable nameTable) { }

	[Address(RVA = "0x165C574", Offset = "0x165C574", Length = "0x80")]
	[Token(Token = "0x6000B85")]
	internal XmlQualifiedName Clone() { }

	[Address(RVA = "0x165BFF0", Offset = "0x165BFF0", Length = "0xE0")]
	[Token(Token = "0x6000B79")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x165BF44", Offset = "0x165BF44", Length = "0x3C")]
	[Token(Token = "0x6000B77")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x165BD10", Offset = "0x165BD10", Length = "0x8")]
	[Token(Token = "0x6000B75")]
	public string get_Name() { }

	[Address(RVA = "0x165BD08", Offset = "0x165BD08", Length = "0x8")]
	[Token(Token = "0x6000B74")]
	public string get_Namespace() { }

	[Address(RVA = "0x165BD18", Offset = "0x165BD18", Length = "0xCC")]
	[Token(Token = "0x6000B76")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x165BDE4", Offset = "0x165BDE4", Length = "0x160")]
	[Token(Token = "0x6000B7D")]
	private static HashCodeOfStringDelegate GetHashCodeDelegate() { }

	[Address(RVA = "0x165C2C0", Offset = "0x165C2C0", Length = "0x18")]
	[Token(Token = "0x6000B7F")]
	private static int GetHashCodeOfString(string s, int length, long additionalEntropy) { }

	[Address(RVA = "0x165C2D8", Offset = "0x165C2D8", Length = "0xC")]
	[Token(Token = "0x6000B80")]
	internal void Init(string name, string ns) { }

	[Address(RVA = "0x165C218", Offset = "0x165C218", Length = "0x8")]
	[Token(Token = "0x6000B7E")]
	private static bool IsRandomizedHashingDisabled() { }

	[Address(RVA = "0x165C140", Offset = "0x165C140", Length = "0x68")]
	[Token(Token = "0x6000B7A")]
	public static bool op_Equality(XmlQualifiedName a, XmlQualifiedName b) { }

	[Address(RVA = "0x165C0D0", Offset = "0x165C0D0", Length = "0x70")]
	[Token(Token = "0x6000B7B")]
	public static bool op_Inequality(XmlQualifiedName a, XmlQualifiedName b) { }

	[Address(RVA = "0x165C3D0", Offset = "0x165C3D0", Length = "0x1A4")]
	[Token(Token = "0x6000B84")]
	internal static XmlQualifiedName Parse(string s, IXmlNamespaceResolver nsmgr, out string prefix) { }

	[Address(RVA = "0x165C2E4", Offset = "0x165C2E4", Length = "0x8")]
	[Token(Token = "0x6000B81")]
	internal void SetNamespace(string ns) { }

	[Address(RVA = "0x165BF80", Offset = "0x165BF80", Length = "0x70")]
	[Token(Token = "0x6000B78")]
	public virtual string ToString() { }

	[Address(RVA = "0x165C1A8", Offset = "0x165C1A8", Length = "0x70")]
	[Token(Token = "0x6000B7C")]
	public static string ToString(string name, string ns) { }

	[Address(RVA = "0x165C2EC", Offset = "0x165C2EC", Length = "0x90")]
	[Token(Token = "0x6000B82")]
	internal void Verify() { }

}

