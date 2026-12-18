namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_AssemblyName))]
[ComVisible(True)]
[Token(Token = "0x20004E3")]
public sealed class AssemblyName : ICloneable, ISerializable, IDeserializationCallback, _AssemblyName
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001395")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001396")]
	private string codebase; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001397")]
	private int major; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001398")]
	private int minor; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001399")]
	private int build; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400139A")]
	private int revision; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400139B")]
	private CultureInfo cultureinfo; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400139C")]
	private AssemblyNameFlags flags; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400139D")]
	private AssemblyHashAlgorithm hashalg; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400139E")]
	private StrongNameKeyPair keypair; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400139F")]
	private Byte[] publicKey; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40013A0")]
	private Byte[] keyToken; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40013A1")]
	private AssemblyVersionCompatibility versioncompat; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40013A2")]
	private Version version; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40013A3")]
	private ProcessorArchitecture processor_architecture; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40013A4")]
	private AssemblyContentType contentType; //Field offset: 0x6C

	[Token(Token = "0x170004AD")]
	public CultureInfo CultureInfo
	{
		[Address(RVA = "0x11ED588", Offset = "0x11ED588", Length = "0x8")]
		[Token(Token = "0x6002329")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004AE")]
	public AssemblyNameFlags Flags
	{
		[Address(RVA = "0x11ED590", Offset = "0x11ED590", Length = "0x8")]
		[Token(Token = "0x600232A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004AF")]
	public string FullName
	{
		[Address(RVA = "0x11ED598", Offset = "0x11ED598", Length = "0x35C")]
		[Token(Token = "0x600232B")]
		 get { } //Length: 860
	}

	[Token(Token = "0x170004B1")]
	private bool IsPublicKeyValid
	{
		[Address(RVA = "0x11EDB38", Offset = "0x11EDB38", Length = "0x84")]
		[Token(Token = "0x6002330")]
		private get { } //Length: 132
	}

	[Token(Token = "0x170004AC")]
	public string Name
	{
		[Address(RVA = "0x11ED580", Offset = "0x11ED580", Length = "0x8")]
		[Token(Token = "0x6002328")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004B0")]
	public Version Version
	{
		[Address(RVA = "0x11ED9D8", Offset = "0x11ED9D8", Length = "0x8")]
		[Token(Token = "0x600232C")]
		 get { } //Length: 8
		[Address(RVA = "0x11ED9E0", Offset = "0x11ED9E0", Length = "0x4C")]
		[Token(Token = "0x600232D")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x11ECB54", Offset = "0x11ECB54", Length = "0x20")]
	[Token(Token = "0x6002324")]
	public AssemblyName() { }

	[Address(RVA = "0x11ECB78", Offset = "0x11ECB78", Length = "0x2B4")]
	[Token(Token = "0x6002326")]
	public AssemblyName(string assemblyName) { }

	[Address(RVA = "0x11ED080", Offset = "0x11ED080", Length = "0x500")]
	[Token(Token = "0x6002327")]
	internal AssemblyName(SerializationInfo si, StreamingContext sc) { }

	[Address(RVA = "0x11EDF74", Offset = "0x11EDF74", Length = "0xA8")]
	[Token(Token = "0x6002335")]
	public override object Clone() { }

	[Address(RVA = "0x11EDBBC", Offset = "0x11EDBBC", Length = "0x88")]
	[Token(Token = "0x6002333")]
	private Byte[] ComputePublicKeyToken() { }

	[Address(RVA = "0x11EE028", Offset = "0x11EE028", Length = "0xC8")]
	[Token(Token = "0x6002339")]
	internal static AssemblyName Create(Assembly assembly, bool fillCodebase) { }

	[Address(RVA = "0x11ECE2C", Offset = "0x11ECE2C", Length = "0x254")]
	[Token(Token = "0x6002338")]
	internal void FillName(MonoAssemblyName* native, string codeBase, bool addVersion, bool addPublickey, bool defaultToken, bool assemblyRef) { }

	[Address(RVA = "0x11ED588", Offset = "0x11ED588", Length = "0x8")]
	[Token(Token = "0x6002329")]
	public CultureInfo get_CultureInfo() { }

	[Address(RVA = "0x11ED590", Offset = "0x11ED590", Length = "0x8")]
	[Token(Token = "0x600232A")]
	public AssemblyNameFlags get_Flags() { }

	[Address(RVA = "0x11ED598", Offset = "0x11ED598", Length = "0x35C")]
	[Token(Token = "0x600232B")]
	public string get_FullName() { }

	[Address(RVA = "0x11EDB38", Offset = "0x11EDB38", Length = "0x84")]
	[Token(Token = "0x6002330")]
	private bool get_IsPublicKeyValid() { }

	[Address(RVA = "0x11ED580", Offset = "0x11ED580", Length = "0x8")]
	[Token(Token = "0x6002328")]
	public string get_Name() { }

	[Address(RVA = "0x11EDC44", Offset = "0x11EDC44", Length = "0x4")]
	[Token(Token = "0x6002332")]
	private static void get_public_token(Byte* token, Byte* pubkey, int len) { }

	[Address(RVA = "0x11ED9D8", Offset = "0x11ED9D8", Length = "0x8")]
	[Token(Token = "0x600232C")]
	public Version get_Version() { }

	[Address(RVA = "0x11EE024", Offset = "0x11EE024", Length = "0x4")]
	[Token(Token = "0x6002337")]
	private static MonoAssemblyName* GetNativeName(IntPtr assembly_ptr) { }

	[Address(RVA = "0x11EDC48", Offset = "0x11EDC48", Length = "0x32C")]
	[Token(Token = "0x6002334")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11EDA54", Offset = "0x11EDA54", Length = "0xE4")]
	[Token(Token = "0x600232F")]
	public Byte[] GetPublicKeyToken() { }

	[Address(RVA = "0x11ED8F4", Offset = "0x11ED8F4", Length = "0xE4")]
	[Token(Token = "0x6002331")]
	private Byte[] InternalGetPublicKeyToken() { }

	[Address(RVA = "0x11EE01C", Offset = "0x11EE01C", Length = "0x8")]
	[Token(Token = "0x6002336")]
	public override void OnDeserialization(object sender) { }

	[Address(RVA = "0x11ECB74", Offset = "0x11ECB74", Length = "0x4")]
	[Token(Token = "0x6002325")]
	private static bool ParseAssemblyName(IntPtr name, out MonoAssemblyName aname, out bool is_version_definited, out bool is_token_defined) { }

	[Address(RVA = "0x11ED9E0", Offset = "0x11ED9E0", Length = "0x4C")]
	[Token(Token = "0x600232D")]
	public void set_Version(Version value) { }

	[Address(RVA = "0x11EDA2C", Offset = "0x11EDA2C", Length = "0x28")]
	[Token(Token = "0x600232E")]
	public virtual string ToString() { }

}

