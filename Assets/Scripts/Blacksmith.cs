using UnityEngine;

public class Blacksmith
{
    private IWeaponBuilder builder;

    public void SetBuilder(IWeaponBuilder builder)
    {
        this.builder = builder;
    }

    public Weapon ForgeIronSword()
    {
        Debug.Log("Ferreiro: Vou forjar uma Espada de Ferro...");
        return builder
                .SetName("Espada de Ferro")
                .ForgeBlade("Lâmina Reta")
                .AttachHandle("Cabo de Madeira")
                .SelectMaterial("Ferro")
                .SetDamage(25)
                .SetWeight(3.5f)
                .Build();
    }

    public Weapon ForgeBattleAxe()
    {
        Debug.Log("Ferreiro: Vou forjar um Machado de Guerra...");
        return builder
                .SetName("Machado de Guerra")
                .ForgeBlade("Lâmina Dupla")
                .AttachHandle("Cabo Longo de Carvalho")
                .SelectMaterial("Aço")
                .SetDamage(45)
                .SetWeight(7.2f)
                .Build();
    }

    public Weapon ForgeLegendarySword()
    {
        Debug.Log("Ferreiro: Vou forjar uma Espada Lendária...");
        return builder
                .SetName("Excalibur")
                .ForgeBlade("Lâmina Élfica")
                .AttachHandle("Cabo de Mithril")
                .SelectMaterial("Mithril")
                .SetDamage(100)
                .SetWeight(2.0f)
                .AddEnchantment("Chamas Sagradas")
                .Build();
    }

    public Weapon ForgeDagger()
    {
        Debug.Log("Ferreiro: Vou forjar uma Adaga...");
        return builder
                .SetName("Adaga Sombria")
                .ForgeBlade("Lâmina Curva Fina")
                .AttachHandle("Cabo de Couro")
                .SelectMaterial("Aço Negro")
                .SetDamage(15)
                .SetWeight(0.8f)
                .AddEnchantment("Veneno Mortal")
                .Build();
    }
}
