namespace CAS.Android;

[Token(Token = "0x2000012")]
public class CASImpressionClient : AdMetaData
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000073")]
	private readonly AndroidJavaObject impression; //Field offset: 0x18

	[Token(Token = "0x17000030")]
	public virtual double cpm
	{
		[Address(RVA = "0xEC76E0", Offset = "0xEC76E0", Length = "0xFC")]
		[Token(Token = "0x6000106")]
		 get { } //Length: 252
	}

	[Token(Token = "0x17000032")]
	public virtual string creativeIdentifier
	{
		[Address(RVA = "0xEC78C8", Offset = "0xEC78C8", Length = "0xEC")]
		[Token(Token = "0x6000108")]
		 get { } //Length: 236
	}

	[Token(Token = "0x17000034")]
	public virtual int impressionDepth
	{
		[Address(RVA = "0xEC7AA0", Offset = "0xEC7AA0", Length = "0xEC")]
		[Token(Token = "0x600010A")]
		 get { } //Length: 236
	}

	[Token(Token = "0x17000035")]
	public virtual double lifetimeRevenue
	{
		[Address(RVA = "0xEC7B8C", Offset = "0xEC7B8C", Length = "0xFC")]
		[Token(Token = "0x600010B")]
		 get { } //Length: 252
	}

	[Token(Token = "0x1700002E")]
	public virtual AdNetwork network
	{
		[Address(RVA = "0xEC75D0", Offset = "0xEC75D0", Length = "0xEC")]
		[Token(Token = "0x6000104")]
		 get { } //Length: 236
	}

	[Token(Token = "0x17000031")]
	public virtual PriceAccuracy priceAccuracy
	{
		[Address(RVA = "0xEC77DC", Offset = "0xEC77DC", Length = "0xEC")]
		[Token(Token = "0x6000107")]
		 get { } //Length: 236
	}

	[Token(Token = "0x1700002F")]
	public virtual double revenue
	{
		[Address(RVA = "0xEC76BC", Offset = "0xEC76BC", Length = "0x24")]
		[Token(Token = "0x6000105")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000033")]
	public virtual string sourceUnitId
	{
		[Address(RVA = "0xEC79B4", Offset = "0xEC79B4", Length = "0xEC")]
		[Token(Token = "0x6000109")]
		 get { } //Length: 236
	}

	[Address(RVA = "0xEC75A8", Offset = "0xEC75A8", Length = "0x28")]
	[Token(Token = "0x6000103")]
	public CASImpressionClient(AdType type, AndroidJavaObject impression) { }

	[Address(RVA = "0xEC76E0", Offset = "0xEC76E0", Length = "0xFC")]
	[Token(Token = "0x6000106")]
	public virtual double get_cpm() { }

	[Address(RVA = "0xEC78C8", Offset = "0xEC78C8", Length = "0xEC")]
	[Token(Token = "0x6000108")]
	public virtual string get_creativeIdentifier() { }

	[Address(RVA = "0xEC7AA0", Offset = "0xEC7AA0", Length = "0xEC")]
	[Token(Token = "0x600010A")]
	public virtual int get_impressionDepth() { }

	[Address(RVA = "0xEC7B8C", Offset = "0xEC7B8C", Length = "0xFC")]
	[Token(Token = "0x600010B")]
	public virtual double get_lifetimeRevenue() { }

	[Address(RVA = "0xEC75D0", Offset = "0xEC75D0", Length = "0xEC")]
	[Token(Token = "0x6000104")]
	public virtual AdNetwork get_network() { }

	[Address(RVA = "0xEC77DC", Offset = "0xEC77DC", Length = "0xEC")]
	[Token(Token = "0x6000107")]
	public virtual PriceAccuracy get_priceAccuracy() { }

	[Address(RVA = "0xEC76BC", Offset = "0xEC76BC", Length = "0x24")]
	[Token(Token = "0x6000105")]
	public virtual double get_revenue() { }

	[Address(RVA = "0xEC79B4", Offset = "0xEC79B4", Length = "0xEC")]
	[Token(Token = "0x6000109")]
	public virtual string get_sourceUnitId() { }

}

