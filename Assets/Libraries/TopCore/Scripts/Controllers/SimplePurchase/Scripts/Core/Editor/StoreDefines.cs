namespace TopCore.IAP
{
	public static class StoreDefines
	{
		private static string[] s_Defines =
		{
			"SIMPLE_PURCHASE_UNITY",
			"SIMPLE_PURCHASE_RUSTORE",
			"SIMPLE_PURCHASE_XSOLLA"
		};

		public static string[] Defines => s_Defines;

		public static string Get(AdapterKind adapterKind)
		{
			if (adapterKind == AdapterKind.None)
			{
				return string.Empty;
			}

			var index = (int) adapterKind - 1;

			if (index < 0 || index >= s_Defines.Length)
			{
				return string.Empty;
			}

			return s_Defines[index];
		}

	}
}