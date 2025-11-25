using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public Text weaponNameText;
    public Text weaponStatsText;
    public Image weaponIcon;

    [Header("Weapon Icons")]
    public Sprite swordIcon;
    public Sprite axeIcon;
    public Sprite daggerIcon;
    public Sprite hammerIcon;

    private Blacksmith blacksmith;
    private IWeaponBuilder weaponBuilder;
    private Weapon currentWeapon;

    void Start()
    {
        weaponBuilder = new WeaponBuilder();
        blacksmith = new Blacksmith();
        blacksmith.SetBuilder(weaponBuilder);

        ClearWeaponDisplay();
    }

    public void ForgeIronSword()
    {
        currentWeapon = blacksmith.ForgeIronSword();
        DisplayWeapon(currentWeapon, swordIcon);
    }

    public void ForgeBattleAxe()
    {
        currentWeapon = blacksmith.ForgeBattleAxe();
        DisplayWeapon(currentWeapon, axeIcon);
    }

    public void ForgeLegendarySword()
    {
        currentWeapon = blacksmith.ForgeLegendarySword();
        DisplayWeapon(currentWeapon, swordIcon);
    }

    public void ForgeDagger()
    {
        currentWeapon = blacksmith.ForgeDagger();
        DisplayWeapon(currentWeapon, daggerIcon);
    }

    public void ForgeCustomWeapon()
    {
        WeaponBuilder customBuilder = new WeaponBuilder();
        currentWeapon = customBuilder
            .SetName("Martelo do Trovão")
            .ForgeBlade("Cabeça de Martelo Maciça")
            .AttachHandle("Cabo Élfico Reforçado")
            .SelectMaterial("Adamantium")
            .SetDamage(80)
            .SetWeight(6.5f)
            .AddEnchantment("Raio Elétrico")
            .Build();

        DisplayWeapon(currentWeapon, hammerIcon);
    }

    private void DisplayWeapon(Weapon weapon, Sprite icon)
    {
        if (weaponNameText != null)
            weaponNameText.text = weapon.Name;

        if (weaponStatsText != null)
        {
            string stats = $"Lâmina: {weapon.BladeType}\n";
            stats += $"Cabo: {weapon.HandleType}\n";
            stats += $"Material: {weapon.Material}\n";
            stats += $"Dano: {weapon.Damage}\n";
            stats += $"Peso: {weapon.Weight}kg\n";

            if (weapon.HasEnchantment)
            {
                stats += $"<b><color=purple>Encantamento:</color></b> {weapon.EnchantmentType}";
            }

            weaponStatsText.text = stats;
        }

        if (weaponIcon != null && icon != null)
        {
            weaponIcon.sprite = icon;
            weaponIcon.enabled = true;
        }
    }

    private void ClearWeaponDisplay()
    {
        if (weaponNameText != null)
            weaponNameText.text = "Nenhuma arma forjada";

        if (weaponStatsText != null)
            weaponStatsText.text = "Clique em um botão para forjar uma arma";

        if (weaponIcon != null)
            weaponIcon.enabled = false;
    }
}
