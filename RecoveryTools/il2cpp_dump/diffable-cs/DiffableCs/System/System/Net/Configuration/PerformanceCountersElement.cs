namespace System.Net.Configuration;

[Token(Token = "0x20002DB")]
public sealed class PerformanceCountersElement : ConfigurationElement
{

	[Token(Token = "0x17000410")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D65BC", Offset = "0x16D65BC", Length = "0x38")]
		[Token(Token = "0x600126E")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D6584", Offset = "0x16D6584", Length = "0x38")]
	[Token(Token = "0x600126D")]
	public PerformanceCountersElement() { }

	[Address(RVA = "0x16D65BC", Offset = "0x16D65BC", Length = "0x38")]
	[Token(Token = "0x600126E")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

