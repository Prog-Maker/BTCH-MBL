using I2.Loc;
using NaughtyAttributes;
using System.Text.RegularExpressions;
using UnityEngine;

namespace StandaloneHumster
{
    public class HamsterNamesAdder : MonoBehaviour
    {
        public LanguageSourceAsset LanguageSourceAsset;
        public CardLibrary CardLibrary;

        [Button]
        public void AddNames()
        {
            for (int i = 0; i < CardLibrary.cards.Length; i++)
            {
                //LanguageSourceAsset.SourceData.AddTerm()

                var card = CardLibrary.cards[i];
                var termName = $"Cards/{card.id}Title";
                var languageSource = LanguageSourceAsset.SourceData;

                if (!LanguageSourceAsset.SourceData.ContainsTerm(termName))
                {
                    var termData = languageSource.AddTerm(termName, eTermType.Text);
                    termData.Term = termName;
                    termData.Languages = new string[languageSource.mLanguages.Count]; // Убедитесь, что количество языков совпадает
                    termData.Languages[0] = $"{AddSpacesToSentence(card.id)}"; // Предполагаем, что 0 - это английский
                }
            }

            LocalizationManager.UpdateSources();
        }

        [Button]
        public void EditNames()
        {
            for (int i = 0; i < CardLibrary.cards.Length; i++)
            {
                var card = CardLibrary.cards[i];
                var termName = $"Cards/{card.id}Title";
                var languageSource = LanguageSourceAsset.SourceData;

                if (LanguageSourceAsset.SourceData.ContainsTerm(termName))
                {
                    languageSource.RemoveTerm(termName);
                    //var termData = new TermData(); /*languageSource.GetTermData(termName);*/
                    //termData.Term = termName;
                    //termData.Languages = new string[languageSource.mLanguages.Count];
                    //termData.Languages[0] = AddSpacesToSentence(card.id);
                }
            }

            LocalizationManager.UpdateSources();
        }

        [Button]
        public void EditAllAsset()
        {
            for (int i = 0; i < LanguageSourceAsset.SourceData.mTerms.Count; i++)
            {
                var term = LanguageSourceAsset.SourceData.mTerms[i];

                if (term.Languages[0].Contains("IOS"))
                    continue;

                var eng = term.Languages[0].Replace("[i2s_Android]", "");
                var rus = term.Languages[1].Replace("[i2s_Android]", "");

                term.Languages[0] = eng;
                term.Languages[1] = rus;

                LanguageSourceAsset.SourceData.UpdateDictionary();
                LanguageSourceAsset.SourceData.Editor_SetDirty();
            }
        }

        public static string AddSpacesToSentence(string text, bool preserveAcronyms = true)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Регулярное выражение, которое находит места, где перед заглавной буквой стоит строчная.
            // Это позволяет добавить пробел перед заглавной буквой, если это не начало слова.
            string pattern = preserveAcronyms ? @"(?<!^)(?=[A-Z][a-z])" : @"(?<!^)(?=[A-Z])";
            return Regex.Replace(text, pattern, " ");
        }
    }
}
