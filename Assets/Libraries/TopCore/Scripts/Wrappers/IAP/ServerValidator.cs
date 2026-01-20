#pragma warning disable 0649

#if IAP_WRAPPER
using UnityEngine.Purchasing;
#endif

namespace TopCore
{
    public class ServerValidator : IIAPValidator
    {
#if IAP_WRAPPER
        [Serializable]
        private class ServerValidateResult
        {
            public Response response;
        }

        [Serializable]
        private class Response
        {
            public int status;
            public string message;
        }

        public bool isDeferredConfirmPurchase => true;

        //private readonly Network _network = new Network();

        //private const string _VALIDATE_SERVER_URL = "https://iap.projectfirst.ru/google/validate";

        public void Validate(Product product, Action<Product, bool> feedback)
        {
            feedback(product, false);

            //var receipt = JsonUtility.FromJson<UnityIAPWrapper.Receipt>(product.receipt);
            //var receiptPayload = JsonUtility.FromJson<UnityIAPWrapper.PayloadAndroid>(receipt.Payload);

            //var value = await _network.Request(_VALIDATE_SERVER_URL, receiptPayload.json, null);

            //if (!string.IsNullOrEmpty(value))
            //{
            //    var validateResult = JsonUtility.FromJson<ServerValidateResult>(value);

            //    if (validateResult != null)
            //    {
            //        Debug.LogFormat("[IAP]: server valudate result [{0}:{1}]", validateResult.response.status, validateResult.response.message);

            //        feedback(product, validateResult.response.status == 200 && validateResult.response.message == "OK");
            //    }
            //    else
            //    {
            //        feedback(product, false);
            //    }
            //}
            //else
            //{
            //    feedback(product, false);
            //}
        }
#endif
    }
}