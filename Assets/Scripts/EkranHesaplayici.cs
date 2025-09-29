using UnityEngine;

public static class EkranHesaplayici
{
    static float sol;
    static float sag;
    static float ust;
    static float alt;

    /// <summary>
    /// Ekranın sağ sol üst alt koordinatları  
    /// </summary>
    public static float Sol
    {
        get { return sol; }
    }
    public static float Sag
    {
        get { return sag; }
    }
    public static float Ust 
    {
        get { return ust; }
    }
    public static float Alt
    {
        get { return alt; }
    }

    public static void Init()
    {
        float ekranZekseni = -Camera.main.transform.position.z;
        Vector3 solAltkose = new Vector3(0, 0, ekranZekseni);
        Vector3 sagUstkose = new Vector3(Screen.width, Screen.height, ekranZekseni);

        Vector3 solAltKoseOyunDunyasi = Camera.main.ScreenToWorldPoint(solAltkose);
        Vector3 sagUstKoseOyunDunyasi = Camera.main.ScreenToWorldPoint(sagUstkose);

        sol = solAltKoseOyunDunyasi.x;
        sag = sagUstKoseOyunDunyasi.x;
        ust = sagUstKoseOyunDunyasi.y;
        alt = solAltKoseOyunDunyasi.y;
    }

    /// <summary>
    /// Mouse pozisyonunu world pozisyonuna çevir (3D için optimize)
    /// </summary>
    public static Vector3 MouseToWorld(Vector2 mouseScreenPos)
    {
        // 3D için kamera mesafesini hesapla
        float cameraDistance = Vector3.Distance(Camera.main.transform.position, Vector3.zero);
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, cameraDistance));
        return mouseWorldPos;
    }
}
