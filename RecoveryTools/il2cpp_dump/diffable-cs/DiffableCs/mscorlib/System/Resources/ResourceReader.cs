namespace System.Resources;

[ComVisible(True)]
[Token(Token = "0x2000497")]
public sealed class ResourceReader : IResourceReader, IEnumerable, IDisposable
{
	[Token(Token = "0x2000498")]
	public sealed class ResourceEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400123B")]
		private ResourceReader _reader; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400123C")]
		private bool _currentIsValid; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400123D")]
		private int _currentName; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400123E")]
		private int _dataPosition; //Field offset: 0x20

		[Token(Token = "0x17000415")]
		public override object Current
		{
			[Address(RVA = "0x11E293C", Offset = "0x11E293C", Length = "0x64")]
			[Token(Token = "0x6002115")]
			 get { } //Length: 100
		}

		[Token(Token = "0x17000416")]
		internal int DataPosition
		{
			[Address(RVA = "0x11E2CD4", Offset = "0x11E2CD4", Length = "0x8")]
			[Token(Token = "0x6002116")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000417")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x11E29A0", Offset = "0x11E29A0", Length = "0x334")]
			[Token(Token = "0x6002117")]
			 get { } //Length: 820
		}

		[Token(Token = "0x17000414")]
		public override object Key
		{
			[Address(RVA = "0x11DE870", Offset = "0x11DE870", Length = "0xB0")]
			[Token(Token = "0x6002114")]
			 get { } //Length: 176
		}

		[Token(Token = "0x17000418")]
		public override object Value
		{
			[Address(RVA = "0x11E2CDC", Offset = "0x11E2CDC", Length = "0xA8")]
			[Token(Token = "0x6002118")]
			 get { } //Length: 168
		}

		[Address(RVA = "0x11E00B8", Offset = "0x11E00B8", Length = "0x34")]
		[Token(Token = "0x6002112")]
		internal ResourceEnumerator(ResourceReader reader) { }

		[Address(RVA = "0x11E293C", Offset = "0x11E293C", Length = "0x64")]
		[Token(Token = "0x6002115")]
		public override object get_Current() { }

		[Address(RVA = "0x11E2CD4", Offset = "0x11E2CD4", Length = "0x8")]
		[Token(Token = "0x6002116")]
		internal int get_DataPosition() { }

		[Address(RVA = "0x11E29A0", Offset = "0x11E29A0", Length = "0x334")]
		[Token(Token = "0x6002117")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x11DE870", Offset = "0x11DE870", Length = "0xB0")]
		[Token(Token = "0x6002114")]
		public override object get_Key() { }

		[Address(RVA = "0x11E2CDC", Offset = "0x11E2CDC", Length = "0xA8")]
		[Token(Token = "0x6002118")]
		public override object get_Value() { }

		[Address(RVA = "0x11DE920", Offset = "0x11DE920", Length = "0x48")]
		[Token(Token = "0x6002113")]
		public override bool MoveNext() { }

		[Address(RVA = "0x11E2D84", Offset = "0x11E2D84", Length = "0x84")]
		[Token(Token = "0x6002119")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400122D")]
	private BinaryReader _store; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400122E")]
	internal Dictionary<String, ResourceLocator> _resCache; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400122F")]
	private long _nameSectionOffset; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001230")]
	private long _dataSectionOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001231")]
	private Int32[] _nameHashes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001232")]
	private Int32* _nameHashesPtr; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001233")]
	private Int32[] _namePositions; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001234")]
	private Int32* _namePositionsPtr; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001235")]
	private RuntimeType[] _typeTable; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001236")]
	private Int32[] _typeNamePositions; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001237")]
	private BinaryFormatter _objFormatter; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001238")]
	private int _numResources; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001239")]
	private UnmanagedMemoryStream _ums; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400123A")]
	private int _version; //Field offset: 0x78

	[Address(RVA = "0x11E126C", Offset = "0x11E126C", Length = "0x744")]
	[Token(Token = "0x600210B")]
	private object _LoadObjectV1(int pos) { }

	[Address(RVA = "0x11E1B4C", Offset = "0x11E1B4C", Length = "0x74C")]
	[Token(Token = "0x600210D")]
	private object _LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	[Address(RVA = "0x11E2298", Offset = "0x11E2298", Length = "0x6A4")]
	[Token(Token = "0x6002110")]
	private void _ReadResources() { }

	[Address(RVA = "0x11DD388", Offset = "0x11DD388", Length = "0xE4")]
	[Token(Token = "0x60020F8")]
	internal ResourceReader(Stream stream, Dictionary<String, ResourceLocator> resCache) { }

	[Address(RVA = "0x11E02E0", Offset = "0x11E02E0", Length = "0x754")]
	[Token(Token = "0x6002105")]
	private string AllocateStringForNameIndex(int index, out int dataOffset) { }

	[Address(RVA = "0x11DD6A0", Offset = "0x11DD6A0", Length = "0x3C")]
	[Token(Token = "0x60020F9")]
	public override void Close() { }

	[Address(RVA = "0x11E00EC", Offset = "0x11E00EC", Length = "0x1F4")]
	[Token(Token = "0x6002104")]
	private bool CompareStringEqualsName(string name) { }

	[Address(RVA = "0x11E19B0", Offset = "0x11E19B0", Length = "0x19C")]
	[Token(Token = "0x600210E")]
	private object DeserializeObject(int typeIndex) { }

	[Address(RVA = "0x11DFDA4", Offset = "0x11DFDA4", Length = "0x3C")]
	[Token(Token = "0x60020FA")]
	public override void Dispose() { }

	[Address(RVA = "0x11DFD64", Offset = "0x11DFD64", Length = "0x40")]
	[Token(Token = "0x60020FB")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x11DE190", Offset = "0x11DE190", Length = "0x39C")]
	[Token(Token = "0x6002103")]
	internal int FindPosForResource(string name) { }

	[Address(RVA = "0x11E0EB0", Offset = "0x11E0EB0", Length = "0x390")]
	[Token(Token = "0x6002111")]
	private RuntimeType FindType(int typeIndex) { }

	[Address(RVA = "0x11DFFF8", Offset = "0x11DFFF8", Length = "0xC0")]
	[Token(Token = "0x6002101")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x11DE808", Offset = "0x11DE808", Length = "0x68")]
	[Token(Token = "0x6002102")]
	internal ResourceEnumerator GetEnumeratorInternal() { }

	[Address(RVA = "0x11DFE98", Offset = "0x11DFE98", Length = "0x44")]
	[Token(Token = "0x60020FE")]
	private int GetNameHash(int index) { }

	[Address(RVA = "0x11DFEDC", Offset = "0x11DFEDC", Length = "0x118")]
	[Token(Token = "0x60020FF")]
	private int GetNamePosition(int index) { }

	[Address(RVA = "0x11E0A34", Offset = "0x11E0A34", Length = "0x28C")]
	[Token(Token = "0x6002106")]
	private object GetValueForNameIndex(int index) { }

	[Address(RVA = "0x11DE7A0", Offset = "0x11DE7A0", Length = "0x50")]
	[Token(Token = "0x6002109")]
	internal object LoadObject(int pos, out ResourceTypeCode typeCode) { }

	[Address(RVA = "0x11E1240", Offset = "0x11E1240", Length = "0x2C")]
	[Token(Token = "0x6002108")]
	internal object LoadObject(int pos) { }

	[Address(RVA = "0x11E0CC0", Offset = "0x11E0CC0", Length = "0xF8")]
	[Token(Token = "0x600210A")]
	internal object LoadObjectV1(int pos) { }

	[Address(RVA = "0x11E0DB8", Offset = "0x11E0DB8", Length = "0xF8")]
	[Token(Token = "0x600210C")]
	internal object LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	[Address(RVA = "0x11DE52C", Offset = "0x11DE52C", Length = "0x274")]
	[Token(Token = "0x6002107")]
	internal string LoadString(int pos) { }

	[Address(RVA = "0x11DFBDC", Offset = "0x11DFBDC", Length = "0x188")]
	[Token(Token = "0x600210F")]
	private void ReadResources() { }

	[Address(RVA = "0x11DFDE0", Offset = "0x11DFDE0", Length = "0x8")]
	[Token(Token = "0x60020FC")]
	internal static int ReadUnalignedI4(Int32* p) { }

	[Address(RVA = "0x11DFDE8", Offset = "0x11DFDE8", Length = "0xB0")]
	[Token(Token = "0x60020FD")]
	private void SkipString() { }

	[Address(RVA = "0x11DFFF4", Offset = "0x11DFFF4", Length = "0x4")]
	[Token(Token = "0x6002100")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

