namespace TopCore
{
	public interface IUserProperty
	{
		/// <summary>
		/// Устанавливает уникальное значение для текущего пользователя.
		/// Полезно для проведения A/B тестов чтобы помечать пользователей.
		/// </summary>
		/// <param name="aKey">Ключ.</param>
		/// <param name="aValue">Значение.</param>
		void SetUserProperty(string aKey, string aValue);
	}
}