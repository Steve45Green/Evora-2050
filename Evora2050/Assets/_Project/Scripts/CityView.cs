using UnityEngine;
using UnityEngine.UI;

// Ilustração da cidade: o céu segue o medidor Clima e os elementos aparecem conforme as escolhas.
public class CityView : MonoBehaviour
{
    [Header("Céu")]
    [SerializeField] Image sky;
    [SerializeField] Image sun;
    [SerializeField] int hotAt = 40;     // Clima igual ou abaixo: céu de calor
    [SerializeField] int freshAt = 80;   // Clima igual ou acima: céu fresco
    [SerializeField] Color hotSky = new Color(0.94f, 0.54f, 0.29f);
    [SerializeField] Color mildSky = new Color(0.97f, 0.84f, 0.61f);
    [SerializeField] Color freshSky = new Color(0.56f, 0.80f, 0.94f);
    [SerializeField] Color hotSun = new Color(0.90f, 0.30f, 0.18f);
    [SerializeField] Color freshSun = new Color(1f, 0.95f, 0.70f);

    [Header("Elementos que mudam")]
    [SerializeField] GameObject[] trees;
    [SerializeField] GameObject[] awnings;
    [SerializeField] GameObject[] cars;
    [SerializeField] int carsLeftWhenRemoved = 1;
    [SerializeField] GameObject[] tourBuses;
    [SerializeField] GameObject[] roofPanels;
    [SerializeField] GameObject[] solarPark;
    [SerializeField] GameObject[] publicPanels;
    [SerializeField] Image[] windows;
    [SerializeField] Color windowEmpty = new Color(0.45f, 0.50f, 0.58f);
    [SerializeField] Color windowLit = new Color(1f, 0.80f, 0.33f);

    public void Show(int clima, CityChange changes)
    {
        float t = Mathf.InverseLerp(hotAt, freshAt, clima);
        sky.color = t < 0.5f ? Color.Lerp(hotSky, mildSky, t * 2f) : Color.Lerp(mildSky, freshSky, (t - 0.5f) * 2f);
        sun.color = Color.Lerp(hotSun, freshSun, t);

        SetActive(trees, Has(changes, CityChange.Trees));
        SetActive(awnings, Has(changes, CityChange.Awnings));
        SetActive(tourBuses, Has(changes, CityChange.TourBuses));
        SetActive(roofPanels, Has(changes, CityChange.RoofPanels));
        SetActive(solarPark, Has(changes, CityChange.SolarPark));
        SetActive(publicPanels, Has(changes, CityChange.PublicPanels));

        bool fewerCars = Has(changes, CityChange.FewerCars);
        for (int i = 0; i < cars.Length; i++)
            cars[i].SetActive(!fewerCars || i < carsLeftWhenRemoved);

        Color windowColor = Has(changes, CityChange.LitWindows) ? windowLit : windowEmpty;
        foreach (Image window in windows)
            window.color = windowColor;
    }

    static bool Has(CityChange changes, CityChange flag) => (changes & flag) != 0;

    static void SetActive(GameObject[] objects, bool active)
    {
        foreach (GameObject obj in objects)
            obj.SetActive(active);
    }
}
