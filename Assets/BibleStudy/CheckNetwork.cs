using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// À¯´ÏÆ¼¿¡¼­ ¿ÍÀÌÆÄÀÌ, ¸ğ¹ÙÀÏ µ¥ÀÌÅÍ ¹× ½ÇÁ¦ ÀÎÅÍ³İ ¿¬°á »óÅÂ¸¦ È®ÀÎÇÏ´Â Å¬·¡½ºÀÔ´Ï´Ù.
/// ºó °ÔÀÓ ¿ÀºêÁ§Æ®¿¡ ºÎÂøÇÏ¿© »ç¿ëÇÒ ¼ö ÀÖ½À´Ï´Ù.
/// </summary>
public class CheckNetwork : MonoBehaviour
{
    [Header("½ÇÁ¦ ÀÎÅÍ³İ ¿¬°á È®ÀÎ ¼³Á¤")]
    [Tooltip("¿¬°á Å×½ºÆ®¿¡ »ç¿ëÇÒ °¡º­¿î URL (204 No Content ÀÀ´ä ¹İÈ¯)")]
    [SerializeField] private string testUrl = "https://clients3.google.com/generate_204";

    [Tooltip("¿äÃ» Å¸ÀÓ¾Æ¿ô ½Ã°£ (ÃÊ)")]
    [SerializeField] private int timeoutSeconds = 5;

    [Header("ÀÚµ¿ Ã¼Å© ¼³Á¤")]
    [SerializeField] private bool checkOnStart = true;

    private void Start()
    {
        if (checkOnStart)
        {
            CheckNetworkStatus();
        }
    }

    /// <summary>
    /// 1´Ü°è(±â±â ³×Æ®¿öÅ© ÀÎÅÍÆäÀÌ½º È®ÀÎ)¿Í 2´Ü°è(½ÇÁ¦ ÀÎÅÍ³İ Åë½Å È®ÀÎ)¸¦ ¼øÂ÷ÀûÀ¸·Î ½ÇÇàÇÕ´Ï´Ù.
    /// </summary>
    public void CheckNetworkStatus()
    {
        // 1´Ü°è: ±â±âÀÇ ³×Æ®¿öÅ© ¿¬°á À¯Çü È®ÀÎ (Áï½Ã ¹İÈ¯)
        NetworkReachability reachability = GetNetworkReachability();

        switch (reachability)
        {
            case NetworkReachability.NotReachable:
                Debug.LogWarning("[NetworkChecker] ³×Æ®¿öÅ©¿¡ ¿¬°áµÇ¾î ÀÖÁö ¾Ê½À´Ï´Ù.");
                return;

            case NetworkReachability.ReachableViaCarrierDataNetwork:
                Debug.Log("[NetworkChecker] ¸ğ¹ÙÀÏ µ¥ÀÌÅÍ(LTE/5G)·Î ¿¬°áµÇ¾î ÀÖ½À´Ï´Ù.");
                break;

            case NetworkReachability.ReachableViaLocalAreaNetwork:
                Debug.Log("[NetworkChecker] ¿ÍÀÌÆÄÀÌ(Wi-Fi) ¶Ç´Â À¯¼± LANÀ¸·Î ¿¬°áµÇ¾î ÀÖ½À´Ï´Ù.");
                break;
        }

        // 2´Ü°è: ½ÇÁ¦·Î ¿ÜºÎ ÀÎÅÍ³İ°ú Åë½ÅÀÌ °¡´ÉÇÑÁö È®ÀÎ (ºñµ¿±â)
        StartCoroutine(VerifyRealInternetConnection(isConnected =>
        {
            if (isConnected)
            {
                Debug.Log("[NetworkChecker] ½ÇÁ¦ ÀÎÅÍ³İ Åë½ÅÀÌ Á¤»óÀûÀ¸·Î °¡´ÉÇÕ´Ï´Ù.");
            }
            else
            {
                Debug.LogWarning("[NetworkChecker] ³×Æ®¿öÅ©´Â ÀâÇô ÀÖÀ¸³ª ½ÇÁ¦ ÀÎÅÍ³İ¿¡ ¿¬°áÇÒ ¼ö ¾ø½À´Ï´Ù. (°ø¿ë Wi-Fi ·Î±×ÀÎ ÇÊ¿ä µî)");
            }
        }));
    }

