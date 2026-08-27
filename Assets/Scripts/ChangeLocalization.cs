using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class ChangeLocalization : MonoBehaviour
{
    public string textoTraduzido;

    public void AtualizaTexto(string txt)
    {
        textoTraduzido = txt;
    }

    public void MudarIdioma(int idiomaID)
    {
        StartCoroutine(MudarIdiomaCoroutine(idiomaID));
    }

    private IEnumerator MudarIdiomaCoroutine(int localID)
    {
        yield return LocalizationSettings.InitializationOperation;

        if (localID >= 0 && localID < LocalizationSettings.AvailableLocales.Locales.Count)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localID];
        }
    }
}
