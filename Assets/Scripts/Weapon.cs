using UnityEngine;

public class Weapon
{
    public string Name { get; set; }
    public string BladeType { get; set; }
    public string HandleType { get; set; }
    public string Material { get; set; }
    public int Damage { get; set; }
    public float Weight { get; set; }
    public bool HasEnchantment { get; set; }
    public string EnchantmentType { get; set; }

    public void DisplayWeaponInfo()
    {
        Debug.Log("=== Arma Forjada ===");
        Debug.Log($"Nome: {Name}");
        Debug.Log($"Lâmina: {BladeType}");
        Debug.Log($"Cabo: {HandleType}");
        Debug.Log($"Material: {Material}");
        Debug.Log($"Dano: {Damage}");
        Debug.Log($"Peso: {Weight}kg");
        if (HasEnchantment)
        {
            Debug.Log($"Encantamento: {EnchantmentType}");
        }
        Debug.Log("===================");
    }
}
