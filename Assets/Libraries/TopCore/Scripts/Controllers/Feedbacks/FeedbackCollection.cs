using System;
using System.Linq;
using UnityEngine;

namespace TopCore
{
    [System.Serializable]
    public class FeedbackCollection
    {
        #region Inner Classes
        [Serializable]
        public class FeedbackCollectionItem
        {
            public string feedbackId;
            public Feedback feedback;
        }

        #endregion Inner Classes

        public FeedbackCollectionItem[] feedbacks;

        public Feedback GetFeedback(string feedbackId)
        {
            var feedbackItem = feedbacks.FirstOrDefault(f => f.feedbackId == feedbackId);
            if (feedbackItem == null)
            {
                throw new NullReferenceException($"Feedback with id {feedbackId} not found in FeedbackCollection");
            }

            return feedbackItem.feedback;
        }
    }
}