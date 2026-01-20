namespace TopCore
{
	public interface IAdapter
	{
		/// <summary>
		/// Возвращает тип адаптера.
		/// </summary>
		AdapterId Id { get; }

		/// <summary>
		/// Возрващает готовность адаптера к работе.
		/// </summary>
		bool IsReady { get; }

		/// <summary>
		/// Возвращает сессию адаптера если поддерживается, в противном случае случайное значение.
		/// </summary>
		long SessionId { get; }

		/// <summary>
		/// Возвращает идентификатор устройства если поддерживается.
		/// </summary>
		string DeviceId { get; }

		/// <summary>
		/// Метод инициализации адаптера.
		/// </summary>
		void Initialize();
	}
}