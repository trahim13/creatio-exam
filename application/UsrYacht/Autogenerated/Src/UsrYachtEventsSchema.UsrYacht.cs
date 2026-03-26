namespace Terrasoft.Configuration
{

	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Globalization;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;

	#region Class: UsrYachtEventsSchema

	/// <exclude/>
	public class UsrYachtEventsSchema : Terrasoft.Core.SourceCodeSchema
	{

		#region Constructors: Public

		public UsrYachtEventsSchema(SourceCodeSchemaManager sourceCodeSchemaManager)
			: base(sourceCodeSchemaManager) {
		}

		public UsrYachtEventsSchema(UsrYachtEventsSchema source)
			: base( source) {
		}

		#endregion

		#region Methods: Protected

		protected override void InitializeProperties() {
			base.InitializeProperties();
			UId = new Guid("d5b0eaa0-2e7e-43b1-b219-0bb871ded820");
			Name = "UsrYachtEvents";
			ParentSchemaUId = new Guid("50e3acc0-26fc-4237-a095-849a1d534bd3");
			CreatedInPackageId = new Guid("e822e325-433e-49aa-a9a0-75fd68e364e6");
			ZipBody = new byte[] { 31,139,8,0,0,0,0,0,0,3,141,82,93,107,219,48,20,125,47,244,63,92,252,100,67,16,235,235,186,21,150,52,27,133,178,141,217,41,140,177,7,69,190,113,52,244,97,36,57,93,54,246,223,119,37,37,105,26,167,208,67,140,35,233,220,227,123,142,174,225,26,125,207,5,66,131,206,113,111,87,129,205,172,89,201,110,112,60,72,107,46,47,254,94,94,0,97,240,210,116,80,111,125,64,125,125,188,117,92,168,181,53,47,30,58,100,115,19,100,144,232,95,195,97,243,13,154,16,169,153,252,35,29,108,211,238,189,164,54,12,186,178,22,107,212,252,51,185,128,247,80,44,188,251,206,197,58,20,213,207,92,211,15,75,37,5,8,197,189,135,116,116,70,4,222,194,148,123,60,115,146,69,118,1,28,233,217,13,181,44,91,132,141,149,45,124,49,53,223,144,145,210,46,127,161,8,224,209,180,232,38,144,5,167,184,34,87,73,246,131,235,60,96,245,36,119,164,28,177,164,46,216,65,109,47,131,213,33,130,61,178,50,108,163,33,242,93,230,117,149,43,174,159,115,91,20,82,115,5,189,147,34,134,148,138,216,39,12,205,182,199,118,102,213,160,205,3,87,3,190,219,49,111,202,152,227,215,72,47,198,159,150,43,40,179,212,13,92,189,73,168,158,51,78,76,69,32,187,243,51,110,4,42,108,169,133,224,6,28,9,71,248,224,226,64,208,72,122,222,97,131,186,87,60,196,166,13,62,194,189,21,92,201,63,124,169,176,78,188,114,44,16,145,13,46,60,58,26,100,67,23,66,83,204,190,161,183,131,19,84,105,29,73,79,206,151,30,6,40,143,94,241,18,109,212,138,103,41,194,59,223,88,59,149,93,94,21,227,234,138,53,118,215,252,56,218,113,2,228,60,111,176,143,214,105,30,202,147,100,38,80,92,1,221,64,122,22,245,237,153,251,138,8,107,103,31,83,134,243,223,2,251,24,200,94,169,58,153,150,127,79,203,221,95,122,209,239,63,58,249,172,56,40,4,0,0 };
		}

		protected override void InitializeLocalizableStrings() {
			base.InitializeLocalizableStrings();
			SetLocalizableStringsDefInheritance();
			LocalizableStrings.Add(CreateValueIsTooBigLocalizableString());
		}

		protected virtual SchemaLocalizableString CreateValueIsTooBigLocalizableString() {
			SchemaLocalizableString localizableString = new SchemaLocalizableString() {
				UId = new Guid("31c2815b-8660-7779-2f6b-b4b9749bd201"),
				Name = "ValueIsTooBig",
				CreatedInPackageId = new Guid("e822e325-433e-49aa-a9a0-75fd68e364e6"),
				CreatedInSchemaUId = new Guid("d5b0eaa0-2e7e-43b1-b219-0bb871ded820"),
				ModifiedInSchemaUId = new Guid("d5b0eaa0-2e7e-43b1-b219-0bb871ded820")
			};
			return localizableString;
		}

		#endregion

		#region Methods: Public

		public override void GetParentRealUIds(Collection<Guid> realUIds) {
			base.GetParentRealUIds(realUIds);
			realUIds.Add(new Guid("d5b0eaa0-2e7e-43b1-b219-0bb871ded820"));
		}

		#endregion

	}

	#endregion

}

