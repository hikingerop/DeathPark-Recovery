namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000334")]
public class SoapServices
{
	[Token(Token = "0x2000335")]
	private class TypeInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D79")]
		public Hashtable Attributes; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D7A")]
		public Hashtable Elements; //Field offset: 0x18

		[Address(RVA = "0x119D5EC", Offset = "0x119D5EC", Length = "0x8")]
		[Token(Token = "0x6001A8D")]
		public TypeInfo() { }

	}

	[Token(Token = "0x4000D74")]
	private static Hashtable _xmlTypes; //Field offset: 0x0
	[Token(Token = "0x4000D75")]
	private static Hashtable _xmlElements; //Field offset: 0x8
	[Token(Token = "0x4000D76")]
	private static Hashtable _soapActions; //Field offset: 0x10
	[Token(Token = "0x4000D77")]
	private static Hashtable _soapActionsMethods; //Field offset: 0x18
	[Token(Token = "0x4000D78")]
	private static Hashtable _typeInfos; //Field offset: 0x20

	[Token(Token = "0x170002D5")]
	public static string XmlNsForClrTypeWithAssembly
	{
		[Address(RVA = "0x119CEA8", Offset = "0x119CEA8", Length = "0x40")]
		[Token(Token = "0x6001A7D")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170002D6")]
	public static string XmlNsForClrTypeWithNs
	{
		[Address(RVA = "0x119CEE8", Offset = "0x119CEE8", Length = "0x40")]
		[Token(Token = "0x6001A7E")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170002D7")]
	public static string XmlNsForClrTypeWithNsAndAssembly
	{
		[Address(RVA = "0x119CF28", Offset = "0x119CF28", Length = "0x40")]
		[Token(Token = "0x6001A7F")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x119D5F4", Offset = "0x119D5F4", Length = "0xF0")]
	[Token(Token = "0x6001A8C")]
	private static SoapServices() { }

	[Address(RVA = "0x119CF68", Offset = "0x119CF68", Length = "0x18C")]
	[Token(Token = "0x6001A80")]
	public static string CodeXmlNamespaceForClrTypeNamespace(string typeNamespace, string assemblyName) { }

	[Address(RVA = "0x119D0F4", Offset = "0x119D0F4", Length = "0xE4")]
	[Token(Token = "0x6001A8B")]
	private static string EncodeNs(string ns) { }

	[Address(RVA = "0x119CEA8", Offset = "0x119CEA8", Length = "0x40")]
	[Token(Token = "0x6001A7D")]
	public static string get_XmlNsForClrTypeWithAssembly() { }

	[Address(RVA = "0x119CEE8", Offset = "0x119CEE8", Length = "0x40")]
	[Token(Token = "0x6001A7E")]
	public static string get_XmlNsForClrTypeWithNs() { }

	[Address(RVA = "0x119CF28", Offset = "0x119CF28", Length = "0x40")]
	[Token(Token = "0x6001A7F")]
	public static string get_XmlNsForClrTypeWithNsAndAssembly() { }

	[Address(RVA = "0x119D240", Offset = "0x119D240", Length = "0xF0")]
	[Token(Token = "0x6001A82")]
	private static string GetAssemblyName(MethodBase mb) { }

	[Address(RVA = "0x119D1D8", Offset = "0x119D1D8", Length = "0x68")]
	[Token(Token = "0x6001A81")]
	private static string GetNameKey(string name, string namspace) { }

	[Address(RVA = "0x119D330", Offset = "0x119D330", Length = "0xD0")]
	[Token(Token = "0x6001A83")]
	public static bool GetXmlElementForInteropType(Type type, out string xmlElement, out string xmlNamespace) { }

	[Address(RVA = "0x119D400", Offset = "0x119D400", Length = "0x94")]
	[Token(Token = "0x6001A84")]
	public static string GetXmlNamespaceForMethodCall(MethodBase mb) { }

	[Address(RVA = "0x119D494", Offset = "0x119D494", Length = "0x94")]
	[Token(Token = "0x6001A85")]
	public static string GetXmlNamespaceForMethodResponse(MethodBase mb) { }

	[Address(RVA = "0x119D528", Offset = "0x119D528", Length = "0xC4")]
	[Token(Token = "0x6001A86")]
	public static bool GetXmlTypeForInteropType(Type type, out string xmlType, out string xmlTypeNamespace) { }

	[Address(RVA = "0x1196764", Offset = "0x1196764", Length = "0xBC")]
	[Token(Token = "0x6001A87")]
	public static void PreLoad(Assembly assembly) { }

	[Address(RVA = "0x11962A0", Offset = "0x11962A0", Length = "0x4C4")]
	[Token(Token = "0x6001A88")]
	public static void PreLoad(Type type) { }

	[Address(RVA = "0x1195F78", Offset = "0x1195F78", Length = "0x194")]
	[Token(Token = "0x6001A89")]
	public static void RegisterInteropXmlElement(string xmlElement, string xmlNamespace, Type type) { }

	[Address(RVA = "0x119610C", Offset = "0x119610C", Length = "0x194")]
	[Token(Token = "0x6001A8A")]
	public static void RegisterInteropXmlType(string xmlType, string xmlTypeNamespace, Type type) { }

}

