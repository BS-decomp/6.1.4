using System;

namespace XLua
{
	[Serializable]
	public class LuaException : Exception
	{
		public LuaException(string text1960)
			: base(text1960)
		{
		}
	}
}
