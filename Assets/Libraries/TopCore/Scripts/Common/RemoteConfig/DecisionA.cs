namespace TopCore
{
	using UnityEngine;
	
	public class DecisionA : Decision
	{
	#region Public Methods
	
		public override void Execute()
		{
			ADebug.Log("Test decision A.");
		}
	
	#endregion
	}
}