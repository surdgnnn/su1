: using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DolapTemizligi : MonoBehaviour
{
    public Text counterText;
    public Button boostButton;
    public Button resetButton;
    public Slider unusedSlider;
    public Dropdown repairDropdown;
    public Button recommendButton;
    public Text recommendationsText;

    private int count = 12500;
    private float timer = 0f;
    private float interval = 0.04f; // 40 ms
    private bool running = true;

    void Start()
    {
        // Başlangıç sayaç değeri
        UpdateCounter();

        // Buton eventleri
        boostButton.onClick.AddListener(BoostSpeed);
        resetButton.onClick.AddListener(ResetCounter);
        recommendButton.onClick.AddListener(GenerateRecommendations);
    }

    void Update()
    {
        if (!running) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            count += Random.Range(1, 6);
            UpdateCounter();
            timer = 0f;
        }
    }

    void UpdateCounter()
    {
        counterText.text = count.ToString("N0");
    }

    void BoostSpeed()
    {
        interval = Mathf.Max(0.005f, interval - 0.02f);
    }

    void ResetCounter()
    {
        count = 0;
        interval = 0.04f;
        UpdateCounter();
    }

    void GenerateRecommendations()
    {
        int unused = Mathf.RoundToInt(unusedSlider.value);
        int repairPct = int.Parse(repairDropdown.options[repairDropdown.value].text.Replace("%",""));
        
        int toDonate = Mathf.RoundToInt(unused * 0.6f);
        int toRepair = Mathf.RoundToInt(unused * (repairPct / 100f));
        int toUpcycle = unused - toDonate - toRepair;

        List<string> recs = new List<string>();

        if (toDonate > 0) recs.Add($"Yaklaşık {toDonate} parçayı bağışla.");
        if (toRepair > 0) recs.Add($"{toRepair} parçayı onar.");
        if (toUpcycle > 0) recs.Add($"{toUpcycle} parçayı upcycle projelerine ayır.");
        if (unused == 0) recs.Add("Harika! Dolabın aktif kullanılıyor.");

        recommendationsText.text = string.Join("\n", recs);
    }
}


GitHub Copilot: You need to set up GitHub Copilot and be signed in to use Chat.

<section class="map">
  <iframe 
    src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3153.019284388452!2d-122.41941548468191!3d37.77492977975926!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x80858064d88f7f39%3A0x7e1f87e8d35ef2c8!2sSan+Francisco!5e0!3m2!1str!2str!4v1694900000000!5m2!1str!2str" 
    width="600" 
    height="450" 
    style="border:0;" 
    allowfullscreen="" 
    loading="lazy" 
    referrerpolicy="no-referrer-when-downgrade">
  </iframe>
</section>
