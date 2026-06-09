namespace HectorHelp.Core.Helpers
{
    using System;
    using System.Reflection;

    public static class ExceptionHelper
    {
        public static void Rethrow(this Exception ex)
        {
            typeof(Exception).GetMethod("PrepForRemoting", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(ex, new object[0]);
            throw ex;
        }
    }
}
