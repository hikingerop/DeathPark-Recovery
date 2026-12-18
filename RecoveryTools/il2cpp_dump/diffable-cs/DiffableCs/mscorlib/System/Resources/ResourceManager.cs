namespace System.Resources;

[ComVisible(True)]
[Token(Token = "0x2000493")]
public class ResourceManager
{
	[Token(Token = "0x2000494")]
	public class CultureNameResourceSetPair
	{

		[Address(RVA = "0x11DF560", Offset = "0x11DF560", Length = "0x8")]
		[Token(Token = "0x60020F1")]
		public CultureNameResourceSetPair() { }

	}

	[Token(Token = "0x2000495")]
	public class ResourceManagerMediator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400122A")]
		private ResourceManager _rm; //Field offset: 0x10

		[Address(RVA = "0x11DF568", Offset = "0x11DF568", Length = "0x74")]
		[Token(Token = "0x60020F2")]
		internal ResourceManagerMediator(ResourceManager rm) { }

	}

	[Token(Token = "0x4001223")]
	public static readonly int MagicNumber; //Field offset: 0x0
	[Token(Token = "0x4001224")]
	public static readonly int HeaderVersionNumber; //Field offset: 0x4
	[Token(Token = "0x4001225")]
	private static readonly Type _minResourceSet; //Field offset: 0x8
	[Token(Token = "0x4001226")]
	internal static readonly string ResReaderTypeName; //Field offset: 0x10
	[Token(Token = "0x4001227")]
	internal static readonly string ResSetTypeName; //Field offset: 0x18
	[Token(Token = "0x4001228")]
	internal static readonly string MscorlibName; //Field offset: 0x20
	[Token(Token = "0x4001229")]
	internal static readonly int DEBUG; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Obsolete("call InternalGetResourceSet instead")]
	[Token(Token = "0x4001218")]
	protected Hashtable ResourceSets; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001219")]
	private Dictionary<String, ResourceSet> _resourceSets; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400121A")]
	protected Assembly MainAssembly; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400121B")]
	private CultureInfo _neutralResourcesCulture; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400121C")]
	private CultureNameResourceSetPair _lastUsedResourceCache; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400121D")]
	private bool UseManifest; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x400121E")]
	private bool UseSatelliteAssem; //Field offset: 0x39
	[FieldOffset(Offset = "0x3C")]
	[OptionalField]
	[Token(Token = "0x400121F")]
	private UltimateResourceFallbackLocation _fallbackLoc; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x4001220")]
	private Assembly _callingAssembly; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[OptionalField(VersionAdded = 4)]
	[Token(Token = "0x4001221")]
	private RuntimeAssembly m_callingAssembly; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001222")]
	private IResourceGroveler resourceGroveler; //Field offset: 0x50

	[Address(RVA = "0x11DFA5C", Offset = "0x11DFA5C", Length = "0x168")]
	[Token(Token = "0x60020F0")]
	private static ResourceManager() { }

	[Address(RVA = "0x11DF494", Offset = "0x11DF494", Length = "0xCC")]
	[Token(Token = "0x60020EB")]
	protected ResourceManager() { }

	[Address(RVA = "0x11DF820", Offset = "0x11DF820", Length = "0x23C")]
	[Token(Token = "0x60020EF")]
	internal static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2) { }

	[Address(RVA = "0x11DF378", Offset = "0x11DF378", Length = "0x11C")]
	[Token(Token = "0x60020EA")]
	private void Init() { }

	[Address(RVA = "0x11DF5EC", Offset = "0x11DF5EC", Length = "0x1CC")]
	[OnDeserialized]
	[Token(Token = "0x60020ED")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x11DF5DC", Offset = "0x11DF5DC", Length = "0x10")]
	[OnDeserializing]
	[Token(Token = "0x60020EC")]
	private void OnDeserializing(StreamingContext ctx) { }

	[Address(RVA = "0x11DF7B8", Offset = "0x11DF7B8", Length = "0x68")]
	[OnSerializing]
	[Token(Token = "0x60020EE")]
	private void OnSerializing(StreamingContext ctx) { }

}

