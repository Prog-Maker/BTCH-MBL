namespace TopCore.IAP
{
	/// <summary>
	/// Error description
	/// </summary>
	public class RequestError
	{
		public string message;

		public RequestError(string message)
		{
			this.message = message;
		}
	}
}