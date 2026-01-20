namespace TopCore
{
	public interface ITracker
	{
		/// <summary>
		/// Отправляет любую статистику.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <typeparam name="T">enum</typeparam>
		void Track<T>(T aId) where T : System.Enum;

		/// <summary>
		/// Отправляет любую статистику в связке `имя`=`значение` (например level=1)
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aName">имя.</param>
		/// <param name="aValue">Значение.</param>
		/// <typeparam name="T">enum</typeparam>
		void Track<T>(T aId, string aName, object aValue) where T : System.Enum;

		/// <summary>
		/// Отправляет любую статистику в виде массива значений. Например:
		/// 
		/// Track(TrackId.MyEventName, new [] 
		/// {
		///		(name: "code", value: errCode),
		/// 	(name: "place", value: "tryNewWeapon")
		/// });
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aProperties">Список значений.</param>
		void Track<T>(T aId, (string name, string value)[] aProperties) where T : System.Enum;

        void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemId, string cartType);
	}
}