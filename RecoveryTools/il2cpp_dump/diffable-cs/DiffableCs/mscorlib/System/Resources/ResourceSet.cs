namespace System.Resources;

[ComVisible(True)]
[Token(Token = "0x2000499")]
public class ResourceSet : IDisposable, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400123F")]
	protected IResourceReader Reader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001240")]
	protected Hashtable Table; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001241")]
	private Hashtable _caseInsensitiveTable; //Field offset: 0x20

	[Address(RVA = "0x11E2E08", Offset = "0x11E2E08", Length = "0x1C")]
	[Token(Token = "0x600211A")]
	protected ResourceSet() { }

	[Address(RVA = "0x11DD380", Offset = "0x11DD380", Length = "0x8")]
	[Token(Token = "0x600211B")]
	internal ResourceSet(bool junk) { }

	[Address(RVA = "0x11E2E24", Offset = "0x11E2E24", Length = "0x58")]
	[Token(Token = "0x600211C")]
	private void CommonInit() { }

	[Address(RVA = "0x11DD6DC", Offset = "0x11DD6DC", Length = "0xB4")]
	[Token(Token = "0x600211D")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x11E2E7C", Offset = "0x11E2E7C", Length = "0x10")]
	[Token(Token = "0x600211E")]
	public override void Dispose() { }

	[Address(RVA = "0x11E32D8", Offset = "0x11E32D8", Length = "0x2CC")]
	[Token(Token = "0x6002127")]
	private object GetCaseInsensitiveObjectInternal(string name) { }

	[Address(RVA = "0x11E2E8C", Offset = "0x11E2E8C", Length = "0x4")]
	[ComVisible(False)]
	[Token(Token = "0x600211F")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x11E2E90", Offset = "0x11E2E90", Length = "0x74")]
	[Token(Token = "0x6002121")]
	private IDictionaryEnumerator GetEnumeratorHelper() { }

	[Address(RVA = "0x11E35A4", Offset = "0x11E35A4", Length = "0x4")]
	[Token(Token = "0x6002124")]
	public override object GetObject(string name) { }

	[Address(RVA = "0x11E35A8", Offset = "0x11E35A8", Length = "0x40")]
	[Token(Token = "0x6002125")]
	public override object GetObject(string name, bool ignoreCase) { }

	[Address(RVA = "0x11E303C", Offset = "0x11E303C", Length = "0xC8")]
	[Token(Token = "0x6002126")]
	private object GetObjectInternal(string name) { }

	[Address(RVA = "0x11E2F08", Offset = "0x11E2F08", Length = "0x134")]
	[Token(Token = "0x6002122")]
	public override string GetString(string name) { }

	[Address(RVA = "0x11E3104", Offset = "0x11E3104", Length = "0x1D4")]
	[Token(Token = "0x6002123")]
	public override string GetString(string name, bool ignoreCase) { }

	[Address(RVA = "0x11E2F04", Offset = "0x11E2F04", Length = "0x4")]
	[Token(Token = "0x6002120")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

