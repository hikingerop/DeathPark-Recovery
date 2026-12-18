namespace System;

[Token(Token = "0x20001A5")]
internal class TypeNames
{
	[Token(Token = "0x20001A6")]
	public abstract class ATypeName : TypeName, IEquatable<TypeName>
	{

		[Token(Token = "0x17000169")]
		public abstract string DisplayName
		{
			[Token(Token = "0x6000FE0")]
			 get { } //Length: 0
		}

		[Address(RVA = "0x12ECF9C", Offset = "0x12ECF9C", Length = "0x4")]
		[Token(Token = "0x6000FE4")]
		protected ATypeName() { }

		[Address(RVA = "0x12ECE44", Offset = "0x12ECE44", Length = "0xD0")]
		[Token(Token = "0x6000FE1")]
		public override bool Equals(TypeName other) { }

		[Address(RVA = "0x12ECF3C", Offset = "0x12ECF3C", Length = "0x60")]
		[Token(Token = "0x6000FE3")]
		public virtual bool Equals(object other) { }

		[Token(Token = "0x6000FE0")]
		public abstract string get_DisplayName() { }

		[Address(RVA = "0x12ECF14", Offset = "0x12ECF14", Length = "0x28")]
		[Token(Token = "0x6000FE2")]
		public virtual int GetHashCode() { }

	}


}