    /// <summary>
    /// ±â±âÀÇ ÇöÀç ³×Æ®¿öÅ© ¿¬°á À¯ÇüÀ» ¹İÈ¯ÇÕ´Ï´Ù.
    /// ÁÖÀÇ: ¿ÍÀÌÆÄÀÌ °øÀ¯±â¿¡¸¸ ¿¬°áµÇ¾î ÀÖ°í ¿ÜºÎ ÀÎÅÍ³İÀÌ ²÷±ä °æ¿ì¿¡µµ Reachable·Î ¹İÈ¯µÉ ¼ö ÀÖ½À´Ï´Ù.
    /// </summary>
    public NetworkReachability GetNetworkReachability()
    {
        return Application.internetReachability;
    }

    /// <summary>
    /// ¿ÍÀÌÆÄÀÌ(¶Ç´Â À¯¼± LAN)¿¡ ¿¬°áµÇ¾î ÀÖ´ÂÁö °£´ÜÈ÷ È®ÀÎÇÕ´Ï´Ù.
    /// </summary>
    public bool IsConnectedToWifi()
    {
        return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
    }

    /// <summary>
    /// ¸ğ¹ÙÀÏ µ¥ÀÌÅÍ¿¡ ¿¬°áµÇ¾î ÀÖ´ÂÁö °£´ÜÈ÷ È®ÀÎÇÕ´Ï´Ù.
    /// </summary>
    public bool IsConnectedToMobileData()
    {
        return Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork;
    }

    /// <summary>
    /// ½ÇÁ¦ ¿ÜºÎ ¼­¹ö¿¡ °¡º­¿î HEAD ¿äÃ»À» º¸³» ÀÎÅÍ³İ ¿¬°á °¡´É ¿©ºÎ¸¦ ºñµ¿±â·Î È®ÀÎÇÕ´Ï´Ù.
    /// </summary>
    /// <param name="onComplete">½ÇÁ¦ ÀÎÅÍ³İ ¿¬°á °¡´É ¿©ºÎ(true/false)¸¦ Àü´Ş¹Ş´Â Äİ¹é</param>
    public IEnumerator VerifyRealInternetConnection(Action<bool> onComplete)
    {
        // ±â±â ÀÚÃ¼°¡ ¿ÀÇÁ¶óÀÎ »óÅÂ¸é ¿äÃ»À» º¸³»Áö ¾Ê°í ¹Ù·Î false ¹İÈ¯
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            onComplete?.Invoke(false);
            yield break;
        }

        // º»¹®(Body) ¾øÀÌ Çì´õ¸¸ ¿äÃ»ÇÏ´Â HEAD ¸Ş¼­µå·Î µ¥ÀÌÅÍ »ç¿ë·® ÃÖ¼ÒÈ­
        using (UnityWebRequest request = UnityWebRequest.Head(testUrl))
        {
            request.timeout = timeoutSeconds;

            yield return request.SendWebRequest();

            bool isSuccess = false;
            try
            {
                // Unity 2020.1 ÀÌ»ó ±ÇÀå ¹æ½Ä: result ¼Ó¼ºÀ¸·Î ¼º°ø ¿©ºÎ È®ÀÎ
                isSuccess = (request.result == UnityWebRequest.Result.Success);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[NetworkChecker] ÀÎÅÍ³İ »óÅÂ È®ÀÎ Áß ¿¹¿Ü ¹ß»ı: {ex.Message}");
                isSuccess = false;
            }

            onComplete?.Invoke(isSuccess);
        }
    }



    //using System;
    //using System.Linq;
    //using System.Text;
    //using System.Text.RegularExpressions;
    //using UnityEngine;

