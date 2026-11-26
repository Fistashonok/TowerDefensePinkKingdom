using UnityEngine;
using UnityEngine.UI;

public class CastleHealthUI : MonoBehaviour
{

    public CastleHealth castleHealth;
    public Slider healthSlider;

    private void Update()

{

    if (castleHealth == null || healthSlider == null)
    return;

    healthSlider.value = castleHealth.CurrentHealth;

}
}