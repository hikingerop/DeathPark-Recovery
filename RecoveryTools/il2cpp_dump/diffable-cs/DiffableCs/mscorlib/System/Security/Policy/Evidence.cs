namespace System.Security.Policy;

[ComVisible(True)]
[MonoTODO("Serialization format not compatible with .NET")]
[Token(Token = "0x20002B6")]
public sealed class Evidence : ICollection, IEnumerable
{
	[Token(Token = "0x20002B7")]
	private class EvidenceEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BB7")]
		private IEnumerator currentEnum; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BB8")]
		private IEnumerator hostEnum; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BB9")]
		private IEnumerator assemblyEnum; //Field offset: 0x20

		[Token(Token = "0x1700025B")]
		public override object Current
		{
			[Address(RVA = "0x1169698", Offset = "0x1169698", Length = "0xA4")]
			[Token(Token = "0x6001764")]
			 get { } //Length: 164
		}

		[Address(RVA = "0x1169420", Offset = "0x1169420", Length = "0x30")]
		[Token(Token = "0x6001761")]
		public EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum) { }

		[Address(RVA = "0x1169698", Offset = "0x1169698", Length = "0xA4")]
		[Token(Token = "0x6001764")]
		public override object get_Current() { }

		[Address(RVA = "0x1169450", Offset = "0x1169450", Length = "0x128")]
		[Token(Token = "0x6001762")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1169578", Offset = "0x1169578", Length = "0x120")]
		[Token(Token = "0x6001763")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BB4")]
	private bool _locked; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BB5")]
	private ArrayList hostEvidenceList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BB6")]
	private ArrayList assemblyEvidenceList; //Field offset: 0x20

	[Obsolete]
	[Token(Token = "0x17000258")]
	public override int Count
	{
		[Address(RVA = "0x116924C", Offset = "0x116924C", Length = "0x5C")]
		[Token(Token = "0x600175C")]
		 get { } //Length: 92
	}

	[Token(Token = "0x17000259")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x11692A8", Offset = "0x11692A8", Length = "0x8")]
		[Token(Token = "0x600175D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025A")]
	public override object SyncRoot
	{
		[Address(RVA = "0x11692B0", Offset = "0x11692B0", Length = "0x4")]
		[Token(Token = "0x600175E")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x1169244", Offset = "0x1169244", Length = "0x8")]
	[Token(Token = "0x600175B")]
	public Evidence() { }

	[Address(RVA = "0x11692B4", Offset = "0x11692B4", Length = "0xC4")]
	[Obsolete]
	[Token(Token = "0x600175F")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x116924C", Offset = "0x116924C", Length = "0x5C")]
	[Token(Token = "0x600175C")]
	public override int get_Count() { }

	[Address(RVA = "0x11692A8", Offset = "0x11692A8", Length = "0x8")]
	[Token(Token = "0x600175D")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x11692B0", Offset = "0x11692B0", Length = "0x4")]
	[Token(Token = "0x600175E")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1169378", Offset = "0x1169378", Length = "0xA8")]
	[Obsolete]
	[Token(Token = "0x6001760")]
	public override IEnumerator GetEnumerator() { }

}

