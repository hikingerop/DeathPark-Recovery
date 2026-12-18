namespace System.Runtime.Serialization;

[ComVisible(True)]
[Token(Token = "0x20003D1")]
public sealed class SerializationInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ED4")]
	internal String[] m_members; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ED5")]
	internal Object[] m_data; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ED6")]
	internal Type[] m_types; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000ED7")]
	private Dictionary<String, Int32> m_nameToIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000ED8")]
	internal int m_currMember; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000ED9")]
	internal IFormatterConverter m_converter; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000EDA")]
	private string m_fullTypeName; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000EDB")]
	private string m_assemName; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000EDC")]
	private Type objectType; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000EDD")]
	private bool isFullTypeNameSetExplicit; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x4000EDE")]
	private bool isAssemblyNameSetExplicit; //Field offset: 0x59
	[FieldOffset(Offset = "0x5A")]
	[Token(Token = "0x4000EDF")]
	private bool requireSameTokenInPartialTrust; //Field offset: 0x5A

	[Token(Token = "0x170003D2")]
	public string AssemblyName
	{
		[Address(RVA = "0x11C0D80", Offset = "0x11C0D80", Length = "0x8")]
		[Token(Token = "0x6001DB8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D1")]
	public string FullTypeName
	{
		[Address(RVA = "0x11C0D78", Offset = "0x11C0D78", Length = "0x8")]
		[Token(Token = "0x6001DB7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D6")]
	public bool IsAssemblyNameSetExplicit
	{
		[Address(RVA = "0x11C0F44", Offset = "0x11C0F44", Length = "0x8")]
		[Token(Token = "0x6001DC0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D5")]
	public bool IsFullTypeNameSetExplicit
	{
		[Address(RVA = "0x11C0F3C", Offset = "0x11C0F3C", Length = "0x8")]
		[Token(Token = "0x6001DBF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D3")]
	public int MemberCount
	{
		[Address(RVA = "0x11C0F2C", Offset = "0x11C0F2C", Length = "0x8")]
		[Token(Token = "0x6001DBD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D4")]
	public Type ObjectType
	{
		[Address(RVA = "0x11C0F34", Offset = "0x11C0F34", Length = "0x8")]
		[Token(Token = "0x6001DBE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11C0B84", Offset = "0x11C0B84", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001DB5")]
	public SerializationInfo(Type type, IFormatterConverter converter) { }

	[Address(RVA = "0x11C0B8C", Offset = "0x11C0B8C", Length = "0x1EC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001DB6")]
	public SerializationInfo(Type type, IFormatterConverter converter, bool requireSameTokenInPartialTrust) { }

	[Address(RVA = "0x11C1478", Offset = "0x11C1478", Length = "0xC0")]
	[Token(Token = "0x6001DCC")]
	public void AddValue(string name, DateTime value) { }

	[Address(RVA = "0x11C1400", Offset = "0x11C1400", Length = "0x78")]
	[Token(Token = "0x6001DCB")]
	public void AddValue(string name, float value) { }

	[Address(RVA = "0x11C1388", Offset = "0x11C1388", Length = "0x78")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001DCA")]
	public void AddValue(string name, ulong value) { }

	[Address(RVA = "0x11C1310", Offset = "0x11C1310", Length = "0x78")]
	[Token(Token = "0x6001DC9")]
	public void AddValue(string name, long value) { }

	[Address(RVA = "0x11B5CD4", Offset = "0x11B5CD4", Length = "0x78")]
	[Token(Token = "0x6001DC8")]
	public void AddValue(string name, int value) { }

	[Address(RVA = "0x11C1298", Offset = "0x11C1298", Length = "0x78")]
	[Token(Token = "0x6001DC7")]
	public void AddValue(string name, short value) { }

	[Address(RVA = "0x11AA630", Offset = "0x11AA630", Length = "0x78")]
	[Token(Token = "0x6001DC5")]
	public void AddValue(string name, bool value) { }

	[Address(RVA = "0x11AA5B4", Offset = "0x11AA5B4", Length = "0x7C")]
	[Token(Token = "0x6001DC4")]
	public void AddValue(string name, object value) { }

	[Address(RVA = "0x11C01BC", Offset = "0x11C01BC", Length = "0x7C")]
	[Token(Token = "0x6001DC3")]
	public void AddValue(string name, object value, Type type) { }

	[Address(RVA = "0x11C1220", Offset = "0x11C1220", Length = "0x78")]
	[Token(Token = "0x6001DC6")]
	public void AddValue(string name, byte value) { }

	[Address(RVA = "0x11C105C", Offset = "0x11C105C", Length = "0x1C4")]
	[Token(Token = "0x6001DCD")]
	internal void AddValueInternal(string name, object value, Type type) { }

	[Address(RVA = "0x11C0D8C", Offset = "0x11C0D8C", Length = "0x6C")]
	[Token(Token = "0x6001DBA")]
	private static bool Compare(Byte[] a, Byte[] b) { }

	[Address(RVA = "0x11C0D88", Offset = "0x11C0D88", Length = "0x4")]
	[Token(Token = "0x6001DBB")]
	internal static void DemandForUnsafeAssemblyNameAssignments(string originalAssemblyName, string newAssemblyName) { }

	[Address(RVA = "0x11C0F4C", Offset = "0x11C0F4C", Length = "0x110")]
	[Token(Token = "0x6001DC2")]
	private void ExpandArrays() { }

	[Address(RVA = "0x11C1538", Offset = "0x11C1538", Length = "0xC4")]
	[Token(Token = "0x6001DCF")]
	private int FindElement(string name) { }

	[Address(RVA = "0x11C0D80", Offset = "0x11C0D80", Length = "0x8")]
	[Token(Token = "0x6001DB8")]
	public string get_AssemblyName() { }

	[Address(RVA = "0x11C0D78", Offset = "0x11C0D78", Length = "0x8")]
	[Token(Token = "0x6001DB7")]
	public string get_FullTypeName() { }

	[Address(RVA = "0x11C0F44", Offset = "0x11C0F44", Length = "0x8")]
	[Token(Token = "0x6001DC0")]
	public bool get_IsAssemblyNameSetExplicit() { }

	[Address(RVA = "0x11C0F3C", Offset = "0x11C0F3C", Length = "0x8")]
	[Token(Token = "0x6001DBF")]
	public bool get_IsFullTypeNameSetExplicit() { }

	[Address(RVA = "0x11C0F2C", Offset = "0x11C0F2C", Length = "0x8")]
	[Token(Token = "0x6001DBD")]
	public int get_MemberCount() { }

	[Address(RVA = "0x11C0F34", Offset = "0x11C0F34", Length = "0x8")]
	[Token(Token = "0x6001DBE")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x11C1774", Offset = "0x11C1774", Length = "0x14C")]
	[Token(Token = "0x6001DD4")]
	public bool GetBoolean(string name) { }

	[Address(RVA = "0x11C15FC", Offset = "0x11C15FC", Length = "0xFC")]
	[Token(Token = "0x6001DD0")]
	private object GetElement(string name, out Type foundType) { }

	[Address(RVA = "0x11C16F8", Offset = "0x11C16F8", Length = "0x7C")]
	[ComVisible(True)]
	[Token(Token = "0x6001DD1")]
	private object GetElementNoThrow(string name, out Type foundType) { }

	[Address(RVA = "0x11A9F1C", Offset = "0x11A9F1C", Length = "0x94")]
	[Token(Token = "0x6001DC1")]
	public SerializationInfoEnumerator GetEnumerator() { }

	[Address(RVA = "0x11C18C0", Offset = "0x11C18C0", Length = "0x14C")]
	[Token(Token = "0x6001DD5")]
	public int GetInt32(string name) { }

	[Address(RVA = "0x11C1A0C", Offset = "0x11C1A0C", Length = "0x14C")]
	[Token(Token = "0x6001DD6")]
	public long GetInt64(string name) { }

	[Address(RVA = "0x11C1B58", Offset = "0x11C1B58", Length = "0x14C")]
	[Token(Token = "0x6001DD7")]
	public float GetSingle(string name) { }

	[Address(RVA = "0x11C1CA4", Offset = "0x11C1CA4", Length = "0x144")]
	[Token(Token = "0x6001DD8")]
	public string GetString(string name) { }

	[Address(RVA = "0x11BFE34", Offset = "0x11BFE34", Length = "0x210")]
	[Token(Token = "0x6001DD2")]
	public object GetValue(string name, Type type) { }

	[Address(RVA = "0x11BFD24", Offset = "0x11BFD24", Length = "0x110")]
	[ComVisible(True)]
	[Token(Token = "0x6001DD3")]
	internal object GetValueNoThrow(string name, Type type) { }

	[Address(RVA = "0x11C0DF8", Offset = "0x11C0DF8", Length = "0x134")]
	[Token(Token = "0x6001DBC")]
	internal static bool IsAssemblyNameAssignmentSafe(string originalAssemblyName, string newAssemblyName) { }

	[Address(RVA = "0x11AA480", Offset = "0x11AA480", Length = "0x134")]
	[Token(Token = "0x6001DB9")]
	public void SetType(Type type) { }

	[Address(RVA = "0x11BD6F0", Offset = "0x11BD6F0", Length = "0xE4")]
	[Token(Token = "0x6001DCE")]
	internal void UpdateValue(string name, object value, Type type) { }

}

