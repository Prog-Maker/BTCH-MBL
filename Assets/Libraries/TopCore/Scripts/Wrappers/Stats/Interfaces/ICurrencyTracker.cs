namespace TopCore
{
	public interface ICurrencyTracker
	{
		/// <summary>
		/// Отправляет информацию о количестве потраченных виртуальных денег (монеты, гемы и т.п.).
		/// </summary>
		/// <param name="aItemName">Имя покупаемого предмета.</param>
		/// <param name="aCost">Цена.</param>
		/// <param name="aCurrency">Внутриигровая валюта.</param>
		void Spent(string aItemName, int aCost, string aCurrency = "coin");
	}
}