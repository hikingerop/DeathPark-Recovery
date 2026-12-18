namespace UnityEngine.UIElements;

[Token(Token = "0x200035A")]
internal class ResolvedStyleAccessPropertyBag : PropertyBag<ResolvedStyleAccess>, INamedProperties<ResolvedStyleAccess>
{
	[Token(Token = "0x200035B")]
	private class AlignContentProperty : ResolvedEnumProperty<Align>
	{

		[Token(Token = "0x17000724")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B762A4", Offset = "0x1B762A4", Length = "0x8")]
			[Token(Token = "0x6001A89")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000722")]
		public virtual string Name
		{
			[Address(RVA = "0x1B76224", Offset = "0x1B76224", Length = "0x40")]
			[Token(Token = "0x6001A87")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000723")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76264", Offset = "0x1B76264", Length = "0x40")]
			[Token(Token = "0x6001A88")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75A20", Offset = "0x1B75A20", Length = "0x48")]
		[Token(Token = "0x6001A8C")]
		public AlignContentProperty() { }

		[Address(RVA = "0x1B762A4", Offset = "0x1B762A4", Length = "0x8")]
		[Token(Token = "0x6001A89")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B76224", Offset = "0x1B76224", Length = "0x40")]
		[Token(Token = "0x6001A87")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76264", Offset = "0x1B76264", Length = "0x40")]
		[Token(Token = "0x6001A88")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B762AC", Offset = "0x1B762AC", Length = "0xA0")]
		[Token(Token = "0x6001A8A")]
		public virtual Align GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7634C", Offset = "0x1B7634C", Length = "0x38")]
		[Token(Token = "0x6001A8B")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Align value) { }

	}

	[Token(Token = "0x200035C")]
	private class AlignItemsProperty : ResolvedEnumProperty<Align>
	{

		[Token(Token = "0x17000727")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76404", Offset = "0x1B76404", Length = "0x8")]
			[Token(Token = "0x6001A8F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000725")]
		public virtual string Name
		{
			[Address(RVA = "0x1B76384", Offset = "0x1B76384", Length = "0x40")]
			[Token(Token = "0x6001A8D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000726")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B763C4", Offset = "0x1B763C4", Length = "0x40")]
			[Token(Token = "0x6001A8E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75A68", Offset = "0x1B75A68", Length = "0x48")]
		[Token(Token = "0x6001A92")]
		public AlignItemsProperty() { }

		[Address(RVA = "0x1B76404", Offset = "0x1B76404", Length = "0x8")]
		[Token(Token = "0x6001A8F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B76384", Offset = "0x1B76384", Length = "0x40")]
		[Token(Token = "0x6001A8D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B763C4", Offset = "0x1B763C4", Length = "0x40")]
		[Token(Token = "0x6001A8E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7640C", Offset = "0x1B7640C", Length = "0xA4")]
		[Token(Token = "0x6001A90")]
		public virtual Align GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B764B0", Offset = "0x1B764B0", Length = "0x38")]
		[Token(Token = "0x6001A91")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Align value) { }

	}

	[Token(Token = "0x200035D")]
	private class AlignSelfProperty : ResolvedEnumProperty<Align>
	{

		[Token(Token = "0x1700072A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76568", Offset = "0x1B76568", Length = "0x8")]
			[Token(Token = "0x6001A95")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000728")]
		public virtual string Name
		{
			[Address(RVA = "0x1B764E8", Offset = "0x1B764E8", Length = "0x40")]
			[Token(Token = "0x6001A93")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000729")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76528", Offset = "0x1B76528", Length = "0x40")]
			[Token(Token = "0x6001A94")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75AB0", Offset = "0x1B75AB0", Length = "0x48")]
		[Token(Token = "0x6001A98")]
		public AlignSelfProperty() { }

		[Address(RVA = "0x1B76568", Offset = "0x1B76568", Length = "0x8")]
		[Token(Token = "0x6001A95")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B764E8", Offset = "0x1B764E8", Length = "0x40")]
		[Token(Token = "0x6001A93")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76528", Offset = "0x1B76528", Length = "0x40")]
		[Token(Token = "0x6001A94")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B76570", Offset = "0x1B76570", Length = "0xA4")]
		[Token(Token = "0x6001A96")]
		public virtual Align GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76614", Offset = "0x1B76614", Length = "0x38")]
		[Token(Token = "0x6001A97")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Align value) { }

	}

	[Token(Token = "0x200035E")]
	private class BackgroundColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x1700072D")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B766CC", Offset = "0x1B766CC", Length = "0x8")]
			[Token(Token = "0x6001A9B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700072B")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7664C", Offset = "0x1B7664C", Length = "0x40")]
			[Token(Token = "0x6001A99")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700072C")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7668C", Offset = "0x1B7668C", Length = "0x40")]
			[Token(Token = "0x6001A9A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75AF8", Offset = "0x1B75AF8", Length = "0x4")]
		[Token(Token = "0x6001A9E")]
		public BackgroundColorProperty() { }

		[Address(RVA = "0x1B766CC", Offset = "0x1B766CC", Length = "0x8")]
		[Token(Token = "0x6001A9B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7664C", Offset = "0x1B7664C", Length = "0x40")]
		[Token(Token = "0x6001A99")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7668C", Offset = "0x1B7668C", Length = "0x40")]
		[Token(Token = "0x6001A9A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B766D4", Offset = "0x1B766D4", Length = "0xA4")]
		[Token(Token = "0x6001A9C")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76778", Offset = "0x1B76778", Length = "0x38")]
		[Token(Token = "0x6001A9D")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x200035F")]
	private class BackgroundImageProperty : ResolvedBackgroundProperty
	{

		[Token(Token = "0x17000730")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76878", Offset = "0x1B76878", Length = "0x8")]
			[Token(Token = "0x6001AA1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700072E")]
		public virtual string Name
		{
			[Address(RVA = "0x1B767F8", Offset = "0x1B767F8", Length = "0x40")]
			[Token(Token = "0x6001A9F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700072F")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76838", Offset = "0x1B76838", Length = "0x40")]
			[Token(Token = "0x6001AA0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75AFC", Offset = "0x1B75AFC", Length = "0x4")]
		[Token(Token = "0x6001AA4")]
		public BackgroundImageProperty() { }

		[Address(RVA = "0x1B76878", Offset = "0x1B76878", Length = "0x8")]
		[Token(Token = "0x6001AA1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B767F8", Offset = "0x1B767F8", Length = "0x40")]
		[Token(Token = "0x6001A9F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76838", Offset = "0x1B76838", Length = "0x40")]
		[Token(Token = "0x6001AA0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B76880", Offset = "0x1B76880", Length = "0xC0")]
		[Token(Token = "0x6001AA2")]
		public virtual Background GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76940", Offset = "0x1B76940", Length = "0x38")]
		[Token(Token = "0x6001AA3")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Background value) { }

	}

	[Token(Token = "0x2000360")]
	private class BackgroundPositionXProperty : ResolvedBackgroundPositionProperty
	{

		[Token(Token = "0x17000733")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76A40", Offset = "0x1B76A40", Length = "0x8")]
			[Token(Token = "0x6001AA7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000731")]
		public virtual string Name
		{
			[Address(RVA = "0x1B769C0", Offset = "0x1B769C0", Length = "0x40")]
			[Token(Token = "0x6001AA5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000732")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76A00", Offset = "0x1B76A00", Length = "0x40")]
			[Token(Token = "0x6001AA6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B00", Offset = "0x1B75B00", Length = "0x4")]
		[Token(Token = "0x6001AAA")]
		public BackgroundPositionXProperty() { }

		[Address(RVA = "0x1B76A40", Offset = "0x1B76A40", Length = "0x8")]
		[Token(Token = "0x6001AA7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B769C0", Offset = "0x1B769C0", Length = "0x40")]
		[Token(Token = "0x6001AA5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76A00", Offset = "0x1B76A00", Length = "0x40")]
		[Token(Token = "0x6001AA6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B76A48", Offset = "0x1B76A48", Length = "0xAC")]
		[Token(Token = "0x6001AA8")]
		public virtual BackgroundPosition GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76AF4", Offset = "0x1B76AF4", Length = "0x38")]
		[Token(Token = "0x6001AA9")]
		public virtual void SetValue(ref ResolvedStyleAccess container, BackgroundPosition value) { }

	}

	[Token(Token = "0x2000361")]
	private class BackgroundPositionYProperty : ResolvedBackgroundPositionProperty
	{

		[Token(Token = "0x17000736")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76BF4", Offset = "0x1B76BF4", Length = "0x8")]
			[Token(Token = "0x6001AAD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000734")]
		public virtual string Name
		{
			[Address(RVA = "0x1B76B74", Offset = "0x1B76B74", Length = "0x40")]
			[Token(Token = "0x6001AAB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000735")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76BB4", Offset = "0x1B76BB4", Length = "0x40")]
			[Token(Token = "0x6001AAC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B04", Offset = "0x1B75B04", Length = "0x4")]
		[Token(Token = "0x6001AB0")]
		public BackgroundPositionYProperty() { }

		[Address(RVA = "0x1B76BF4", Offset = "0x1B76BF4", Length = "0x8")]
		[Token(Token = "0x6001AAD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B76B74", Offset = "0x1B76B74", Length = "0x40")]
		[Token(Token = "0x6001AAB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76BB4", Offset = "0x1B76BB4", Length = "0x40")]
		[Token(Token = "0x6001AAC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B76BFC", Offset = "0x1B76BFC", Length = "0xAC")]
		[Token(Token = "0x6001AAE")]
		public virtual BackgroundPosition GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76CA8", Offset = "0x1B76CA8", Length = "0x38")]
		[Token(Token = "0x6001AAF")]
		public virtual void SetValue(ref ResolvedStyleAccess container, BackgroundPosition value) { }

	}

	[Token(Token = "0x2000362")]
	private class BackgroundRepeatProperty : ResolvedBackgroundRepeatProperty
	{

		[Token(Token = "0x17000739")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76D60", Offset = "0x1B76D60", Length = "0x8")]
			[Token(Token = "0x6001AB3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000737")]
		public virtual string Name
		{
			[Address(RVA = "0x1B76CE0", Offset = "0x1B76CE0", Length = "0x40")]
			[Token(Token = "0x6001AB1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000738")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76D20", Offset = "0x1B76D20", Length = "0x40")]
			[Token(Token = "0x6001AB2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B08", Offset = "0x1B75B08", Length = "0x4")]
		[Token(Token = "0x6001AB6")]
		public BackgroundRepeatProperty() { }

		[Address(RVA = "0x1B76D60", Offset = "0x1B76D60", Length = "0x8")]
		[Token(Token = "0x6001AB3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B76CE0", Offset = "0x1B76CE0", Length = "0x40")]
		[Token(Token = "0x6001AB1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76D20", Offset = "0x1B76D20", Length = "0x40")]
		[Token(Token = "0x6001AB2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B76D68", Offset = "0x1B76D68", Length = "0xA4")]
		[Token(Token = "0x6001AB4")]
		public virtual BackgroundRepeat GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76E0C", Offset = "0x1B76E0C", Length = "0x38")]
		[Token(Token = "0x6001AB5")]
		public virtual void SetValue(ref ResolvedStyleAccess container, BackgroundRepeat value) { }

	}

	[Token(Token = "0x2000363")]
	private class BackgroundSizeProperty : ResolvedBackgroundSizeProperty
	{

		[Token(Token = "0x1700073C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B76F0C", Offset = "0x1B76F0C", Length = "0x8")]
			[Token(Token = "0x6001AB9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700073A")]
		public virtual string Name
		{
			[Address(RVA = "0x1B76E8C", Offset = "0x1B76E8C", Length = "0x40")]
			[Token(Token = "0x6001AB7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700073B")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B76ECC", Offset = "0x1B76ECC", Length = "0x40")]
			[Token(Token = "0x6001AB8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B0C", Offset = "0x1B75B0C", Length = "0x4")]
		[Token(Token = "0x6001ABC")]
		public BackgroundSizeProperty() { }

		[Address(RVA = "0x1B76F0C", Offset = "0x1B76F0C", Length = "0x8")]
		[Token(Token = "0x6001AB9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B76E8C", Offset = "0x1B76E8C", Length = "0x40")]
		[Token(Token = "0x6001AB7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B76ECC", Offset = "0x1B76ECC", Length = "0x40")]
		[Token(Token = "0x6001AB8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B76F14", Offset = "0x1B76F14", Length = "0xC8")]
		[Token(Token = "0x6001ABA")]
		public virtual BackgroundSize GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B76FDC", Offset = "0x1B76FDC", Length = "0x38")]
		[Token(Token = "0x6001ABB")]
		public virtual void SetValue(ref ResolvedStyleAccess container, BackgroundSize value) { }

	}

	[Token(Token = "0x2000364")]
	private class BorderBottomColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x1700073F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B770DC", Offset = "0x1B770DC", Length = "0x8")]
			[Token(Token = "0x6001ABF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700073D")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7705C", Offset = "0x1B7705C", Length = "0x40")]
			[Token(Token = "0x6001ABD")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700073E")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7709C", Offset = "0x1B7709C", Length = "0x40")]
			[Token(Token = "0x6001ABE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B10", Offset = "0x1B75B10", Length = "0x4")]
		[Token(Token = "0x6001AC2")]
		public BorderBottomColorProperty() { }

		[Address(RVA = "0x1B770DC", Offset = "0x1B770DC", Length = "0x8")]
		[Token(Token = "0x6001ABF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7705C", Offset = "0x1B7705C", Length = "0x40")]
		[Token(Token = "0x6001ABD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7709C", Offset = "0x1B7709C", Length = "0x40")]
		[Token(Token = "0x6001ABE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B770E4", Offset = "0x1B770E4", Length = "0xA4")]
		[Token(Token = "0x6001AC0")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77188", Offset = "0x1B77188", Length = "0x38")]
		[Token(Token = "0x6001AC1")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x2000365")]
	private class BorderBottomLeftRadiusProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000742")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77240", Offset = "0x1B77240", Length = "0x8")]
			[Token(Token = "0x6001AC5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000740")]
		public virtual string Name
		{
			[Address(RVA = "0x1B771C0", Offset = "0x1B771C0", Length = "0x40")]
			[Token(Token = "0x6001AC3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000741")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77200", Offset = "0x1B77200", Length = "0x40")]
			[Token(Token = "0x6001AC4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B14", Offset = "0x1B75B14", Length = "0x4")]
		[Token(Token = "0x6001AC8")]
		public BorderBottomLeftRadiusProperty() { }

		[Address(RVA = "0x1B77240", Offset = "0x1B77240", Length = "0x8")]
		[Token(Token = "0x6001AC5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B771C0", Offset = "0x1B771C0", Length = "0x40")]
		[Token(Token = "0x6001AC3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77200", Offset = "0x1B77200", Length = "0x40")]
		[Token(Token = "0x6001AC4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77248", Offset = "0x1B77248", Length = "0xA4")]
		[Token(Token = "0x6001AC6")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B772EC", Offset = "0x1B772EC", Length = "0x38")]
		[Token(Token = "0x6001AC7")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000366")]
	private class BorderBottomRightRadiusProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000745")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B773EC", Offset = "0x1B773EC", Length = "0x8")]
			[Token(Token = "0x6001ACB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000743")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7736C", Offset = "0x1B7736C", Length = "0x40")]
			[Token(Token = "0x6001AC9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000744")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B773AC", Offset = "0x1B773AC", Length = "0x40")]
			[Token(Token = "0x6001ACA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B18", Offset = "0x1B75B18", Length = "0x4")]
		[Token(Token = "0x6001ACE")]
		public BorderBottomRightRadiusProperty() { }

		[Address(RVA = "0x1B773EC", Offset = "0x1B773EC", Length = "0x8")]
		[Token(Token = "0x6001ACB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7736C", Offset = "0x1B7736C", Length = "0x40")]
		[Token(Token = "0x6001AC9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B773AC", Offset = "0x1B773AC", Length = "0x40")]
		[Token(Token = "0x6001ACA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B773F4", Offset = "0x1B773F4", Length = "0xA4")]
		[Token(Token = "0x6001ACC")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77498", Offset = "0x1B77498", Length = "0x38")]
		[Token(Token = "0x6001ACD")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000367")]
	private class BorderBottomWidthProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000748")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77550", Offset = "0x1B77550", Length = "0x8")]
			[Token(Token = "0x6001AD1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000746")]
		public virtual string Name
		{
			[Address(RVA = "0x1B774D0", Offset = "0x1B774D0", Length = "0x40")]
			[Token(Token = "0x6001ACF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000747")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77510", Offset = "0x1B77510", Length = "0x40")]
			[Token(Token = "0x6001AD0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B1C", Offset = "0x1B75B1C", Length = "0x4")]
		[Token(Token = "0x6001AD4")]
		public BorderBottomWidthProperty() { }

		[Address(RVA = "0x1B77550", Offset = "0x1B77550", Length = "0x8")]
		[Token(Token = "0x6001AD1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B774D0", Offset = "0x1B774D0", Length = "0x40")]
		[Token(Token = "0x6001ACF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77510", Offset = "0x1B77510", Length = "0x40")]
		[Token(Token = "0x6001AD0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77558", Offset = "0x1B77558", Length = "0xA4")]
		[Token(Token = "0x6001AD2")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B775FC", Offset = "0x1B775FC", Length = "0x38")]
		[Token(Token = "0x6001AD3")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000368")]
	private class BorderLeftColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x1700074B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B776B4", Offset = "0x1B776B4", Length = "0x8")]
			[Token(Token = "0x6001AD7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000749")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77634", Offset = "0x1B77634", Length = "0x40")]
			[Token(Token = "0x6001AD5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700074A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77674", Offset = "0x1B77674", Length = "0x40")]
			[Token(Token = "0x6001AD6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B20", Offset = "0x1B75B20", Length = "0x4")]
		[Token(Token = "0x6001ADA")]
		public BorderLeftColorProperty() { }

		[Address(RVA = "0x1B776B4", Offset = "0x1B776B4", Length = "0x8")]
		[Token(Token = "0x6001AD7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77634", Offset = "0x1B77634", Length = "0x40")]
		[Token(Token = "0x6001AD5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77674", Offset = "0x1B77674", Length = "0x40")]
		[Token(Token = "0x6001AD6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B776BC", Offset = "0x1B776BC", Length = "0xA4")]
		[Token(Token = "0x6001AD8")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77760", Offset = "0x1B77760", Length = "0x38")]
		[Token(Token = "0x6001AD9")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x2000369")]
	private class BorderLeftWidthProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700074E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77818", Offset = "0x1B77818", Length = "0x8")]
			[Token(Token = "0x6001ADD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700074C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77798", Offset = "0x1B77798", Length = "0x40")]
			[Token(Token = "0x6001ADB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700074D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B777D8", Offset = "0x1B777D8", Length = "0x40")]
			[Token(Token = "0x6001ADC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B24", Offset = "0x1B75B24", Length = "0x4")]
		[Token(Token = "0x6001AE0")]
		public BorderLeftWidthProperty() { }

		[Address(RVA = "0x1B77818", Offset = "0x1B77818", Length = "0x8")]
		[Token(Token = "0x6001ADD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77798", Offset = "0x1B77798", Length = "0x40")]
		[Token(Token = "0x6001ADB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B777D8", Offset = "0x1B777D8", Length = "0x40")]
		[Token(Token = "0x6001ADC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77820", Offset = "0x1B77820", Length = "0xA4")]
		[Token(Token = "0x6001ADE")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B778C4", Offset = "0x1B778C4", Length = "0x38")]
		[Token(Token = "0x6001ADF")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200036A")]
	private class BorderRightColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x17000751")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7797C", Offset = "0x1B7797C", Length = "0x8")]
			[Token(Token = "0x6001AE3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700074F")]
		public virtual string Name
		{
			[Address(RVA = "0x1B778FC", Offset = "0x1B778FC", Length = "0x40")]
			[Token(Token = "0x6001AE1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000750")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7793C", Offset = "0x1B7793C", Length = "0x40")]
			[Token(Token = "0x6001AE2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B28", Offset = "0x1B75B28", Length = "0x4")]
		[Token(Token = "0x6001AE6")]
		public BorderRightColorProperty() { }

		[Address(RVA = "0x1B7797C", Offset = "0x1B7797C", Length = "0x8")]
		[Token(Token = "0x6001AE3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B778FC", Offset = "0x1B778FC", Length = "0x40")]
		[Token(Token = "0x6001AE1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7793C", Offset = "0x1B7793C", Length = "0x40")]
		[Token(Token = "0x6001AE2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77984", Offset = "0x1B77984", Length = "0xA4")]
		[Token(Token = "0x6001AE4")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77A28", Offset = "0x1B77A28", Length = "0x38")]
		[Token(Token = "0x6001AE5")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x200036B")]
	private class BorderRightWidthProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000754")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77AE0", Offset = "0x1B77AE0", Length = "0x8")]
			[Token(Token = "0x6001AE9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000752")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77A60", Offset = "0x1B77A60", Length = "0x40")]
			[Token(Token = "0x6001AE7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000753")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77AA0", Offset = "0x1B77AA0", Length = "0x40")]
			[Token(Token = "0x6001AE8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B2C", Offset = "0x1B75B2C", Length = "0x4")]
		[Token(Token = "0x6001AEC")]
		public BorderRightWidthProperty() { }

		[Address(RVA = "0x1B77AE0", Offset = "0x1B77AE0", Length = "0x8")]
		[Token(Token = "0x6001AE9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77A60", Offset = "0x1B77A60", Length = "0x40")]
		[Token(Token = "0x6001AE7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77AA0", Offset = "0x1B77AA0", Length = "0x40")]
		[Token(Token = "0x6001AE8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77AE8", Offset = "0x1B77AE8", Length = "0xA4")]
		[Token(Token = "0x6001AEA")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77B8C", Offset = "0x1B77B8C", Length = "0x38")]
		[Token(Token = "0x6001AEB")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200036C")]
	private class BorderTopColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x17000757")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77C44", Offset = "0x1B77C44", Length = "0x8")]
			[Token(Token = "0x6001AEF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000755")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77BC4", Offset = "0x1B77BC4", Length = "0x40")]
			[Token(Token = "0x6001AED")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000756")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77C04", Offset = "0x1B77C04", Length = "0x40")]
			[Token(Token = "0x6001AEE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B30", Offset = "0x1B75B30", Length = "0x4")]
		[Token(Token = "0x6001AF2")]
		public BorderTopColorProperty() { }

		[Address(RVA = "0x1B77C44", Offset = "0x1B77C44", Length = "0x8")]
		[Token(Token = "0x6001AEF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77BC4", Offset = "0x1B77BC4", Length = "0x40")]
		[Token(Token = "0x6001AED")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77C04", Offset = "0x1B77C04", Length = "0x40")]
		[Token(Token = "0x6001AEE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77C4C", Offset = "0x1B77C4C", Length = "0xA4")]
		[Token(Token = "0x6001AF0")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77CF0", Offset = "0x1B77CF0", Length = "0x38")]
		[Token(Token = "0x6001AF1")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x200036D")]
	private class BorderTopLeftRadiusProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700075A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77DA8", Offset = "0x1B77DA8", Length = "0x8")]
			[Token(Token = "0x6001AF5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000758")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77D28", Offset = "0x1B77D28", Length = "0x40")]
			[Token(Token = "0x6001AF3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000759")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77D68", Offset = "0x1B77D68", Length = "0x40")]
			[Token(Token = "0x6001AF4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B34", Offset = "0x1B75B34", Length = "0x4")]
		[Token(Token = "0x6001AF8")]
		public BorderTopLeftRadiusProperty() { }

		[Address(RVA = "0x1B77DA8", Offset = "0x1B77DA8", Length = "0x8")]
		[Token(Token = "0x6001AF5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77D28", Offset = "0x1B77D28", Length = "0x40")]
		[Token(Token = "0x6001AF3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77D68", Offset = "0x1B77D68", Length = "0x40")]
		[Token(Token = "0x6001AF4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77DB0", Offset = "0x1B77DB0", Length = "0xA4")]
		[Token(Token = "0x6001AF6")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77E54", Offset = "0x1B77E54", Length = "0x38")]
		[Token(Token = "0x6001AF7")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200036E")]
	private class BorderTopRightRadiusProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700075D")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B77F0C", Offset = "0x1B77F0C", Length = "0x8")]
			[Token(Token = "0x6001AFB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700075B")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77E8C", Offset = "0x1B77E8C", Length = "0x40")]
			[Token(Token = "0x6001AF9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700075C")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B77ECC", Offset = "0x1B77ECC", Length = "0x40")]
			[Token(Token = "0x6001AFA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B38", Offset = "0x1B75B38", Length = "0x4")]
		[Token(Token = "0x6001AFE")]
		public BorderTopRightRadiusProperty() { }

		[Address(RVA = "0x1B77F0C", Offset = "0x1B77F0C", Length = "0x8")]
		[Token(Token = "0x6001AFB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77E8C", Offset = "0x1B77E8C", Length = "0x40")]
		[Token(Token = "0x6001AF9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B77ECC", Offset = "0x1B77ECC", Length = "0x40")]
		[Token(Token = "0x6001AFA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B77F14", Offset = "0x1B77F14", Length = "0xA4")]
		[Token(Token = "0x6001AFC")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B77FB8", Offset = "0x1B77FB8", Length = "0x38")]
		[Token(Token = "0x6001AFD")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200036F")]
	private class BorderTopWidthProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000760")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78070", Offset = "0x1B78070", Length = "0x8")]
			[Token(Token = "0x6001B01")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700075E")]
		public virtual string Name
		{
			[Address(RVA = "0x1B77FF0", Offset = "0x1B77FF0", Length = "0x40")]
			[Token(Token = "0x6001AFF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700075F")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78030", Offset = "0x1B78030", Length = "0x40")]
			[Token(Token = "0x6001B00")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B3C", Offset = "0x1B75B3C", Length = "0x4")]
		[Token(Token = "0x6001B04")]
		public BorderTopWidthProperty() { }

		[Address(RVA = "0x1B78070", Offset = "0x1B78070", Length = "0x8")]
		[Token(Token = "0x6001B01")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B77FF0", Offset = "0x1B77FF0", Length = "0x40")]
		[Token(Token = "0x6001AFF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78030", Offset = "0x1B78030", Length = "0x40")]
		[Token(Token = "0x6001B00")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78078", Offset = "0x1B78078", Length = "0xA4")]
		[Token(Token = "0x6001B02")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7811C", Offset = "0x1B7811C", Length = "0x38")]
		[Token(Token = "0x6001B03")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000370")]
	private class BottomProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000763")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B781D4", Offset = "0x1B781D4", Length = "0x8")]
			[Token(Token = "0x6001B07")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000761")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78154", Offset = "0x1B78154", Length = "0x40")]
			[Token(Token = "0x6001B05")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000762")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78194", Offset = "0x1B78194", Length = "0x40")]
			[Token(Token = "0x6001B06")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B40", Offset = "0x1B75B40", Length = "0x4")]
		[Token(Token = "0x6001B0A")]
		public BottomProperty() { }

		[Address(RVA = "0x1B781D4", Offset = "0x1B781D4", Length = "0x8")]
		[Token(Token = "0x6001B07")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78154", Offset = "0x1B78154", Length = "0x40")]
		[Token(Token = "0x6001B05")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78194", Offset = "0x1B78194", Length = "0x40")]
		[Token(Token = "0x6001B06")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B781DC", Offset = "0x1B781DC", Length = "0xA4")]
		[Token(Token = "0x6001B08")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78280", Offset = "0x1B78280", Length = "0x38")]
		[Token(Token = "0x6001B09")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000371")]
	private class ColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x17000766")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78338", Offset = "0x1B78338", Length = "0x8")]
			[Token(Token = "0x6001B0D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000764")]
		public virtual string Name
		{
			[Address(RVA = "0x1B782B8", Offset = "0x1B782B8", Length = "0x40")]
			[Token(Token = "0x6001B0B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000765")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B782F8", Offset = "0x1B782F8", Length = "0x40")]
			[Token(Token = "0x6001B0C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B44", Offset = "0x1B75B44", Length = "0x4")]
		[Token(Token = "0x6001B10")]
		public ColorProperty() { }

		[Address(RVA = "0x1B78338", Offset = "0x1B78338", Length = "0x8")]
		[Token(Token = "0x6001B0D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B782B8", Offset = "0x1B782B8", Length = "0x40")]
		[Token(Token = "0x6001B0B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B782F8", Offset = "0x1B782F8", Length = "0x40")]
		[Token(Token = "0x6001B0C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78340", Offset = "0x1B78340", Length = "0xA4")]
		[Token(Token = "0x6001B0E")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B783E4", Offset = "0x1B783E4", Length = "0x38")]
		[Token(Token = "0x6001B0F")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x2000372")]
	private class DisplayProperty : ResolvedEnumProperty<DisplayStyle>
	{

		[Token(Token = "0x17000769")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7849C", Offset = "0x1B7849C", Length = "0x8")]
			[Token(Token = "0x6001B13")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000767")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7841C", Offset = "0x1B7841C", Length = "0x40")]
			[Token(Token = "0x6001B11")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000768")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7845C", Offset = "0x1B7845C", Length = "0x40")]
			[Token(Token = "0x6001B12")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B48", Offset = "0x1B75B48", Length = "0x48")]
		[Token(Token = "0x6001B16")]
		public DisplayProperty() { }

		[Address(RVA = "0x1B7849C", Offset = "0x1B7849C", Length = "0x8")]
		[Token(Token = "0x6001B13")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7841C", Offset = "0x1B7841C", Length = "0x40")]
		[Token(Token = "0x6001B11")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7845C", Offset = "0x1B7845C", Length = "0x40")]
		[Token(Token = "0x6001B12")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B784A4", Offset = "0x1B784A4", Length = "0xA4")]
		[Token(Token = "0x6001B14")]
		public virtual DisplayStyle GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78548", Offset = "0x1B78548", Length = "0x38")]
		[Token(Token = "0x6001B15")]
		public virtual void SetValue(ref ResolvedStyleAccess container, DisplayStyle value) { }

	}

	[Token(Token = "0x2000373")]
	private class FlexBasisProperty : ResolvedStyleFloatProperty
	{

		[Token(Token = "0x1700076C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78600", Offset = "0x1B78600", Length = "0x8")]
			[Token(Token = "0x6001B19")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700076A")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78580", Offset = "0x1B78580", Length = "0x40")]
			[Token(Token = "0x6001B17")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700076B")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B785C0", Offset = "0x1B785C0", Length = "0x40")]
			[Token(Token = "0x6001B18")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B90", Offset = "0x1B75B90", Length = "0x4")]
		[Token(Token = "0x6001B1C")]
		public FlexBasisProperty() { }

		[Address(RVA = "0x1B78600", Offset = "0x1B78600", Length = "0x8")]
		[Token(Token = "0x6001B19")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78580", Offset = "0x1B78580", Length = "0x40")]
		[Token(Token = "0x6001B17")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B785C0", Offset = "0x1B785C0", Length = "0x40")]
		[Token(Token = "0x6001B18")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78608", Offset = "0x1B78608", Length = "0xA4")]
		[Token(Token = "0x6001B1A")]
		public virtual StyleFloat GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B786AC", Offset = "0x1B786AC", Length = "0x38")]
		[Token(Token = "0x6001B1B")]
		public virtual void SetValue(ref ResolvedStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x2000374")]
	private class FlexDirectionProperty : ResolvedEnumProperty<FlexDirection>
	{

		[Token(Token = "0x1700076F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B787AC", Offset = "0x1B787AC", Length = "0x8")]
			[Token(Token = "0x6001B1F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700076D")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7872C", Offset = "0x1B7872C", Length = "0x40")]
			[Token(Token = "0x6001B1D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700076E")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7876C", Offset = "0x1B7876C", Length = "0x40")]
			[Token(Token = "0x6001B1E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75B94", Offset = "0x1B75B94", Length = "0x48")]
		[Token(Token = "0x6001B22")]
		public FlexDirectionProperty() { }

		[Address(RVA = "0x1B787AC", Offset = "0x1B787AC", Length = "0x8")]
		[Token(Token = "0x6001B1F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7872C", Offset = "0x1B7872C", Length = "0x40")]
		[Token(Token = "0x6001B1D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7876C", Offset = "0x1B7876C", Length = "0x40")]
		[Token(Token = "0x6001B1E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B787B4", Offset = "0x1B787B4", Length = "0xA4")]
		[Token(Token = "0x6001B20")]
		public virtual FlexDirection GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78858", Offset = "0x1B78858", Length = "0x38")]
		[Token(Token = "0x6001B21")]
		public virtual void SetValue(ref ResolvedStyleAccess container, FlexDirection value) { }

	}

	[Token(Token = "0x2000375")]
	private class FlexGrowProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000772")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78910", Offset = "0x1B78910", Length = "0x8")]
			[Token(Token = "0x6001B25")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000770")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78890", Offset = "0x1B78890", Length = "0x40")]
			[Token(Token = "0x6001B23")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000771")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B788D0", Offset = "0x1B788D0", Length = "0x40")]
			[Token(Token = "0x6001B24")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75BDC", Offset = "0x1B75BDC", Length = "0x4")]
		[Token(Token = "0x6001B28")]
		public FlexGrowProperty() { }

		[Address(RVA = "0x1B78910", Offset = "0x1B78910", Length = "0x8")]
		[Token(Token = "0x6001B25")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78890", Offset = "0x1B78890", Length = "0x40")]
		[Token(Token = "0x6001B23")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B788D0", Offset = "0x1B788D0", Length = "0x40")]
		[Token(Token = "0x6001B24")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78918", Offset = "0x1B78918", Length = "0xA4")]
		[Token(Token = "0x6001B26")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B789BC", Offset = "0x1B789BC", Length = "0x38")]
		[Token(Token = "0x6001B27")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000376")]
	private class FlexShrinkProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000775")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78A74", Offset = "0x1B78A74", Length = "0x8")]
			[Token(Token = "0x6001B2B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000773")]
		public virtual string Name
		{
			[Address(RVA = "0x1B789F4", Offset = "0x1B789F4", Length = "0x40")]
			[Token(Token = "0x6001B29")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000774")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78A34", Offset = "0x1B78A34", Length = "0x40")]
			[Token(Token = "0x6001B2A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75BE0", Offset = "0x1B75BE0", Length = "0x4")]
		[Token(Token = "0x6001B2E")]
		public FlexShrinkProperty() { }

		[Address(RVA = "0x1B78A74", Offset = "0x1B78A74", Length = "0x8")]
		[Token(Token = "0x6001B2B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B789F4", Offset = "0x1B789F4", Length = "0x40")]
		[Token(Token = "0x6001B29")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78A34", Offset = "0x1B78A34", Length = "0x40")]
		[Token(Token = "0x6001B2A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78A7C", Offset = "0x1B78A7C", Length = "0xA4")]
		[Token(Token = "0x6001B2C")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78B20", Offset = "0x1B78B20", Length = "0x38")]
		[Token(Token = "0x6001B2D")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000377")]
	private class FlexWrapProperty : ResolvedEnumProperty<Wrap>
	{

		[Token(Token = "0x17000778")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78BD8", Offset = "0x1B78BD8", Length = "0x8")]
			[Token(Token = "0x6001B31")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000776")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78B58", Offset = "0x1B78B58", Length = "0x40")]
			[Token(Token = "0x6001B2F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000777")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78B98", Offset = "0x1B78B98", Length = "0x40")]
			[Token(Token = "0x6001B30")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75BE4", Offset = "0x1B75BE4", Length = "0x48")]
		[Token(Token = "0x6001B34")]
		public FlexWrapProperty() { }

		[Address(RVA = "0x1B78BD8", Offset = "0x1B78BD8", Length = "0x8")]
		[Token(Token = "0x6001B31")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78B58", Offset = "0x1B78B58", Length = "0x40")]
		[Token(Token = "0x6001B2F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78B98", Offset = "0x1B78B98", Length = "0x40")]
		[Token(Token = "0x6001B30")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78BE0", Offset = "0x1B78BE0", Length = "0xA4")]
		[Token(Token = "0x6001B32")]
		public virtual Wrap GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78C84", Offset = "0x1B78C84", Length = "0x38")]
		[Token(Token = "0x6001B33")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Wrap value) { }

	}

	[Token(Token = "0x2000378")]
	private class FontSizeProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700077B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78D3C", Offset = "0x1B78D3C", Length = "0x8")]
			[Token(Token = "0x6001B37")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000779")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78CBC", Offset = "0x1B78CBC", Length = "0x40")]
			[Token(Token = "0x6001B35")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700077A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78CFC", Offset = "0x1B78CFC", Length = "0x40")]
			[Token(Token = "0x6001B36")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C2C", Offset = "0x1B75C2C", Length = "0x4")]
		[Token(Token = "0x6001B3A")]
		public FontSizeProperty() { }

		[Address(RVA = "0x1B78D3C", Offset = "0x1B78D3C", Length = "0x8")]
		[Token(Token = "0x6001B37")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78CBC", Offset = "0x1B78CBC", Length = "0x40")]
		[Token(Token = "0x6001B35")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78CFC", Offset = "0x1B78CFC", Length = "0x40")]
		[Token(Token = "0x6001B36")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78D44", Offset = "0x1B78D44", Length = "0xA4")]
		[Token(Token = "0x6001B38")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78DE8", Offset = "0x1B78DE8", Length = "0x38")]
		[Token(Token = "0x6001B39")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000379")]
	private class HeightProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700077E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B78EA0", Offset = "0x1B78EA0", Length = "0x8")]
			[Token(Token = "0x6001B3D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700077C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78E20", Offset = "0x1B78E20", Length = "0x40")]
			[Token(Token = "0x6001B3B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700077D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78E60", Offset = "0x1B78E60", Length = "0x40")]
			[Token(Token = "0x6001B3C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C30", Offset = "0x1B75C30", Length = "0x4")]
		[Token(Token = "0x6001B40")]
		public HeightProperty() { }

		[Address(RVA = "0x1B78EA0", Offset = "0x1B78EA0", Length = "0x8")]
		[Token(Token = "0x6001B3D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78E20", Offset = "0x1B78E20", Length = "0x40")]
		[Token(Token = "0x6001B3B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78E60", Offset = "0x1B78E60", Length = "0x40")]
		[Token(Token = "0x6001B3C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B78EA8", Offset = "0x1B78EA8", Length = "0xA4")]
		[Token(Token = "0x6001B3E")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B78F4C", Offset = "0x1B78F4C", Length = "0x38")]
		[Token(Token = "0x6001B3F")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200037A")]
	private class JustifyContentProperty : ResolvedEnumProperty<Justify>
	{

		[Token(Token = "0x17000781")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79004", Offset = "0x1B79004", Length = "0x8")]
			[Token(Token = "0x6001B43")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700077F")]
		public virtual string Name
		{
			[Address(RVA = "0x1B78F84", Offset = "0x1B78F84", Length = "0x40")]
			[Token(Token = "0x6001B41")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000780")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B78FC4", Offset = "0x1B78FC4", Length = "0x40")]
			[Token(Token = "0x6001B42")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C34", Offset = "0x1B75C34", Length = "0x48")]
		[Token(Token = "0x6001B46")]
		public JustifyContentProperty() { }

		[Address(RVA = "0x1B79004", Offset = "0x1B79004", Length = "0x8")]
		[Token(Token = "0x6001B43")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B78F84", Offset = "0x1B78F84", Length = "0x40")]
		[Token(Token = "0x6001B41")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B78FC4", Offset = "0x1B78FC4", Length = "0x40")]
		[Token(Token = "0x6001B42")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7900C", Offset = "0x1B7900C", Length = "0xA4")]
		[Token(Token = "0x6001B44")]
		public virtual Justify GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B790B0", Offset = "0x1B790B0", Length = "0x38")]
		[Token(Token = "0x6001B45")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Justify value) { }

	}

	[Token(Token = "0x200037B")]
	private class LeftProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000784")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79168", Offset = "0x1B79168", Length = "0x8")]
			[Token(Token = "0x6001B49")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000782")]
		public virtual string Name
		{
			[Address(RVA = "0x1B790E8", Offset = "0x1B790E8", Length = "0x40")]
			[Token(Token = "0x6001B47")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000783")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79128", Offset = "0x1B79128", Length = "0x40")]
			[Token(Token = "0x6001B48")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C7C", Offset = "0x1B75C7C", Length = "0x4")]
		[Token(Token = "0x6001B4C")]
		public LeftProperty() { }

		[Address(RVA = "0x1B79168", Offset = "0x1B79168", Length = "0x8")]
		[Token(Token = "0x6001B49")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B790E8", Offset = "0x1B790E8", Length = "0x40")]
		[Token(Token = "0x6001B47")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79128", Offset = "0x1B79128", Length = "0x40")]
		[Token(Token = "0x6001B48")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79170", Offset = "0x1B79170", Length = "0xA4")]
		[Token(Token = "0x6001B4A")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79214", Offset = "0x1B79214", Length = "0x38")]
		[Token(Token = "0x6001B4B")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200037C")]
	private class LetterSpacingProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000787")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B792CC", Offset = "0x1B792CC", Length = "0x8")]
			[Token(Token = "0x6001B4F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000785")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7924C", Offset = "0x1B7924C", Length = "0x40")]
			[Token(Token = "0x6001B4D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000786")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7928C", Offset = "0x1B7928C", Length = "0x40")]
			[Token(Token = "0x6001B4E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C80", Offset = "0x1B75C80", Length = "0x4")]
		[Token(Token = "0x6001B52")]
		public LetterSpacingProperty() { }

		[Address(RVA = "0x1B792CC", Offset = "0x1B792CC", Length = "0x8")]
		[Token(Token = "0x6001B4F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7924C", Offset = "0x1B7924C", Length = "0x40")]
		[Token(Token = "0x6001B4D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7928C", Offset = "0x1B7928C", Length = "0x40")]
		[Token(Token = "0x6001B4E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B792D4", Offset = "0x1B792D4", Length = "0xA4")]
		[Token(Token = "0x6001B50")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79378", Offset = "0x1B79378", Length = "0x38")]
		[Token(Token = "0x6001B51")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200037D")]
	private class MarginBottomProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700078A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79430", Offset = "0x1B79430", Length = "0x8")]
			[Token(Token = "0x6001B55")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000788")]
		public virtual string Name
		{
			[Address(RVA = "0x1B793B0", Offset = "0x1B793B0", Length = "0x40")]
			[Token(Token = "0x6001B53")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000789")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B793F0", Offset = "0x1B793F0", Length = "0x40")]
			[Token(Token = "0x6001B54")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C84", Offset = "0x1B75C84", Length = "0x4")]
		[Token(Token = "0x6001B58")]
		public MarginBottomProperty() { }

		[Address(RVA = "0x1B79430", Offset = "0x1B79430", Length = "0x8")]
		[Token(Token = "0x6001B55")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B793B0", Offset = "0x1B793B0", Length = "0x40")]
		[Token(Token = "0x6001B53")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B793F0", Offset = "0x1B793F0", Length = "0x40")]
		[Token(Token = "0x6001B54")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79438", Offset = "0x1B79438", Length = "0xA4")]
		[Token(Token = "0x6001B56")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B794DC", Offset = "0x1B794DC", Length = "0x38")]
		[Token(Token = "0x6001B57")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200037E")]
	private class MarginLeftProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700078D")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79594", Offset = "0x1B79594", Length = "0x8")]
			[Token(Token = "0x6001B5B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700078B")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79514", Offset = "0x1B79514", Length = "0x40")]
			[Token(Token = "0x6001B59")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700078C")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79554", Offset = "0x1B79554", Length = "0x40")]
			[Token(Token = "0x6001B5A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C88", Offset = "0x1B75C88", Length = "0x4")]
		[Token(Token = "0x6001B5E")]
		public MarginLeftProperty() { }

		[Address(RVA = "0x1B79594", Offset = "0x1B79594", Length = "0x8")]
		[Token(Token = "0x6001B5B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79514", Offset = "0x1B79514", Length = "0x40")]
		[Token(Token = "0x6001B59")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79554", Offset = "0x1B79554", Length = "0x40")]
		[Token(Token = "0x6001B5A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7959C", Offset = "0x1B7959C", Length = "0xA4")]
		[Token(Token = "0x6001B5C")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79640", Offset = "0x1B79640", Length = "0x38")]
		[Token(Token = "0x6001B5D")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200037F")]
	private class MarginRightProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000790")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B796F8", Offset = "0x1B796F8", Length = "0x8")]
			[Token(Token = "0x6001B61")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700078E")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79678", Offset = "0x1B79678", Length = "0x40")]
			[Token(Token = "0x6001B5F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700078F")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B796B8", Offset = "0x1B796B8", Length = "0x40")]
			[Token(Token = "0x6001B60")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C8C", Offset = "0x1B75C8C", Length = "0x4")]
		[Token(Token = "0x6001B64")]
		public MarginRightProperty() { }

		[Address(RVA = "0x1B796F8", Offset = "0x1B796F8", Length = "0x8")]
		[Token(Token = "0x6001B61")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79678", Offset = "0x1B79678", Length = "0x40")]
		[Token(Token = "0x6001B5F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B796B8", Offset = "0x1B796B8", Length = "0x40")]
		[Token(Token = "0x6001B60")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79700", Offset = "0x1B79700", Length = "0xA4")]
		[Token(Token = "0x6001B62")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B797A4", Offset = "0x1B797A4", Length = "0x38")]
		[Token(Token = "0x6001B63")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000380")]
	private class MarginTopProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000793")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7985C", Offset = "0x1B7985C", Length = "0x8")]
			[Token(Token = "0x6001B67")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000791")]
		public virtual string Name
		{
			[Address(RVA = "0x1B797DC", Offset = "0x1B797DC", Length = "0x40")]
			[Token(Token = "0x6001B65")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000792")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7981C", Offset = "0x1B7981C", Length = "0x40")]
			[Token(Token = "0x6001B66")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C90", Offset = "0x1B75C90", Length = "0x4")]
		[Token(Token = "0x6001B6A")]
		public MarginTopProperty() { }

		[Address(RVA = "0x1B7985C", Offset = "0x1B7985C", Length = "0x8")]
		[Token(Token = "0x6001B67")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B797DC", Offset = "0x1B797DC", Length = "0x40")]
		[Token(Token = "0x6001B65")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7981C", Offset = "0x1B7981C", Length = "0x40")]
		[Token(Token = "0x6001B66")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79864", Offset = "0x1B79864", Length = "0xA4")]
		[Token(Token = "0x6001B68")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79908", Offset = "0x1B79908", Length = "0x38")]
		[Token(Token = "0x6001B69")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000381")]
	private class MaxHeightProperty : ResolvedStyleFloatProperty
	{

		[Token(Token = "0x17000796")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B799C0", Offset = "0x1B799C0", Length = "0x8")]
			[Token(Token = "0x6001B6D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000794")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79940", Offset = "0x1B79940", Length = "0x40")]
			[Token(Token = "0x6001B6B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000795")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79980", Offset = "0x1B79980", Length = "0x40")]
			[Token(Token = "0x6001B6C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C94", Offset = "0x1B75C94", Length = "0x4")]
		[Token(Token = "0x6001B70")]
		public MaxHeightProperty() { }

		[Address(RVA = "0x1B799C0", Offset = "0x1B799C0", Length = "0x8")]
		[Token(Token = "0x6001B6D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79940", Offset = "0x1B79940", Length = "0x40")]
		[Token(Token = "0x6001B6B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79980", Offset = "0x1B79980", Length = "0x40")]
		[Token(Token = "0x6001B6C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B799C8", Offset = "0x1B799C8", Length = "0xA4")]
		[Token(Token = "0x6001B6E")]
		public virtual StyleFloat GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79A6C", Offset = "0x1B79A6C", Length = "0x38")]
		[Token(Token = "0x6001B6F")]
		public virtual void SetValue(ref ResolvedStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x2000382")]
	private class MaxWidthProperty : ResolvedStyleFloatProperty
	{

		[Token(Token = "0x17000799")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79B24", Offset = "0x1B79B24", Length = "0x8")]
			[Token(Token = "0x6001B73")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000797")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79AA4", Offset = "0x1B79AA4", Length = "0x40")]
			[Token(Token = "0x6001B71")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000798")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79AE4", Offset = "0x1B79AE4", Length = "0x40")]
			[Token(Token = "0x6001B72")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C98", Offset = "0x1B75C98", Length = "0x4")]
		[Token(Token = "0x6001B76")]
		public MaxWidthProperty() { }

		[Address(RVA = "0x1B79B24", Offset = "0x1B79B24", Length = "0x8")]
		[Token(Token = "0x6001B73")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79AA4", Offset = "0x1B79AA4", Length = "0x40")]
		[Token(Token = "0x6001B71")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79AE4", Offset = "0x1B79AE4", Length = "0x40")]
		[Token(Token = "0x6001B72")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79B2C", Offset = "0x1B79B2C", Length = "0xA4")]
		[Token(Token = "0x6001B74")]
		public virtual StyleFloat GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79BD0", Offset = "0x1B79BD0", Length = "0x38")]
		[Token(Token = "0x6001B75")]
		public virtual void SetValue(ref ResolvedStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x2000383")]
	private class MinHeightProperty : ResolvedStyleFloatProperty
	{

		[Token(Token = "0x1700079C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79C88", Offset = "0x1B79C88", Length = "0x8")]
			[Token(Token = "0x6001B79")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700079A")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79C08", Offset = "0x1B79C08", Length = "0x40")]
			[Token(Token = "0x6001B77")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700079B")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79C48", Offset = "0x1B79C48", Length = "0x40")]
			[Token(Token = "0x6001B78")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75C9C", Offset = "0x1B75C9C", Length = "0x4")]
		[Token(Token = "0x6001B7C")]
		public MinHeightProperty() { }

		[Address(RVA = "0x1B79C88", Offset = "0x1B79C88", Length = "0x8")]
		[Token(Token = "0x6001B79")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79C08", Offset = "0x1B79C08", Length = "0x40")]
		[Token(Token = "0x6001B77")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79C48", Offset = "0x1B79C48", Length = "0x40")]
		[Token(Token = "0x6001B78")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79C90", Offset = "0x1B79C90", Length = "0xA4")]
		[Token(Token = "0x6001B7A")]
		public virtual StyleFloat GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79D34", Offset = "0x1B79D34", Length = "0x38")]
		[Token(Token = "0x6001B7B")]
		public virtual void SetValue(ref ResolvedStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x2000384")]
	private class MinWidthProperty : ResolvedStyleFloatProperty
	{

		[Token(Token = "0x1700079F")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79DEC", Offset = "0x1B79DEC", Length = "0x8")]
			[Token(Token = "0x6001B7F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700079D")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79D6C", Offset = "0x1B79D6C", Length = "0x40")]
			[Token(Token = "0x6001B7D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700079E")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79DAC", Offset = "0x1B79DAC", Length = "0x40")]
			[Token(Token = "0x6001B7E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CA0", Offset = "0x1B75CA0", Length = "0x4")]
		[Token(Token = "0x6001B82")]
		public MinWidthProperty() { }

		[Address(RVA = "0x1B79DEC", Offset = "0x1B79DEC", Length = "0x8")]
		[Token(Token = "0x6001B7F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79D6C", Offset = "0x1B79D6C", Length = "0x40")]
		[Token(Token = "0x6001B7D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79DAC", Offset = "0x1B79DAC", Length = "0x40")]
		[Token(Token = "0x6001B7E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79DF4", Offset = "0x1B79DF4", Length = "0xA4")]
		[Token(Token = "0x6001B80")]
		public virtual StyleFloat GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79E98", Offset = "0x1B79E98", Length = "0x38")]
		[Token(Token = "0x6001B81")]
		public virtual void SetValue(ref ResolvedStyleAccess container, StyleFloat value) { }

	}

	[Token(Token = "0x2000385")]
	private class OpacityProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007A2")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B79F50", Offset = "0x1B79F50", Length = "0x8")]
			[Token(Token = "0x6001B85")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007A0")]
		public virtual string Name
		{
			[Address(RVA = "0x1B79ED0", Offset = "0x1B79ED0", Length = "0x40")]
			[Token(Token = "0x6001B83")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007A1")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B79F10", Offset = "0x1B79F10", Length = "0x40")]
			[Token(Token = "0x6001B84")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CA4", Offset = "0x1B75CA4", Length = "0x4")]
		[Token(Token = "0x6001B88")]
		public OpacityProperty() { }

		[Address(RVA = "0x1B79F50", Offset = "0x1B79F50", Length = "0x8")]
		[Token(Token = "0x6001B85")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B79ED0", Offset = "0x1B79ED0", Length = "0x40")]
		[Token(Token = "0x6001B83")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B79F10", Offset = "0x1B79F10", Length = "0x40")]
		[Token(Token = "0x6001B84")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B79F58", Offset = "0x1B79F58", Length = "0xA4")]
		[Token(Token = "0x6001B86")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B79FFC", Offset = "0x1B79FFC", Length = "0x38")]
		[Token(Token = "0x6001B87")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000386")]
	private class PaddingBottomProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007A5")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A0B4", Offset = "0x1B7A0B4", Length = "0x8")]
			[Token(Token = "0x6001B8B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007A3")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A034", Offset = "0x1B7A034", Length = "0x40")]
			[Token(Token = "0x6001B89")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007A4")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A074", Offset = "0x1B7A074", Length = "0x40")]
			[Token(Token = "0x6001B8A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CA8", Offset = "0x1B75CA8", Length = "0x4")]
		[Token(Token = "0x6001B8E")]
		public PaddingBottomProperty() { }

		[Address(RVA = "0x1B7A0B4", Offset = "0x1B7A0B4", Length = "0x8")]
		[Token(Token = "0x6001B8B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A034", Offset = "0x1B7A034", Length = "0x40")]
		[Token(Token = "0x6001B89")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A074", Offset = "0x1B7A074", Length = "0x40")]
		[Token(Token = "0x6001B8A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A0BC", Offset = "0x1B7A0BC", Length = "0xA4")]
		[Token(Token = "0x6001B8C")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A160", Offset = "0x1B7A160", Length = "0x38")]
		[Token(Token = "0x6001B8D")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000387")]
	private class PaddingLeftProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007A8")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A218", Offset = "0x1B7A218", Length = "0x8")]
			[Token(Token = "0x6001B91")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007A6")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A198", Offset = "0x1B7A198", Length = "0x40")]
			[Token(Token = "0x6001B8F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007A7")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A1D8", Offset = "0x1B7A1D8", Length = "0x40")]
			[Token(Token = "0x6001B90")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CAC", Offset = "0x1B75CAC", Length = "0x4")]
		[Token(Token = "0x6001B94")]
		public PaddingLeftProperty() { }

		[Address(RVA = "0x1B7A218", Offset = "0x1B7A218", Length = "0x8")]
		[Token(Token = "0x6001B91")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A198", Offset = "0x1B7A198", Length = "0x40")]
		[Token(Token = "0x6001B8F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A1D8", Offset = "0x1B7A1D8", Length = "0x40")]
		[Token(Token = "0x6001B90")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A220", Offset = "0x1B7A220", Length = "0xA4")]
		[Token(Token = "0x6001B92")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A2C4", Offset = "0x1B7A2C4", Length = "0x38")]
		[Token(Token = "0x6001B93")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000388")]
	private class PaddingRightProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007AB")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A37C", Offset = "0x1B7A37C", Length = "0x8")]
			[Token(Token = "0x6001B97")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007A9")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A2FC", Offset = "0x1B7A2FC", Length = "0x40")]
			[Token(Token = "0x6001B95")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007AA")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A33C", Offset = "0x1B7A33C", Length = "0x40")]
			[Token(Token = "0x6001B96")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CB0", Offset = "0x1B75CB0", Length = "0x4")]
		[Token(Token = "0x6001B9A")]
		public PaddingRightProperty() { }

		[Address(RVA = "0x1B7A37C", Offset = "0x1B7A37C", Length = "0x8")]
		[Token(Token = "0x6001B97")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A2FC", Offset = "0x1B7A2FC", Length = "0x40")]
		[Token(Token = "0x6001B95")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A33C", Offset = "0x1B7A33C", Length = "0x40")]
		[Token(Token = "0x6001B96")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A384", Offset = "0x1B7A384", Length = "0xA4")]
		[Token(Token = "0x6001B98")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A428", Offset = "0x1B7A428", Length = "0x38")]
		[Token(Token = "0x6001B99")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000389")]
	private class PaddingTopProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007AE")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A4E0", Offset = "0x1B7A4E0", Length = "0x8")]
			[Token(Token = "0x6001B9D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007AC")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A460", Offset = "0x1B7A460", Length = "0x40")]
			[Token(Token = "0x6001B9B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007AD")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A4A0", Offset = "0x1B7A4A0", Length = "0x40")]
			[Token(Token = "0x6001B9C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CB4", Offset = "0x1B75CB4", Length = "0x4")]
		[Token(Token = "0x6001BA0")]
		public PaddingTopProperty() { }

		[Address(RVA = "0x1B7A4E0", Offset = "0x1B7A4E0", Length = "0x8")]
		[Token(Token = "0x6001B9D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A460", Offset = "0x1B7A460", Length = "0x40")]
		[Token(Token = "0x6001B9B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A4A0", Offset = "0x1B7A4A0", Length = "0x40")]
		[Token(Token = "0x6001B9C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A4E8", Offset = "0x1B7A4E8", Length = "0xA4")]
		[Token(Token = "0x6001B9E")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A58C", Offset = "0x1B7A58C", Length = "0x38")]
		[Token(Token = "0x6001B9F")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200038A")]
	private class PositionProperty : ResolvedEnumProperty<Position>
	{

		[Token(Token = "0x170007B1")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A644", Offset = "0x1B7A644", Length = "0x8")]
			[Token(Token = "0x6001BA3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007AF")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A5C4", Offset = "0x1B7A5C4", Length = "0x40")]
			[Token(Token = "0x6001BA1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007B0")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A604", Offset = "0x1B7A604", Length = "0x40")]
			[Token(Token = "0x6001BA2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75CB8", Offset = "0x1B75CB8", Length = "0x48")]
		[Token(Token = "0x6001BA6")]
		public PositionProperty() { }

		[Address(RVA = "0x1B7A644", Offset = "0x1B7A644", Length = "0x8")]
		[Token(Token = "0x6001BA3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A5C4", Offset = "0x1B7A5C4", Length = "0x40")]
		[Token(Token = "0x6001BA1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A604", Offset = "0x1B7A604", Length = "0x40")]
		[Token(Token = "0x6001BA2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A64C", Offset = "0x1B7A64C", Length = "0xA4")]
		[Token(Token = "0x6001BA4")]
		public virtual Position GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A6F0", Offset = "0x1B7A6F0", Length = "0x38")]
		[Token(Token = "0x6001BA5")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Position value) { }

	}

	[Token(Token = "0x20003B8")]
	private abstract class ResolvedBackgroundPositionProperty : ResolvedStyleProperty<BackgroundPosition>
	{

		[Address(RVA = "0x1B76B2C", Offset = "0x1B76B2C", Length = "0x48")]
		[Token(Token = "0x6001C75")]
		protected ResolvedBackgroundPositionProperty() { }

	}

	[Token(Token = "0x20003AE")]
	private abstract class ResolvedBackgroundProperty : ResolvedStyleProperty<Background>
	{

		[Address(RVA = "0x1B76978", Offset = "0x1B76978", Length = "0x48")]
		[Token(Token = "0x6001C6B")]
		protected ResolvedBackgroundProperty() { }

	}

	[Token(Token = "0x20003B9")]
	private abstract class ResolvedBackgroundRepeatProperty : ResolvedStyleProperty<BackgroundRepeat>
	{

		[Address(RVA = "0x1B76E44", Offset = "0x1B76E44", Length = "0x48")]
		[Token(Token = "0x6001C76")]
		protected ResolvedBackgroundRepeatProperty() { }

	}

	[Token(Token = "0x20003BA")]
	private abstract class ResolvedBackgroundSizeProperty : ResolvedStyleProperty<BackgroundSize>
	{

		[Address(RVA = "0x1B77014", Offset = "0x1B77014", Length = "0x48")]
		[Token(Token = "0x6001C77")]
		protected ResolvedBackgroundSizeProperty() { }

	}

	[Token(Token = "0x20003AD")]
	private abstract class ResolvedColorProperty : ResolvedStyleProperty<Color>
	{

		[Address(RVA = "0x1B767B0", Offset = "0x1B767B0", Length = "0x48")]
		[Token(Token = "0x6001C6A")]
		protected ResolvedColorProperty() { }

	}

	[Token(Token = "0x20003AC")]
	private abstract class ResolvedEnumProperty : ResolvedStyleProperty<TValue>
	{

		[Address(RVA = "0x1047C90", Offset = "0x1047C90", Length = "0x8")]
		[Token(Token = "0x6001C69")]
		protected ResolvedEnumProperty`1() { }

	}

	[Token(Token = "0x20003AF")]
	private abstract class ResolvedFloatProperty : ResolvedStyleProperty<Single>
	{

		[Address(RVA = "0x1B77324", Offset = "0x1B77324", Length = "0x48")]
		[Token(Token = "0x6001C6C")]
		protected ResolvedFloatProperty() { }

	}

	[Token(Token = "0x20003B3")]
	private abstract class ResolvedFontDefinitionProperty : ResolvedStyleProperty<FontDefinition>
	{

		[Address(RVA = "0x1B7BD48", Offset = "0x1B7BD48", Length = "0x48")]
		[Token(Token = "0x6001C70")]
		protected ResolvedFontDefinitionProperty() { }

	}

	[Token(Token = "0x20003B2")]
	private abstract class ResolvedFontProperty : ResolvedStyleProperty<Font>
	{

		[Address(RVA = "0x1B7BB9C", Offset = "0x1B7BB9C", Length = "0x48")]
		[Token(Token = "0x6001C6F")]
		protected ResolvedFontProperty() { }

	}

	[Token(Token = "0x20003B4")]
	private abstract class ResolvedIntProperty : ResolvedStyleProperty<Int32>
	{

		[Address(RVA = "0x1B7C1BC", Offset = "0x1B7C1BC", Length = "0x48")]
		[Token(Token = "0x6001C71")]
		protected ResolvedIntProperty() { }

	}

	[Token(Token = "0x20003B1")]
	private abstract class ResolvedListProperty : ResolvedStyleProperty<IEnumerable`1<T>>
	{

		[Address(RVA = "0x1047C98", Offset = "0x1047C98", Length = "0x8")]
		[Token(Token = "0x6001C6E")]
		protected ResolvedListProperty`1() { }

	}

	[Token(Token = "0x20003B5")]
	private abstract class ResolvedRotateProperty : ResolvedStyleProperty<Rotate>
	{

		[Address(RVA = "0x1B7AA14", Offset = "0x1B7AA14", Length = "0x48")]
		[Token(Token = "0x6001C72")]
		protected ResolvedRotateProperty() { }

	}

	[Token(Token = "0x20003B6")]
	private abstract class ResolvedScaleProperty : ResolvedStyleProperty<Scale>
	{

		[Address(RVA = "0x1B7ABC0", Offset = "0x1B7ABC0", Length = "0x48")]
		[Token(Token = "0x6001C73")]
		protected ResolvedScaleProperty() { }

	}

	[Token(Token = "0x20003B0")]
	private abstract class ResolvedStyleFloatProperty : ResolvedStyleProperty<StyleFloat>
	{

		[Address(RVA = "0x1B786E4", Offset = "0x1B786E4", Length = "0x48")]
		[Token(Token = "0x6001C6D")]
		protected ResolvedStyleFloatProperty() { }

	}

	[Token(Token = "0x20003AB")]
	private abstract class ResolvedStyleProperty : Property<ResolvedStyleAccess, TValue>
	{

		[Token(Token = "0x17000812")]
		public abstract string ussName
		{
			[Token(Token = "0x6001C67")]
			 get { } //Length: 0
		}

		[Address(RVA = "0x1047CA0", Offset = "0x1047CA0", Length = "0x8")]
		[Token(Token = "0x6001C68")]
		protected ResolvedStyleProperty`1() { }

		[Token(Token = "0x6001C67")]
		public abstract string get_ussName() { }

	}

	[Token(Token = "0x20003B7")]
	private abstract class ResolvedVector3Property : ResolvedStyleProperty<Vector3>
	{

		[Address(RVA = "0x1B7B034", Offset = "0x1B7B034", Length = "0x48")]
		[Token(Token = "0x6001C74")]
		protected ResolvedVector3Property() { }

	}

	[Token(Token = "0x200038B")]
	private class RightProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007B4")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A7A8", Offset = "0x1B7A7A8", Length = "0x8")]
			[Token(Token = "0x6001BA9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007B2")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A728", Offset = "0x1B7A728", Length = "0x40")]
			[Token(Token = "0x6001BA7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007B3")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A768", Offset = "0x1B7A768", Length = "0x40")]
			[Token(Token = "0x6001BA8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D00", Offset = "0x1B75D00", Length = "0x4")]
		[Token(Token = "0x6001BAC")]
		public RightProperty() { }

		[Address(RVA = "0x1B7A7A8", Offset = "0x1B7A7A8", Length = "0x8")]
		[Token(Token = "0x6001BA9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A728", Offset = "0x1B7A728", Length = "0x40")]
		[Token(Token = "0x6001BA7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A768", Offset = "0x1B7A768", Length = "0x40")]
		[Token(Token = "0x6001BA8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A7B0", Offset = "0x1B7A7B0", Length = "0xA4")]
		[Token(Token = "0x6001BAA")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A854", Offset = "0x1B7A854", Length = "0x38")]
		[Token(Token = "0x6001BAB")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200038C")]
	private class RotateProperty : ResolvedRotateProperty
	{

		[Token(Token = "0x170007B7")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7A90C", Offset = "0x1B7A90C", Length = "0x8")]
			[Token(Token = "0x6001BAF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007B5")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7A88C", Offset = "0x1B7A88C", Length = "0x40")]
			[Token(Token = "0x6001BAD")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007B6")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7A8CC", Offset = "0x1B7A8CC", Length = "0x40")]
			[Token(Token = "0x6001BAE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D04", Offset = "0x1B75D04", Length = "0x4")]
		[Token(Token = "0x6001BB2")]
		public RotateProperty() { }

		[Address(RVA = "0x1B7A90C", Offset = "0x1B7A90C", Length = "0x8")]
		[Token(Token = "0x6001BAF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7A88C", Offset = "0x1B7A88C", Length = "0x40")]
		[Token(Token = "0x6001BAD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7A8CC", Offset = "0x1B7A8CC", Length = "0x40")]
		[Token(Token = "0x6001BAE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7A914", Offset = "0x1B7A914", Length = "0xC8")]
		[Token(Token = "0x6001BB0")]
		public virtual Rotate GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7A9DC", Offset = "0x1B7A9DC", Length = "0x38")]
		[Token(Token = "0x6001BB1")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Rotate value) { }

	}

	[Token(Token = "0x200038D")]
	private class ScaleProperty : ResolvedScaleProperty
	{

		[Token(Token = "0x170007BA")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7AADC", Offset = "0x1B7AADC", Length = "0x8")]
			[Token(Token = "0x6001BB5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007B8")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7AA5C", Offset = "0x1B7AA5C", Length = "0x40")]
			[Token(Token = "0x6001BB3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007B9")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7AA9C", Offset = "0x1B7AA9C", Length = "0x40")]
			[Token(Token = "0x6001BB4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D08", Offset = "0x1B75D08", Length = "0x4")]
		[Token(Token = "0x6001BB8")]
		public ScaleProperty() { }

		[Address(RVA = "0x1B7AADC", Offset = "0x1B7AADC", Length = "0x8")]
		[Token(Token = "0x6001BB5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7AA5C", Offset = "0x1B7AA5C", Length = "0x40")]
		[Token(Token = "0x6001BB3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7AA9C", Offset = "0x1B7AA9C", Length = "0x40")]
		[Token(Token = "0x6001BB4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7AAE4", Offset = "0x1B7AAE4", Length = "0xA4")]
		[Token(Token = "0x6001BB6")]
		public virtual Scale GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7AB88", Offset = "0x1B7AB88", Length = "0x38")]
		[Token(Token = "0x6001BB7")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Scale value) { }

	}

	[Token(Token = "0x200038E")]
	private class TextOverflowProperty : ResolvedEnumProperty<TextOverflow>
	{

		[Token(Token = "0x170007BD")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7AC88", Offset = "0x1B7AC88", Length = "0x8")]
			[Token(Token = "0x6001BBB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007BB")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7AC08", Offset = "0x1B7AC08", Length = "0x40")]
			[Token(Token = "0x6001BB9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007BC")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7AC48", Offset = "0x1B7AC48", Length = "0x40")]
			[Token(Token = "0x6001BBA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D0C", Offset = "0x1B75D0C", Length = "0x48")]
		[Token(Token = "0x6001BBE")]
		public TextOverflowProperty() { }

		[Address(RVA = "0x1B7AC88", Offset = "0x1B7AC88", Length = "0x8")]
		[Token(Token = "0x6001BBB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7AC08", Offset = "0x1B7AC08", Length = "0x40")]
		[Token(Token = "0x6001BB9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7AC48", Offset = "0x1B7AC48", Length = "0x40")]
		[Token(Token = "0x6001BBA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7AC90", Offset = "0x1B7AC90", Length = "0xA4")]
		[Token(Token = "0x6001BBC")]
		public virtual TextOverflow GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7AD34", Offset = "0x1B7AD34", Length = "0x38")]
		[Token(Token = "0x6001BBD")]
		public virtual void SetValue(ref ResolvedStyleAccess container, TextOverflow value) { }

	}

	[Token(Token = "0x200038F")]
	private class TopProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007C0")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7ADEC", Offset = "0x1B7ADEC", Length = "0x8")]
			[Token(Token = "0x6001BC1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007BE")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7AD6C", Offset = "0x1B7AD6C", Length = "0x40")]
			[Token(Token = "0x6001BBF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007BF")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7ADAC", Offset = "0x1B7ADAC", Length = "0x40")]
			[Token(Token = "0x6001BC0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D54", Offset = "0x1B75D54", Length = "0x4")]
		[Token(Token = "0x6001BC4")]
		public TopProperty() { }

		[Address(RVA = "0x1B7ADEC", Offset = "0x1B7ADEC", Length = "0x8")]
		[Token(Token = "0x6001BC1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7AD6C", Offset = "0x1B7AD6C", Length = "0x40")]
		[Token(Token = "0x6001BBF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7ADAC", Offset = "0x1B7ADAC", Length = "0x40")]
		[Token(Token = "0x6001BC0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7ADF4", Offset = "0x1B7ADF4", Length = "0xA4")]
		[Token(Token = "0x6001BC2")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7AE98", Offset = "0x1B7AE98", Length = "0x38")]
		[Token(Token = "0x6001BC3")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x2000390")]
	private class TransformOriginProperty : ResolvedVector3Property
	{

		[Token(Token = "0x170007C3")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7AF50", Offset = "0x1B7AF50", Length = "0x8")]
			[Token(Token = "0x6001BC7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007C1")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7AED0", Offset = "0x1B7AED0", Length = "0x40")]
			[Token(Token = "0x6001BC5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007C2")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7AF10", Offset = "0x1B7AF10", Length = "0x40")]
			[Token(Token = "0x6001BC6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D58", Offset = "0x1B75D58", Length = "0x4")]
		[Token(Token = "0x6001BCA")]
		public TransformOriginProperty() { }

		[Address(RVA = "0x1B7AF50", Offset = "0x1B7AF50", Length = "0x8")]
		[Token(Token = "0x6001BC7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7AED0", Offset = "0x1B7AED0", Length = "0x40")]
		[Token(Token = "0x6001BC5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7AF10", Offset = "0x1B7AF10", Length = "0x40")]
		[Token(Token = "0x6001BC6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7AF58", Offset = "0x1B7AF58", Length = "0xA4")]
		[Token(Token = "0x6001BC8")]
		public virtual Vector3 GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7AFFC", Offset = "0x1B7AFFC", Length = "0x38")]
		[Token(Token = "0x6001BC9")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Vector3 value) { }

	}

	[Token(Token = "0x2000391")]
	private class TransitionDelayProperty : ResolvedListProperty<TimeValue>
	{

		[Token(Token = "0x170007C6")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B0FC", Offset = "0x1B7B0FC", Length = "0x8")]
			[Token(Token = "0x6001BCD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007C4")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B07C", Offset = "0x1B7B07C", Length = "0x40")]
			[Token(Token = "0x6001BCB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007C5")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B0BC", Offset = "0x1B7B0BC", Length = "0x40")]
			[Token(Token = "0x6001BCC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75D5C", Offset = "0x1B75D5C", Length = "0x48")]
		[Token(Token = "0x6001BD0")]
		public TransitionDelayProperty() { }

		[Address(RVA = "0x1B7B0FC", Offset = "0x1B7B0FC", Length = "0x8")]
		[Token(Token = "0x6001BCD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B07C", Offset = "0x1B7B07C", Length = "0x40")]
		[Token(Token = "0x6001BCB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B0BC", Offset = "0x1B7B0BC", Length = "0x40")]
		[Token(Token = "0x6001BCC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B104", Offset = "0x1B7B104", Length = "0xA4")]
		[Token(Token = "0x6001BCE")]
		public virtual IEnumerable<TimeValue> GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7B1A8", Offset = "0x1B7B1A8", Length = "0x38")]
		[Token(Token = "0x6001BCF")]
		public virtual void SetValue(ref ResolvedStyleAccess container, IEnumerable<TimeValue> value) { }

	}

	[Token(Token = "0x2000392")]
	private class TransitionDurationProperty : ResolvedListProperty<TimeValue>
	{

		[Token(Token = "0x170007C9")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B260", Offset = "0x1B7B260", Length = "0x8")]
			[Token(Token = "0x6001BD3")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007C7")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B1E0", Offset = "0x1B7B1E0", Length = "0x40")]
			[Token(Token = "0x6001BD1")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007C8")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B220", Offset = "0x1B7B220", Length = "0x40")]
			[Token(Token = "0x6001BD2")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75DA4", Offset = "0x1B75DA4", Length = "0x48")]
		[Token(Token = "0x6001BD6")]
		public TransitionDurationProperty() { }

		[Address(RVA = "0x1B7B260", Offset = "0x1B7B260", Length = "0x8")]
		[Token(Token = "0x6001BD3")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B1E0", Offset = "0x1B7B1E0", Length = "0x40")]
		[Token(Token = "0x6001BD1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B220", Offset = "0x1B7B220", Length = "0x40")]
		[Token(Token = "0x6001BD2")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B268", Offset = "0x1B7B268", Length = "0xA4")]
		[Token(Token = "0x6001BD4")]
		public virtual IEnumerable<TimeValue> GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7B30C", Offset = "0x1B7B30C", Length = "0x38")]
		[Token(Token = "0x6001BD5")]
		public virtual void SetValue(ref ResolvedStyleAccess container, IEnumerable<TimeValue> value) { }

	}

	[Token(Token = "0x2000393")]
	private class TransitionPropertyProperty : ResolvedListProperty<StylePropertyName>
	{

		[Token(Token = "0x170007CC")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B3C4", Offset = "0x1B7B3C4", Length = "0x8")]
			[Token(Token = "0x6001BD9")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007CA")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B344", Offset = "0x1B7B344", Length = "0x40")]
			[Token(Token = "0x6001BD7")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007CB")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B384", Offset = "0x1B7B384", Length = "0x40")]
			[Token(Token = "0x6001BD8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75DEC", Offset = "0x1B75DEC", Length = "0x48")]
		[Token(Token = "0x6001BDC")]
		public TransitionPropertyProperty() { }

		[Address(RVA = "0x1B7B3C4", Offset = "0x1B7B3C4", Length = "0x8")]
		[Token(Token = "0x6001BD9")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B344", Offset = "0x1B7B344", Length = "0x40")]
		[Token(Token = "0x6001BD7")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B384", Offset = "0x1B7B384", Length = "0x40")]
		[Token(Token = "0x6001BD8")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B3CC", Offset = "0x1B7B3CC", Length = "0xA4")]
		[Token(Token = "0x6001BDA")]
		public virtual IEnumerable<StylePropertyName> GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7B470", Offset = "0x1B7B470", Length = "0x38")]
		[Token(Token = "0x6001BDB")]
		public virtual void SetValue(ref ResolvedStyleAccess container, IEnumerable<StylePropertyName> value) { }

	}

	[Token(Token = "0x2000394")]
	private class TransitionTimingFunctionProperty : ResolvedListProperty<EasingFunction>
	{

		[Token(Token = "0x170007CF")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B528", Offset = "0x1B7B528", Length = "0x8")]
			[Token(Token = "0x6001BDF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007CD")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B4A8", Offset = "0x1B7B4A8", Length = "0x40")]
			[Token(Token = "0x6001BDD")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007CE")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B4E8", Offset = "0x1B7B4E8", Length = "0x40")]
			[Token(Token = "0x6001BDE")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75E34", Offset = "0x1B75E34", Length = "0x48")]
		[Token(Token = "0x6001BE2")]
		public TransitionTimingFunctionProperty() { }

		[Address(RVA = "0x1B7B528", Offset = "0x1B7B528", Length = "0x8")]
		[Token(Token = "0x6001BDF")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B4A8", Offset = "0x1B7B4A8", Length = "0x40")]
		[Token(Token = "0x6001BDD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B4E8", Offset = "0x1B7B4E8", Length = "0x40")]
		[Token(Token = "0x6001BDE")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B530", Offset = "0x1B7B530", Length = "0xA4")]
		[Token(Token = "0x6001BE0")]
		public virtual IEnumerable<EasingFunction> GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7B5D4", Offset = "0x1B7B5D4", Length = "0x38")]
		[Token(Token = "0x6001BE1")]
		public virtual void SetValue(ref ResolvedStyleAccess container, IEnumerable<EasingFunction> value) { }

	}

	[Token(Token = "0x2000395")]
	private class TranslateProperty : ResolvedVector3Property
	{

		[Token(Token = "0x170007D2")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B68C", Offset = "0x1B7B68C", Length = "0x8")]
			[Token(Token = "0x6001BE5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007D0")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B60C", Offset = "0x1B7B60C", Length = "0x40")]
			[Token(Token = "0x6001BE3")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007D1")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B64C", Offset = "0x1B7B64C", Length = "0x40")]
			[Token(Token = "0x6001BE4")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75E7C", Offset = "0x1B75E7C", Length = "0x4")]
		[Token(Token = "0x6001BE8")]
		public TranslateProperty() { }

		[Address(RVA = "0x1B7B68C", Offset = "0x1B7B68C", Length = "0x8")]
		[Token(Token = "0x6001BE5")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B60C", Offset = "0x1B7B60C", Length = "0x40")]
		[Token(Token = "0x6001BE3")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B64C", Offset = "0x1B7B64C", Length = "0x40")]
		[Token(Token = "0x6001BE4")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B694", Offset = "0x1B7B694", Length = "0xA4")]
		[Token(Token = "0x6001BE6")]
		public virtual Vector3 GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7B738", Offset = "0x1B7B738", Length = "0x38")]
		[Token(Token = "0x6001BE7")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Vector3 value) { }

	}

	[Token(Token = "0x2000396")]
	private class UnityBackgroundImageTintColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x170007D5")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B7F0", Offset = "0x1B7B7F0", Length = "0x8")]
			[Token(Token = "0x6001BEB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007D3")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B770", Offset = "0x1B7B770", Length = "0x40")]
			[Token(Token = "0x6001BE9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007D4")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B7B0", Offset = "0x1B7B7B0", Length = "0x40")]
			[Token(Token = "0x6001BEA")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75E80", Offset = "0x1B75E80", Length = "0x4")]
		[Token(Token = "0x6001BEE")]
		public UnityBackgroundImageTintColorProperty() { }

		[Address(RVA = "0x1B7B7F0", Offset = "0x1B7B7F0", Length = "0x8")]
		[Token(Token = "0x6001BEB")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B770", Offset = "0x1B7B770", Length = "0x40")]
		[Token(Token = "0x6001BE9")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B7B0", Offset = "0x1B7B7B0", Length = "0x40")]
		[Token(Token = "0x6001BEA")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B7F8", Offset = "0x1B7B7F8", Length = "0xA4")]
		[Token(Token = "0x6001BEC")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7B89C", Offset = "0x1B7B89C", Length = "0x38")]
		[Token(Token = "0x6001BED")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x2000397")]
	private class UnityEditorTextRenderingModeProperty : ResolvedEnumProperty<EditorTextRenderingMode>
	{

		[Token(Token = "0x170007D8")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7B954", Offset = "0x1B7B954", Length = "0x8")]
			[Token(Token = "0x6001BF1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007D6")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7B8D4", Offset = "0x1B7B8D4", Length = "0x40")]
			[Token(Token = "0x6001BEF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007D7")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7B914", Offset = "0x1B7B914", Length = "0x40")]
			[Token(Token = "0x6001BF0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75E84", Offset = "0x1B75E84", Length = "0x48")]
		[Token(Token = "0x6001BF4")]
		public UnityEditorTextRenderingModeProperty() { }

		[Address(RVA = "0x1B7B954", Offset = "0x1B7B954", Length = "0x8")]
		[Token(Token = "0x6001BF1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7B8D4", Offset = "0x1B7B8D4", Length = "0x40")]
		[Token(Token = "0x6001BEF")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7B914", Offset = "0x1B7B914", Length = "0x40")]
		[Token(Token = "0x6001BF0")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7B95C", Offset = "0x1B7B95C", Length = "0xA4")]
		[Token(Token = "0x6001BF2")]
		public virtual EditorTextRenderingMode GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7BA00", Offset = "0x1B7BA00", Length = "0x38")]
		[Token(Token = "0x6001BF3")]
		public virtual void SetValue(ref ResolvedStyleAccess container, EditorTextRenderingMode value) { }

	}

	[Token(Token = "0x2000399")]
	private class UnityFontDefinitionProperty : ResolvedFontDefinitionProperty
	{

		[Token(Token = "0x170007DE")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7BC64", Offset = "0x1B7BC64", Length = "0x8")]
			[Token(Token = "0x6001BFD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007DC")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7BBE4", Offset = "0x1B7BBE4", Length = "0x40")]
			[Token(Token = "0x6001BFB")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007DD")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7BC24", Offset = "0x1B7BC24", Length = "0x40")]
			[Token(Token = "0x6001BFC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75ED0", Offset = "0x1B75ED0", Length = "0x4")]
		[Token(Token = "0x6001C00")]
		public UnityFontDefinitionProperty() { }

		[Address(RVA = "0x1B7BC64", Offset = "0x1B7BC64", Length = "0x8")]
		[Token(Token = "0x6001BFD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7BBE4", Offset = "0x1B7BBE4", Length = "0x40")]
		[Token(Token = "0x6001BFB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7BC24", Offset = "0x1B7BC24", Length = "0x40")]
		[Token(Token = "0x6001BFC")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7BC6C", Offset = "0x1B7BC6C", Length = "0xA4")]
		[Token(Token = "0x6001BFE")]
		public virtual FontDefinition GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7BD10", Offset = "0x1B7BD10", Length = "0x38")]
		[Token(Token = "0x6001BFF")]
		public virtual void SetValue(ref ResolvedStyleAccess container, FontDefinition value) { }

	}

	[Token(Token = "0x2000398")]
	private class UnityFontProperty : ResolvedFontProperty
	{

		[Token(Token = "0x170007DB")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7BAB8", Offset = "0x1B7BAB8", Length = "0x8")]
			[Token(Token = "0x6001BF7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007D9")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7BA38", Offset = "0x1B7BA38", Length = "0x40")]
			[Token(Token = "0x6001BF5")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007DA")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7BA78", Offset = "0x1B7BA78", Length = "0x40")]
			[Token(Token = "0x6001BF6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75ECC", Offset = "0x1B75ECC", Length = "0x4")]
		[Token(Token = "0x6001BFA")]
		public UnityFontProperty() { }

		[Address(RVA = "0x1B7BAB8", Offset = "0x1B7BAB8", Length = "0x8")]
		[Token(Token = "0x6001BF7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7BA38", Offset = "0x1B7BA38", Length = "0x40")]
		[Token(Token = "0x6001BF5")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7BA78", Offset = "0x1B7BA78", Length = "0x40")]
		[Token(Token = "0x6001BF6")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7BAC0", Offset = "0x1B7BAC0", Length = "0xA4")]
		[Token(Token = "0x6001BF8")]
		public virtual Font GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7BB64", Offset = "0x1B7BB64", Length = "0x38")]
		[Token(Token = "0x6001BF9")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Font value) { }

	}

	[Token(Token = "0x200039A")]
	private class UnityFontStyleAndWeightProperty : ResolvedEnumProperty<FontStyle>
	{

		[Token(Token = "0x170007E1")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7BE10", Offset = "0x1B7BE10", Length = "0x8")]
			[Token(Token = "0x6001C03")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007DF")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7BD90", Offset = "0x1B7BD90", Length = "0x40")]
			[Token(Token = "0x6001C01")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007E0")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7BDD0", Offset = "0x1B7BDD0", Length = "0x40")]
			[Token(Token = "0x6001C02")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75ED4", Offset = "0x1B75ED4", Length = "0x48")]
		[Token(Token = "0x6001C06")]
		public UnityFontStyleAndWeightProperty() { }

		[Address(RVA = "0x1B7BE10", Offset = "0x1B7BE10", Length = "0x8")]
		[Token(Token = "0x6001C03")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7BD90", Offset = "0x1B7BD90", Length = "0x40")]
		[Token(Token = "0x6001C01")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7BDD0", Offset = "0x1B7BDD0", Length = "0x40")]
		[Token(Token = "0x6001C02")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7BE18", Offset = "0x1B7BE18", Length = "0xA4")]
		[Token(Token = "0x6001C04")]
		public virtual FontStyle GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7BEBC", Offset = "0x1B7BEBC", Length = "0x38")]
		[Token(Token = "0x6001C05")]
		public virtual void SetValue(ref ResolvedStyleAccess container, FontStyle value) { }

	}

	[Token(Token = "0x200039B")]
	private class UnityParagraphSpacingProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007E4")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7BF74", Offset = "0x1B7BF74", Length = "0x8")]
			[Token(Token = "0x6001C09")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007E2")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7BEF4", Offset = "0x1B7BEF4", Length = "0x40")]
			[Token(Token = "0x6001C07")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007E3")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7BF34", Offset = "0x1B7BF34", Length = "0x40")]
			[Token(Token = "0x6001C08")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F1C", Offset = "0x1B75F1C", Length = "0x4")]
		[Token(Token = "0x6001C0C")]
		public UnityParagraphSpacingProperty() { }

		[Address(RVA = "0x1B7BF74", Offset = "0x1B7BF74", Length = "0x8")]
		[Token(Token = "0x6001C09")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7BEF4", Offset = "0x1B7BEF4", Length = "0x40")]
		[Token(Token = "0x6001C07")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7BF34", Offset = "0x1B7BF34", Length = "0x40")]
		[Token(Token = "0x6001C08")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7BF7C", Offset = "0x1B7BF7C", Length = "0xA4")]
		[Token(Token = "0x6001C0A")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C020", Offset = "0x1B7C020", Length = "0x38")]
		[Token(Token = "0x6001C0B")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x200039C")]
	private class UnitySliceBottomProperty : ResolvedIntProperty
	{

		[Token(Token = "0x170007E7")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C0D8", Offset = "0x1B7C0D8", Length = "0x8")]
			[Token(Token = "0x6001C0F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007E5")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C058", Offset = "0x1B7C058", Length = "0x40")]
			[Token(Token = "0x6001C0D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007E6")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C098", Offset = "0x1B7C098", Length = "0x40")]
			[Token(Token = "0x6001C0E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F20", Offset = "0x1B75F20", Length = "0x4")]
		[Token(Token = "0x6001C12")]
		public UnitySliceBottomProperty() { }

		[Address(RVA = "0x1B7C0D8", Offset = "0x1B7C0D8", Length = "0x8")]
		[Token(Token = "0x6001C0F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C058", Offset = "0x1B7C058", Length = "0x40")]
		[Token(Token = "0x6001C0D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C098", Offset = "0x1B7C098", Length = "0x40")]
		[Token(Token = "0x6001C0E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C0E0", Offset = "0x1B7C0E0", Length = "0xA4")]
		[Token(Token = "0x6001C10")]
		public virtual int GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C184", Offset = "0x1B7C184", Length = "0x38")]
		[Token(Token = "0x6001C11")]
		public virtual void SetValue(ref ResolvedStyleAccess container, int value) { }

	}

	[Token(Token = "0x200039D")]
	private class UnitySliceLeftProperty : ResolvedIntProperty
	{

		[Token(Token = "0x170007EA")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C284", Offset = "0x1B7C284", Length = "0x8")]
			[Token(Token = "0x6001C15")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007E8")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C204", Offset = "0x1B7C204", Length = "0x40")]
			[Token(Token = "0x6001C13")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007E9")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C244", Offset = "0x1B7C244", Length = "0x40")]
			[Token(Token = "0x6001C14")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F24", Offset = "0x1B75F24", Length = "0x4")]
		[Token(Token = "0x6001C18")]
		public UnitySliceLeftProperty() { }

		[Address(RVA = "0x1B7C284", Offset = "0x1B7C284", Length = "0x8")]
		[Token(Token = "0x6001C15")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C204", Offset = "0x1B7C204", Length = "0x40")]
		[Token(Token = "0x6001C13")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C244", Offset = "0x1B7C244", Length = "0x40")]
		[Token(Token = "0x6001C14")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C28C", Offset = "0x1B7C28C", Length = "0xA4")]
		[Token(Token = "0x6001C16")]
		public virtual int GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C330", Offset = "0x1B7C330", Length = "0x38")]
		[Token(Token = "0x6001C17")]
		public virtual void SetValue(ref ResolvedStyleAccess container, int value) { }

	}

	[Token(Token = "0x200039E")]
	private class UnitySliceRightProperty : ResolvedIntProperty
	{

		[Token(Token = "0x170007ED")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C3E8", Offset = "0x1B7C3E8", Length = "0x8")]
			[Token(Token = "0x6001C1B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007EB")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C368", Offset = "0x1B7C368", Length = "0x40")]
			[Token(Token = "0x6001C19")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007EC")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C3A8", Offset = "0x1B7C3A8", Length = "0x40")]
			[Token(Token = "0x6001C1A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F28", Offset = "0x1B75F28", Length = "0x4")]
		[Token(Token = "0x6001C1E")]
		public UnitySliceRightProperty() { }

		[Address(RVA = "0x1B7C3E8", Offset = "0x1B7C3E8", Length = "0x8")]
		[Token(Token = "0x6001C1B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C368", Offset = "0x1B7C368", Length = "0x40")]
		[Token(Token = "0x6001C19")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C3A8", Offset = "0x1B7C3A8", Length = "0x40")]
		[Token(Token = "0x6001C1A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C3F0", Offset = "0x1B7C3F0", Length = "0xA4")]
		[Token(Token = "0x6001C1C")]
		public virtual int GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C494", Offset = "0x1B7C494", Length = "0x38")]
		[Token(Token = "0x6001C1D")]
		public virtual void SetValue(ref ResolvedStyleAccess container, int value) { }

	}

	[Token(Token = "0x200039F")]
	private class UnitySliceScaleProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x170007F0")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C54C", Offset = "0x1B7C54C", Length = "0x8")]
			[Token(Token = "0x6001C21")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007EE")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C4CC", Offset = "0x1B7C4CC", Length = "0x40")]
			[Token(Token = "0x6001C1F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007EF")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C50C", Offset = "0x1B7C50C", Length = "0x40")]
			[Token(Token = "0x6001C20")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F2C", Offset = "0x1B75F2C", Length = "0x4")]
		[Token(Token = "0x6001C24")]
		public UnitySliceScaleProperty() { }

		[Address(RVA = "0x1B7C54C", Offset = "0x1B7C54C", Length = "0x8")]
		[Token(Token = "0x6001C21")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C4CC", Offset = "0x1B7C4CC", Length = "0x40")]
		[Token(Token = "0x6001C1F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C50C", Offset = "0x1B7C50C", Length = "0x40")]
		[Token(Token = "0x6001C20")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C554", Offset = "0x1B7C554", Length = "0xA4")]
		[Token(Token = "0x6001C22")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C5F8", Offset = "0x1B7C5F8", Length = "0x38")]
		[Token(Token = "0x6001C23")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x20003A0")]
	private class UnitySliceTopProperty : ResolvedIntProperty
	{

		[Token(Token = "0x170007F3")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C6B0", Offset = "0x1B7C6B0", Length = "0x8")]
			[Token(Token = "0x6001C27")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007F1")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C630", Offset = "0x1B7C630", Length = "0x40")]
			[Token(Token = "0x6001C25")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007F2")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C670", Offset = "0x1B7C670", Length = "0x40")]
			[Token(Token = "0x6001C26")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F30", Offset = "0x1B75F30", Length = "0x4")]
		[Token(Token = "0x6001C2A")]
		public UnitySliceTopProperty() { }

		[Address(RVA = "0x1B7C6B0", Offset = "0x1B7C6B0", Length = "0x8")]
		[Token(Token = "0x6001C27")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C630", Offset = "0x1B7C630", Length = "0x40")]
		[Token(Token = "0x6001C25")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C670", Offset = "0x1B7C670", Length = "0x40")]
		[Token(Token = "0x6001C26")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C6B8", Offset = "0x1B7C6B8", Length = "0xA4")]
		[Token(Token = "0x6001C28")]
		public virtual int GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C75C", Offset = "0x1B7C75C", Length = "0x38")]
		[Token(Token = "0x6001C29")]
		public virtual void SetValue(ref ResolvedStyleAccess container, int value) { }

	}

	[Token(Token = "0x20003A1")]
	private class UnitySliceTypeProperty : ResolvedEnumProperty<SliceType>
	{

		[Token(Token = "0x170007F6")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C814", Offset = "0x1B7C814", Length = "0x8")]
			[Token(Token = "0x6001C2D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007F4")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C794", Offset = "0x1B7C794", Length = "0x40")]
			[Token(Token = "0x6001C2B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007F5")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C7D4", Offset = "0x1B7C7D4", Length = "0x40")]
			[Token(Token = "0x6001C2C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F34", Offset = "0x1B75F34", Length = "0x48")]
		[Token(Token = "0x6001C30")]
		public UnitySliceTypeProperty() { }

		[Address(RVA = "0x1B7C814", Offset = "0x1B7C814", Length = "0x8")]
		[Token(Token = "0x6001C2D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C794", Offset = "0x1B7C794", Length = "0x40")]
		[Token(Token = "0x6001C2B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C7D4", Offset = "0x1B7C7D4", Length = "0x40")]
		[Token(Token = "0x6001C2C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C81C", Offset = "0x1B7C81C", Length = "0xA4")]
		[Token(Token = "0x6001C2E")]
		public virtual SliceType GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7C8C0", Offset = "0x1B7C8C0", Length = "0x38")]
		[Token(Token = "0x6001C2F")]
		public virtual void SetValue(ref ResolvedStyleAccess container, SliceType value) { }

	}

	[Token(Token = "0x20003A2")]
	private class UnityTextAlignProperty : ResolvedEnumProperty<TextAnchor>
	{

		[Token(Token = "0x170007F9")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7C978", Offset = "0x1B7C978", Length = "0x8")]
			[Token(Token = "0x6001C33")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007F7")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7C8F8", Offset = "0x1B7C8F8", Length = "0x40")]
			[Token(Token = "0x6001C31")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007F8")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7C938", Offset = "0x1B7C938", Length = "0x40")]
			[Token(Token = "0x6001C32")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75F7C", Offset = "0x1B75F7C", Length = "0x48")]
		[Token(Token = "0x6001C36")]
		public UnityTextAlignProperty() { }

		[Address(RVA = "0x1B7C978", Offset = "0x1B7C978", Length = "0x8")]
		[Token(Token = "0x6001C33")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7C8F8", Offset = "0x1B7C8F8", Length = "0x40")]
		[Token(Token = "0x6001C31")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7C938", Offset = "0x1B7C938", Length = "0x40")]
		[Token(Token = "0x6001C32")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7C980", Offset = "0x1B7C980", Length = "0xA4")]
		[Token(Token = "0x6001C34")]
		public virtual TextAnchor GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7CA24", Offset = "0x1B7CA24", Length = "0x38")]
		[Token(Token = "0x6001C35")]
		public virtual void SetValue(ref ResolvedStyleAccess container, TextAnchor value) { }

	}

	[Token(Token = "0x20003A3")]
	private class UnityTextGeneratorProperty : ResolvedEnumProperty<TextGeneratorType>
	{

		[Token(Token = "0x170007FC")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7CADC", Offset = "0x1B7CADC", Length = "0x8")]
			[Token(Token = "0x6001C39")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007FA")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7CA5C", Offset = "0x1B7CA5C", Length = "0x40")]
			[Token(Token = "0x6001C37")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007FB")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7CA9C", Offset = "0x1B7CA9C", Length = "0x40")]
			[Token(Token = "0x6001C38")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B75FC4", Offset = "0x1B75FC4", Length = "0x48")]
		[Token(Token = "0x6001C3C")]
		public UnityTextGeneratorProperty() { }

		[Address(RVA = "0x1B7CADC", Offset = "0x1B7CADC", Length = "0x8")]
		[Token(Token = "0x6001C39")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7CA5C", Offset = "0x1B7CA5C", Length = "0x40")]
		[Token(Token = "0x6001C37")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7CA9C", Offset = "0x1B7CA9C", Length = "0x40")]
		[Token(Token = "0x6001C38")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7CAE4", Offset = "0x1B7CAE4", Length = "0xA4")]
		[Token(Token = "0x6001C3A")]
		public virtual TextGeneratorType GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7CB88", Offset = "0x1B7CB88", Length = "0x38")]
		[Token(Token = "0x6001C3B")]
		public virtual void SetValue(ref ResolvedStyleAccess container, TextGeneratorType value) { }

	}

	[Token(Token = "0x20003A4")]
	private class UnityTextOutlineColorProperty : ResolvedColorProperty
	{

		[Token(Token = "0x170007FF")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7CC40", Offset = "0x1B7CC40", Length = "0x8")]
			[Token(Token = "0x6001C3F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170007FD")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7CBC0", Offset = "0x1B7CBC0", Length = "0x40")]
			[Token(Token = "0x6001C3D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170007FE")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7CC00", Offset = "0x1B7CC00", Length = "0x40")]
			[Token(Token = "0x6001C3E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B7600C", Offset = "0x1B7600C", Length = "0x4")]
		[Token(Token = "0x6001C42")]
		public UnityTextOutlineColorProperty() { }

		[Address(RVA = "0x1B7CC40", Offset = "0x1B7CC40", Length = "0x8")]
		[Token(Token = "0x6001C3F")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7CBC0", Offset = "0x1B7CBC0", Length = "0x40")]
		[Token(Token = "0x6001C3D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7CC00", Offset = "0x1B7CC00", Length = "0x40")]
		[Token(Token = "0x6001C3E")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7CC48", Offset = "0x1B7CC48", Length = "0xA4")]
		[Token(Token = "0x6001C40")]
		public virtual Color GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7CCEC", Offset = "0x1B7CCEC", Length = "0x38")]
		[Token(Token = "0x6001C41")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Color value) { }

	}

	[Token(Token = "0x20003A5")]
	private class UnityTextOutlineWidthProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000802")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7CDA4", Offset = "0x1B7CDA4", Length = "0x8")]
			[Token(Token = "0x6001C45")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000800")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7CD24", Offset = "0x1B7CD24", Length = "0x40")]
			[Token(Token = "0x6001C43")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000801")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7CD64", Offset = "0x1B7CD64", Length = "0x40")]
			[Token(Token = "0x6001C44")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B76010", Offset = "0x1B76010", Length = "0x4")]
		[Token(Token = "0x6001C48")]
		public UnityTextOutlineWidthProperty() { }

		[Address(RVA = "0x1B7CDA4", Offset = "0x1B7CDA4", Length = "0x8")]
		[Token(Token = "0x6001C45")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7CD24", Offset = "0x1B7CD24", Length = "0x40")]
		[Token(Token = "0x6001C43")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7CD64", Offset = "0x1B7CD64", Length = "0x40")]
		[Token(Token = "0x6001C44")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7CDAC", Offset = "0x1B7CDAC", Length = "0xA4")]
		[Token(Token = "0x6001C46")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7CE50", Offset = "0x1B7CE50", Length = "0x38")]
		[Token(Token = "0x6001C47")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x20003A6")]
	private class UnityTextOverflowPositionProperty : ResolvedEnumProperty<TextOverflowPosition>
	{

		[Token(Token = "0x17000805")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7CF08", Offset = "0x1B7CF08", Length = "0x8")]
			[Token(Token = "0x6001C4B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000803")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7CE88", Offset = "0x1B7CE88", Length = "0x40")]
			[Token(Token = "0x6001C49")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000804")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7CEC8", Offset = "0x1B7CEC8", Length = "0x40")]
			[Token(Token = "0x6001C4A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B76014", Offset = "0x1B76014", Length = "0x48")]
		[Token(Token = "0x6001C4E")]
		public UnityTextOverflowPositionProperty() { }

		[Address(RVA = "0x1B7CF08", Offset = "0x1B7CF08", Length = "0x8")]
		[Token(Token = "0x6001C4B")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7CE88", Offset = "0x1B7CE88", Length = "0x40")]
		[Token(Token = "0x6001C49")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7CEC8", Offset = "0x1B7CEC8", Length = "0x40")]
		[Token(Token = "0x6001C4A")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7CF10", Offset = "0x1B7CF10", Length = "0xA4")]
		[Token(Token = "0x6001C4C")]
		public virtual TextOverflowPosition GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7CFB4", Offset = "0x1B7CFB4", Length = "0x38")]
		[Token(Token = "0x6001C4D")]
		public virtual void SetValue(ref ResolvedStyleAccess container, TextOverflowPosition value) { }

	}

	[Token(Token = "0x20003A7")]
	private class VisibilityProperty : ResolvedEnumProperty<Visibility>
	{

		[Token(Token = "0x17000808")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7D06C", Offset = "0x1B7D06C", Length = "0x8")]
			[Token(Token = "0x6001C51")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000806")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7CFEC", Offset = "0x1B7CFEC", Length = "0x40")]
			[Token(Token = "0x6001C4F")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000807")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7D02C", Offset = "0x1B7D02C", Length = "0x40")]
			[Token(Token = "0x6001C50")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B7605C", Offset = "0x1B7605C", Length = "0x48")]
		[Token(Token = "0x6001C54")]
		public VisibilityProperty() { }

		[Address(RVA = "0x1B7D06C", Offset = "0x1B7D06C", Length = "0x8")]
		[Token(Token = "0x6001C51")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7CFEC", Offset = "0x1B7CFEC", Length = "0x40")]
		[Token(Token = "0x6001C4F")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7D02C", Offset = "0x1B7D02C", Length = "0x40")]
		[Token(Token = "0x6001C50")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7D074", Offset = "0x1B7D074", Length = "0xA4")]
		[Token(Token = "0x6001C52")]
		public virtual Visibility GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7D118", Offset = "0x1B7D118", Length = "0x38")]
		[Token(Token = "0x6001C53")]
		public virtual void SetValue(ref ResolvedStyleAccess container, Visibility value) { }

	}

	[Token(Token = "0x20003A8")]
	private class WhiteSpaceProperty : ResolvedEnumProperty<WhiteSpace>
	{

		[Token(Token = "0x1700080B")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7D1D0", Offset = "0x1B7D1D0", Length = "0x8")]
			[Token(Token = "0x6001C57")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000809")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7D150", Offset = "0x1B7D150", Length = "0x40")]
			[Token(Token = "0x6001C55")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700080A")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7D190", Offset = "0x1B7D190", Length = "0x40")]
			[Token(Token = "0x6001C56")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B760A4", Offset = "0x1B760A4", Length = "0x48")]
		[Token(Token = "0x6001C5A")]
		public WhiteSpaceProperty() { }

		[Address(RVA = "0x1B7D1D0", Offset = "0x1B7D1D0", Length = "0x8")]
		[Token(Token = "0x6001C57")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7D150", Offset = "0x1B7D150", Length = "0x40")]
		[Token(Token = "0x6001C55")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7D190", Offset = "0x1B7D190", Length = "0x40")]
		[Token(Token = "0x6001C56")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7D1D8", Offset = "0x1B7D1D8", Length = "0xA4")]
		[Token(Token = "0x6001C58")]
		public virtual WhiteSpace GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7D27C", Offset = "0x1B7D27C", Length = "0x38")]
		[Token(Token = "0x6001C59")]
		public virtual void SetValue(ref ResolvedStyleAccess container, WhiteSpace value) { }

	}

	[Token(Token = "0x20003A9")]
	private class WidthProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x1700080E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7D334", Offset = "0x1B7D334", Length = "0x8")]
			[Token(Token = "0x6001C5D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700080C")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7D2B4", Offset = "0x1B7D2B4", Length = "0x40")]
			[Token(Token = "0x6001C5B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700080D")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7D2F4", Offset = "0x1B7D2F4", Length = "0x40")]
			[Token(Token = "0x6001C5C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B760EC", Offset = "0x1B760EC", Length = "0x4")]
		[Token(Token = "0x6001C60")]
		public WidthProperty() { }

		[Address(RVA = "0x1B7D334", Offset = "0x1B7D334", Length = "0x8")]
		[Token(Token = "0x6001C5D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7D2B4", Offset = "0x1B7D2B4", Length = "0x40")]
		[Token(Token = "0x6001C5B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7D2F4", Offset = "0x1B7D2F4", Length = "0x40")]
		[Token(Token = "0x6001C5C")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7D33C", Offset = "0x1B7D33C", Length = "0xA4")]
		[Token(Token = "0x6001C5E")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7D3E0", Offset = "0x1B7D3E0", Length = "0x38")]
		[Token(Token = "0x6001C5F")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[Token(Token = "0x20003AA")]
	private class WordSpacingProperty : ResolvedFloatProperty
	{

		[Token(Token = "0x17000811")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1B7D498", Offset = "0x1B7D498", Length = "0x8")]
			[Token(Token = "0x6001C63")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700080F")]
		public virtual string Name
		{
			[Address(RVA = "0x1B7D418", Offset = "0x1B7D418", Length = "0x40")]
			[Token(Token = "0x6001C61")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000810")]
		public virtual string ussName
		{
			[Address(RVA = "0x1B7D458", Offset = "0x1B7D458", Length = "0x40")]
			[Token(Token = "0x6001C62")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1B760F0", Offset = "0x1B760F0", Length = "0x4")]
		[Token(Token = "0x6001C66")]
		public WordSpacingProperty() { }

		[Address(RVA = "0x1B7D498", Offset = "0x1B7D498", Length = "0x8")]
		[Token(Token = "0x6001C63")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1B7D418", Offset = "0x1B7D418", Length = "0x40")]
		[Token(Token = "0x6001C61")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1B7D458", Offset = "0x1B7D458", Length = "0x40")]
		[Token(Token = "0x6001C62")]
		public virtual string get_ussName() { }

		[Address(RVA = "0x1B7D4A0", Offset = "0x1B7D4A0", Length = "0xA4")]
		[Token(Token = "0x6001C64")]
		public virtual float GetValue(ref ResolvedStyleAccess container) { }

		[Address(RVA = "0x1B7D544", Offset = "0x1B7D544", Length = "0x38")]
		[Token(Token = "0x6001C65")]
		public virtual void SetValue(ref ResolvedStyleAccess container, float value) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C40")]
	private readonly List<IProperty`1<ResolvedStyleAccess>> m_PropertiesList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C41")]
	private readonly Dictionary<String, IProperty`1<ResolvedStyleAccess>> m_PropertiesHash; //Field offset: 0x20

	[Address(RVA = "0x1B74658", Offset = "0x1B74658", Length = "0x13C8")]
	[Token(Token = "0x6001A82")]
	public ResolvedStyleAccessPropertyBag() { }

	[Address(RVA = "0xF4F0B0", Offset = "0xF4F0B0", Length = "0x120")]
	[Token(Token = "0x6001A83")]
	private void AddProperty(ResolvedStyleProperty<TValue> property) { }

	[Address(RVA = "0x1B760F4", Offset = "0x1B760F4", Length = "0x64")]
	[Token(Token = "0x6001A84")]
	public virtual PropertyCollection<ResolvedStyleAccess> GetProperties() { }

	[Address(RVA = "0x1B76158", Offset = "0x1B76158", Length = "0x64")]
	[Token(Token = "0x6001A85")]
	public virtual PropertyCollection<ResolvedStyleAccess> GetProperties(ref ResolvedStyleAccess container) { }

	[Address(RVA = "0x1B761BC", Offset = "0x1B761BC", Length = "0x68")]
	[Token(Token = "0x6001A86")]
	public override bool TryGetProperty(ref ResolvedStyleAccess container, string name, out IProperty<ResolvedStyleAccess>& property) { }

}

