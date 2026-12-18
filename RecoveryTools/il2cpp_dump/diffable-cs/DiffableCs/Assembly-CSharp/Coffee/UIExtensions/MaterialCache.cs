namespace Coffee.UIExtensions;

[Token(Token = "0x2000263")]
public class MaterialCache
{
	[CompilerGenerated]
	[Token(Token = "0x2000264")]
	private sealed class <>c__DisplayClass17_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000987")]
		public ulong hash; //Field offset: 0x10

		[Address(RVA = "0xE873D4", Offset = "0xE873D4", Length = "0x8")]
		[Token(Token = "0x6000C70")]
		public <>c__DisplayClass17_0() { }

		[Address(RVA = "0xE876D4", Offset = "0xE876D4", Length = "0x20")]
		[Token(Token = "0x6000C71")]
		internal bool <Register>b__0(MaterialCache x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000265")]
	private sealed class <>c__DisplayClass18_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000988")]
		public ulong hash; //Field offset: 0x10

		[Address(RVA = "0xE875A0", Offset = "0xE875A0", Length = "0x8")]
		[Token(Token = "0x6000C72")]
		public <>c__DisplayClass18_0() { }

		[Address(RVA = "0xE876F4", Offset = "0xE876F4", Length = "0x20")]
		[Token(Token = "0x6000C73")]
		internal bool <Register>b__0(MaterialCache x) { }

	}

	[Token(Token = "0x4000986")]
	public static List<MaterialCache> materialCaches; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000982")]
	private ulong <hash>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000983")]
	private int <referenceCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000984")]
	private Texture <texture>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000985")]
	private Material <material>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700022E")]
	public private ulong hash
	{
		[Address(RVA = "0xE8713C", Offset = "0xE8713C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C63")]
		 get { } //Length: 8
		[Address(RVA = "0xE87144", Offset = "0xE87144", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C64")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000231")]
	public private Material material
	{
		[Address(RVA = "0xE8716C", Offset = "0xE8716C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C69")]
		 get { } //Length: 8
		[Address(RVA = "0xE87174", Offset = "0xE87174", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C6A")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700022F")]
	public private int referenceCount
	{
		[Address(RVA = "0xE8714C", Offset = "0xE8714C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C65")]
		 get { } //Length: 8
		[Address(RVA = "0xE87154", Offset = "0xE87154", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C66")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000230")]
	public private Texture texture
	{
		[Address(RVA = "0xE8715C", Offset = "0xE8715C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C67")]
		 get { } //Length: 8
		[Address(RVA = "0xE87164", Offset = "0xE87164", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C68")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE87648", Offset = "0xE87648", Length = "0x8C")]
	[Token(Token = "0x6000C6F")]
	private static MaterialCache() { }

	[Address(RVA = "0xE873DC", Offset = "0xE873DC", Length = "0x8")]
	[Token(Token = "0x6000C6E")]
	public MaterialCache() { }

	[Address(RVA = "0xE8713C", Offset = "0xE8713C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C63")]
	public ulong get_hash() { }

	[Address(RVA = "0xE8716C", Offset = "0xE8716C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C69")]
	public Material get_material() { }

	[Address(RVA = "0xE8714C", Offset = "0xE8714C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C65")]
	public int get_referenceCount() { }

	[Address(RVA = "0xE8715C", Offset = "0xE8715C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C67")]
	public Texture get_texture() { }

	[Address(RVA = "0xE8717C", Offset = "0xE8717C", Length = "0x258")]
	[Token(Token = "0x6000C6B")]
	public static MaterialCache Register(ulong hash, Texture texture, Func<Material> onCreateMaterial) { }

	[Address(RVA = "0xE873E4", Offset = "0xE873E4", Length = "0x1BC")]
	[Token(Token = "0x6000C6C")]
	public static MaterialCache Register(ulong hash, Func<Material> onCreateMaterial) { }

	[Address(RVA = "0xE87144", Offset = "0xE87144", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C64")]
	private void set_hash(ulong value) { }

	[Address(RVA = "0xE87174", Offset = "0xE87174", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C6A")]
	private void set_material(Material value) { }

	[Address(RVA = "0xE87154", Offset = "0xE87154", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C66")]
	private void set_referenceCount(int value) { }

	[Address(RVA = "0xE87164", Offset = "0xE87164", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C68")]
	private void set_texture(Texture value) { }

	[Address(RVA = "0xE875A8", Offset = "0xE875A8", Length = "0xA0")]
	[Token(Token = "0x6000C6D")]
	public static void Unregister(MaterialCache cache) { }

}

