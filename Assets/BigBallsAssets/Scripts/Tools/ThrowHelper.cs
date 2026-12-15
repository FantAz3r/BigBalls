using System;

namespace Assets.BigBallsAssets.Scripts.Tools
{
    public static class ThrowHelper
    {
        public static T ThrowIfNull<T>(this T argument)
            where T : class
        {
            if (argument == null)
            {
                throw new ArgumentNullException();
            }

            return argument;
        }

        public static void ThrowIfTrue(this bool isTrue)
        {
            if (isTrue == true)
            {
                throw new ArgumentNullException();
            }
        }
    }
}
