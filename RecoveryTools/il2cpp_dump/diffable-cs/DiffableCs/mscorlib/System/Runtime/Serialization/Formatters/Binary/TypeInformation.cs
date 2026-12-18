namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000401")]
internal sealed class TypeInformation
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400103E")]
	private string fullTypeName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400103F")]
	private string assemblyString; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001040")]
	private bool hasTypeForwardedFrom; //Field offset: 0x20

	[Token(Token = "0x170003DD")]
	internal string AssemblyString
	{
		[Address(RVA = "0x11CD38C", Offset = "0x11CD38C", Length = "0x8")]
		[Token(Token = "0x6001EBD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003DC")]
	internal string FullTypeName
	{
		[Address(RVA = "0x11CD384", Offset = "0x11CD384", Length = "0x8")]
		[Token(Token = "0x6001EBC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003DE")]
	internal bool HasTypeForwardedFrom
	{
		[Address(RVA = "0x11CD394", Offset = "0x11CD394", Length = "0x8")]
		[Token(Token = "0x6001EBE")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11C968C", Offset = "0x11C968C", Length = "0x3C")]
	[Token(Token = "0x6001EBF")]
	internal TypeInformation(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom) { }

	[Address(RVA = "0x11CD38C", Offset = "0x11CD38C", Length = "0x8")]
	[Token(Token = "0x6001EBD")]
	internal string get_AssemblyString() { }

	[Address(RVA = "0x11CD384", Offset = "0x11CD384", Length = "0x8")]
	[Token(Token = "0x6001EBC")]
	internal string get_FullTypeName() { }

	[Address(RVA = "0x11CD394", Offset = "0x11CD394", Length = "0x8")]
	[Token(Token = "0x6001EBE")]
	internal bool get_HasTypeForwardedFrom() { }

}

