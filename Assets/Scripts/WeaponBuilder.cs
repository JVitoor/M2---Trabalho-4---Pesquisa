public class WeaponBuilder : IWeaponBuilder
{
    private Weapon weapon;

    public WeaponBuilder()
    {
        Reset();
    }

    public void Reset()
    {
        weapon = new Weapon();
    }

    public IWeaponBuilder SetName(string name)
    {
        weapon.Name = name;
        return this;
    }

    public IWeaponBuilder ForgeBlade(string bladeType)
    {
        weapon.BladeType = bladeType;
        return this;
    }

    public IWeaponBuilder AttachHandle(string handleType)
    {
        weapon.HandleType = handleType;
        return this;
    }

    public IWeaponBuilder SelectMaterial(string material)
    {
        weapon.Material = material;
        return this;
    }

    public IWeaponBuilder SetDamage(int damage)
    {
        weapon.Damage = damage;
        return this;
    }

    public IWeaponBuilder SetWeight(float weight)
    {
        weapon.Weight = weight;
        return this;
    }

    public IWeaponBuilder AddEnchantment(string enchantmentType)
    {
        weapon.HasEnchantment = true;
        weapon.EnchantmentType = enchantmentType;
        return this;
    }

    public Weapon Build()
    {
        Weapon result = weapon;
        Reset();
        return result;
    }
}
