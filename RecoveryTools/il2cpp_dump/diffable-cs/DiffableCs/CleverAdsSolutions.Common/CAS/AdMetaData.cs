namespace CAS;

[Token(Token = "0x2000003")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Impression-Level-Data")]
public abstract class AdMetaData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	public readonly AdType type; //Field offset: 0x10

	[Token(Token = "0x17000003")]
	public abstract double cpm
	{
		[Token(Token = "0x6000006")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000005")]
	public abstract string creativeIdentifier
	{
		[Token(Token = "0x6000008")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000007")]
	public abstract int impressionDepth
	{
		[Token(Token = "0x600000A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000008")]
	public abstract double lifetimeRevenue
	{
		[Token(Token = "0x600000B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000001")]
	public abstract AdNetwork network
	{
		[Token(Token = "0x6000004")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000004")]
	public abstract PriceAccuracy priceAccuracy
	{
		[Token(Token = "0x6000007")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000002")]
	public abstract double revenue
	{
		[Token(Token = "0x6000005")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000006")]
	public abstract string sourceUnitId
	{
		[Token(Token = "0x6000009")]
		 get { } //Length: 0
	}

	[Address(RVA = "0xEBE454", Offset = "0xEBE454", Length = "0x28")]
	[Token(Token = "0x600000C")]
	public AdMetaData(AdType type) { }

	[Token(Token = "0x6000006")]
	public abstract double get_cpm() { }

	[Token(Token = "0x6000008")]
	public abstract string get_creativeIdentifier() { }

	[Token(Token = "0x600000A")]
	public abstract int get_impressionDepth() { }

	[Token(Token = "0x600000B")]
	public abstract double get_lifetimeRevenue() { }

	[Token(Token = "0x6000004")]
	public abstract AdNetwork get_network() { }

	[Token(Token = "0x6000007")]
	public abstract PriceAccuracy get_priceAccuracy() { }

	[Token(Token = "0x6000005")]
	public abstract double get_revenue() { }

	[Token(Token = "0x6000009")]
	public abstract string get_sourceUnitId() { }

	[Address(RVA = "0xEBE47C", Offset = "0xEBE47C", Length = "0x27C")]
	[Token(Token = "0x600000D")]
	public virtual string ToString() { }

}

