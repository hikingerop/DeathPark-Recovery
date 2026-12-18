namespace System;

[Token(Token = "0x200013C")]
public sealed class OperatingSystem : ISerializable, ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004A8")]
	private readonly Version _version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004A9")]
	private readonly PlatformID _platform; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004AA")]
	private readonly string _servicePack; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004AB")]
	private string _versionString; //Field offset: 0x28

	[Token(Token = "0x17000102")]
	public PlatformID Platform
	{
		[Address(RVA = "0x12B9074", Offset = "0x12B9074", Length = "0x8")]
		[Token(Token = "0x6000C04")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000103")]
	public Version Version
	{
		[Address(RVA = "0x12B907C", Offset = "0x12B907C", Length = "0x8")]
		[Token(Token = "0x6000C05")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000104")]
	public string VersionString
	{
		[Address(RVA = "0x12B90FC", Offset = "0x12B90FC", Length = "0x1FC")]
		[Token(Token = "0x6000C08")]
		 get { } //Length: 508
	}

	[Address(RVA = "0x12B8F00", Offset = "0x12B8F00", Length = "0x8")]
	[Token(Token = "0x6000C01")]
	public OperatingSystem(PlatformID platform, Version version) { }

	[Address(RVA = "0x12B8F08", Offset = "0x12B8F08", Length = "0x138")]
	[Token(Token = "0x6000C02")]
	internal OperatingSystem(PlatformID platform, Version version, string servicePack) { }

	[Address(RVA = "0x12B9084", Offset = "0x12B9084", Length = "0x74")]
	[Token(Token = "0x6000C06")]
	public override object Clone() { }

	[Address(RVA = "0x12B9074", Offset = "0x12B9074", Length = "0x8")]
	[Token(Token = "0x6000C04")]
	public PlatformID get_Platform() { }

	[Address(RVA = "0x12B907C", Offset = "0x12B907C", Length = "0x8")]
	[Token(Token = "0x6000C05")]
	public Version get_Version() { }

	[Address(RVA = "0x12B90FC", Offset = "0x12B90FC", Length = "0x1FC")]
	[Token(Token = "0x6000C08")]
	public string get_VersionString() { }

	[Address(RVA = "0x12B9040", Offset = "0x12B9040", Length = "0x34")]
	[Token(Token = "0x6000C03")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12B90F8", Offset = "0x12B90F8", Length = "0x4")]
	[Token(Token = "0x6000C07")]
	public virtual string ToString() { }

}

