using System;

namespace Assets.BigBallsAssets.Scripts.Tools
{
    public static class ThrowHelper
    {
        public static T ThrowIfNull<T>(T argument)
            where T : class
        {
            if (argument == null)
            {
                throw new ArgumentNullException();
            }

            return argument;
        }
    }
}