/// <summary>
/// À¯´ÏÆ¼(C#)¿¡¼­ ¹®ÀÚ¿­ÀÇ Æ¯Á¤ ¹®ÀÚ³ª ÆĞÅÏÀ» Á¦°ÅÇÏ´Â ´Ù¾çÇÑ ¹æ¹ıÀ» º¸¿©ÁÖ´Â ¿¹Á¦ ½ºÅ©¸³Æ®ÀÔ´Ï´Ù.
/// ºó °ÔÀÓ ¿ÀºêÁ§Æ®(GameObject)¿¡ ÄÄÆ÷³ÍÆ®·Î Ãß°¡ÇÑ µÚ ½ÇÇà(Play)ÇÏ¸é Console Ã¢¿¡¼­ °á°ú¸¦ È®ÀÎÇÒ ¼ö ÀÖ½À´Ï´Ù.
/// </summary>

    [Header("Å×½ºÆ®¿ë ¿øº» ¹®ÀÚ¿­")]
    [SerializeField] private string sampleText = "  Hello, [Unity] 2026! @#$  ";

    //private void Start()
    //{
    //    Debug.Log($"¿øº» ¹®ÀÚ¿­: \"{sampleText}\"");
    //    Debug.Log("=========================================");

    //    // 1. °¡Àå ±âº»ÀûÀÎ ¹æ¹ı: Replace() »ç¿ë
    //    RemoveUsingReplace();

    //    // 2. ¿©·¯ Á¾·ùÀÇ Æ¯Á¤ ¹®ÀÚ ÇÑ ¹ø¿¡ Á¦°Å: Regex ¶Ç´Â StringBuilder »ç¿ë
    //    RemoveMultipleCharacters();

    //    // 3. ¹®ÀÚ¿­ ¾ÕµÚÀÇ Æ¯Á¤ ¹®ÀÚ(¶Ç´Â °ø¹é) Á¦°Å: Trim() »ç¿ë
    //    RemoveUsingTrim();

    //    // 4. Æ¯Á¤ À§Ä¡(ÀÎµ¦½º)ÀÇ ¹®ÀÚ Á¦°Å: Remove() »ç¿ë
    //    RemoveByIndex();

    //    // 5. Á¤±ÔÇ¥Çö½Ä(Regex)À¸·Î Æ¯¼ö¹®ÀÚ ¶Ç´Â ¼ıÀÚ¸¸ Á¦°Å
    //    RemoveByRegexPattern();
    //}

    /// <summary>
    /// 1. Replace()¸¦ »ç¿ëÇÏ¿© Æ¯Á¤ ¹®ÀÚ³ª ´Ü¾î¸¦ ºó ¹®ÀÚ¿­("")·Î Ä¡È¯ÇÏ¿© Á¦°ÅÇÕ´Ï´Ù.
    /// °¡Àå Á÷°üÀûÀÌ°í ÀÚÁÖ »ç¿ëµÇ´Â ¹æ¹ıÀÔ´Ï´Ù.
    /// </summary>
    private void RemoveUsingReplace()
    {
        if (string.IsNullOrEmpty(sampleText)) return;

        // ´ë°ıÈ£ '[' ¿Í ']' Á¦°ÅÇÏ±â
        string result = sampleText.Replace("[", "").Replace("]", "");
        Debug.Log($"[1. Replace °á°ú] ´ë°ıÈ£ Á¦°Å: \"{result}\"");

        // Æ¯Á¤ ´Ü¾î("Unity") Á¦°ÅÇÏ±â
        string wordRemoved = sampleText.Replace("Unity", "");
        Debug.Log($"[1. Replace °á°ú] ´Ü¾î Á¦°Å: \"{wordRemoved}\"");
    }

    /// <summary>
    /// 2. Á¦°ÅÇØ¾ß ÇÒ ¹®ÀÚ°¡ ¿©·¯ °³ÀÏ ¶§ ¹İº¹¹®°ú StringBuilder ¶Ç´Â LINQ¸¦ È°¿ëÇÕ´Ï´Ù.
    /// ºó¹øÇÏ°Ô È£ÃâµÇ´Â Update() µî¿¡¼­´Â GC(°¡ºñÁö ÄÃ·º¼Ç)¸¦ ÁÙÀÌ±â À§ÇØ StringBuilder°¡ À¯¸®ÇÕ´Ï´Ù.
    /// </summary>
    private void RemoveMultipleCharacters()
    {
        if (string.IsNullOrEmpty(sampleText)) return;

        // Á¦°ÅÇÏ°í ½ÍÀº ¹®ÀÚ ¸ñ·Ï Á¤ÀÇ
        char[] charsToRemove = { '@', '#', '$', '!', ',' };

        // ¹æ¹ı A: StringBuilder »ç¿ë (¼º´ÉÀÌ Áß¿äÇÒ ¶§ ±ÇÀå)
        StringBuilder sb = new StringBuilder(sampleText.Length);
        foreach (char c in sampleText)
        {
            if (Array.IndexOf(charsToRemove, c) == -1)
            {
                sb.Append(c);
            }
        }
        Debug.Log($"[2-A. StringBuilder °á°ú] ÁöÁ¤ ¹®ÀÚµé Á¦°Å: \"{sb}\"");

        // ¹æ¹ı B: LINQ »ç¿ë (ÄÚµå°¡ °£°áÇÏÁö¸¸ GC°¡ ¹ß»ıÇÒ ¼ö ÀÖÀ½)
        string linqResult = new string(sampleText.Where(c => !charsToRemove.Contains(c)).ToArray());
        Debug.Log($"[2-B. LINQ °á°ú] ÁöÁ¤ ¹®ÀÚµé Á¦°Å: \"{linqResult}\"");
    }

    /// <summary>
    /// 3. Trim(), TrimStart(), TrimEnd()¸¦ »ç¿ëÇÏ¿© ¹®ÀÚ¿­ ¾ç ³¡ÀÇ °ø¹éÀÌ³ª Æ¯Á¤ ¹®ÀÚ¸¦ Á¦°ÅÇÕ´Ï´Ù.
    /// </summary>
    private void RemoveUsingTrim()
    {
        if (string.IsNullOrEmpty(sampleText)) return;

        // ¾ç ³¡ °ø¹é Á¦°Å
        string trimmedSpace = sampleText.Trim();
        Debug.Log($"[3. Trim °á°ú] ¾ç ³¡ °ø¹é Á¦°Å: \"{trimmedSpace}\"");

        // ¾ç ³¡ÀÇ °ø¹é ¹× Æ¯Á¤ ¹®ÀÚ('$', '#') Á¦°Å
        string trimmedCustom = sampleText.Trim(' ', '$', '#');
        Debug.Log($"[3. Trim °á°ú] ¾ç ³¡ °ø¹é ¹× $, # Á¦°Å: \"{trimmedCustom}\"");
    }

    /// <summary>
    /// 4. Remove(startIndex, count)¸¦ »ç¿ëÇÏ¿© Æ¯Á¤ ÀÎµ¦½º À§Ä¡ÀÇ ¹®ÀÚ¸¦ Á¦°ÅÇÕ´Ï´Ù.
    /// ¹üÀ§¸¦ ¹ş¾î³ª¸é ¿¹¿Ü°¡ ¹ß»ıÇÒ ¼ö ÀÖÀ¸¹Ç·Î ¿¹¿Ü Ã³¸®°¡ ÇÊ¿äÇÕ´Ï´Ù.
    /// </summary>
    private void RemoveByIndex()
    {
        string text = "Player_01_Hero";
        try
        {
            // ÀÎµ¦½º 6¹ø('_')ºÎÅÍ 3±ÛÀÚ("_01") Á¦°Å
            int startIndex = 6;
            int lengthToRemove = 3;

            if (!string.IsNullOrEmpty(text) && startIndex >= 0 && startIndex + lengthToRemove <= text.Length)
            {
                string result = text.Remove(startIndex, lengthToRemove);
                Debug.Log($"[4. Remove °á°ú] ÀÎµ¦½º ±â¹İ Á¦°Å (\"{text}\" -> \"{result}\")");
            }
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Debug.LogError($"ÀÎµ¦½º ¹üÀ§¸¦ ¹ş¾î³µ½À´Ï´Ù: {ex.Message}");
        }
    }

    /// <summary>
    /// 5. Á¤±ÔÇ¥Çö½Ä(Regex)À» »ç¿ëÇÏ¿© ¼ıÀÚ, Æ¯¼ö¹®ÀÚ µî º¹ÀâÇÑ ÆĞÅÏÀ» ÇÑ ¹ø¿¡ Á¦°ÅÇÕ´Ï´Ù.
    /// </summary>
    private void RemoveByRegexPattern()
    {
        if (string.IsNullOrEmpty(sampleText)) return;

        try
        {
            // ¸ğµç ¼ıÀÚ(0-9) Á¦°Å
            string noNumbers = Regex.Replace(sampleText, @"[0-9]", "");
            Debug.Log($"[5. Regex °á°ú] ¼ıÀÚ ¸ğµÎ Á¦°Å: \"{noNumbers}\"");

            // ¿µ¹®, ÇÑ±Û, ¼ıÀÚ, °ø¹éÀ» Á¦¿ÜÇÑ ¸ğµç Æ¯¼ö¹®ÀÚ Á¦°Å
            string noSpecialChars = Regex.Replace(sampleText, @"[^a-zA-Z0-9°¡-ÆR\s]", "");
            Debug.Log($"[5. Regex °á°ú] Æ¯¼ö¹®ÀÚ ¸ğµÎ Á¦°Å: \"{noSpecialChars}\"");
        }
        catch (RegexMatchTimeoutException ex)
        {
            Debug.LogError($"Á¤±ÔÇ¥Çö½Ä Ã³¸® ½Ã°£ ÃÊ°ú: {ex.Message}");
        }
    }
}
