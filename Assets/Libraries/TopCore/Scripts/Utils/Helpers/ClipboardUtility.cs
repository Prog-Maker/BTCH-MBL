using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

/* для WebGl создать файл ClipboardPlugin.jslib в Plugins/WebGl с таким содержимым
mergeInto(LibraryManager.library, {
       CopyTextToClipboard: function (text) {
           var str = UTF8ToString(text);
           var tempInput = document.createElement("input");
           tempInput.value = str;
           document.body.appendChild(tempInput);
           tempInput.select();
           document.execCommand("copy");
           document.body.removeChild(tempInput);
       }
   });
   
 */
public class ClipboardUtility
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void CopyTextToClipboard(string text);
#endif

    public static void CopyToClipboard(string text)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        CopyTextToClipboard(text);
#else
        GUIUtility.systemCopyBuffer = text;
#endif
    }
}