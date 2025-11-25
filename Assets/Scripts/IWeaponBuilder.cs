public interface IWeaponBuilder
{
    IWeaponBuilder SetName(string name);
    IWeaponBuilder ForgeBlade(string bladeType);
    IWeaponBuilder AttachHandle(string handleType);
    IWeaponBuilder SelectMaterial(string material);
    IWeaponBuilder SetDamage(int damage);
    IWeaponBuilder SetWeight(float weight);
    IWeaponBuilder AddEnchantment(string enchantmentType);
    Weapon Build();
}
