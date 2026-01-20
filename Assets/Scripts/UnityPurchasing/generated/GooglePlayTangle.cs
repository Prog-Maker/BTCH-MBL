// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("/8bINhNi20oC+crhXjgtH6VTasVH+uApaNDo+J1qGTZhhLgtCelf4Ae9M8HXGCxR2ejP9hk9yuHfzPiP83B+cUHzcHtz83BwcdG86nw0hOp9TBg74IqEitbx+bynFeCGcZQLJXGCEOTmqQOGLfMq40jMD4nbbsDKQfNwU0F8d3hb9zn3hnxwcHB0cXKOMBW4Z3GVZPKqYIVZcqlBijXCnjE7KovyK1fL8eezguuvAIItfkvwq7oDSovTXtbK5JXE2+vdtt3A1tcRsv3H4aM7Gp1XnZZqGry8nluWnejtvfDy3wDwa1xljlZbhqdC2Xz9cEW5wonqx0EgrjscCs/v2G8frWJoaMnfilolIH1ywRF4vG7SGPnIerFrk+M/+3Gq6HNycHFw");
        private static int[] order = new int[] { 8,5,11,5,4,5,8,13,8,11,12,13,12,13,14 };
        private static int key = 113;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
